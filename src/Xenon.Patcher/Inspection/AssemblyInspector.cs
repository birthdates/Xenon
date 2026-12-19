using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Text.Json;
using ICSharpCode.Decompiler;
using ICSharpCode.Decompiler.CSharp;
using ICSharpCode.Decompiler.TypeSystem;
using Mono.Cecil;

namespace Xenon.Patcher.Inspection;

public sealed record MemberSummary(string Name, string Kind, string Visibility, string Signature);
public sealed record TypeSummary(string FullName, string Visibility, IReadOnlyList<MemberSummary> Members);

public static class AssemblyInspector
{
    public static string InspectJson(string assemblyPath, string? search = null, int maxTypes = 100)
    {
        var readerParams = new ReaderParameters { InMemory = true };
        using var assembly = AssemblyDefinition.ReadAssembly(assemblyPath, readerParams);

        var types = assembly.MainModule.Types
            .Where(t => !t.Name.StartsWith("<", StringComparison.Ordinal))
            .Where(t => string.IsNullOrWhiteSpace(search) ||
                        t.FullName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                        t.Methods.Any(m => m.Name.Contains(search, StringComparison.OrdinalIgnoreCase)) ||
                        t.Fields.Any(f => f.Name.Contains(search, StringComparison.OrdinalIgnoreCase)))
            .Take(maxTypes)
            .Select(t => new TypeSummary(
                t.FullName,
                t.IsPublic ? "public" : "internal",
                t.Methods.Select(m => new MemberSummary(
                    m.Name,
                    "Method",
                    GetMethodVisibility(m),
                    m.FullName))
                .Concat(t.Fields.Select(f => new MemberSummary(
                    f.Name,
                    "Field",
                    GetFieldVisibility(f),
                    $"{f.FieldType.Name} {f.Name}")))
                .ToArray()))
            .ToArray();

        return JsonSerializer.Serialize(types, new JsonSerializerOptions { WriteIndented = true });
    }

    private static string GetMethodVisibility(MethodDefinition m) =>
        m.IsPublic ? "public" :
        m.IsPrivate ? "private" :
        m.IsFamily ? "protected" :
        m.IsAssembly ? "internal" : "other";

    private static string GetFieldVisibility(FieldDefinition f) =>
        f.IsPublic ? "public" :
        f.IsPrivate ? "private" :
        f.IsFamily ? "protected" :
        f.IsAssembly ? "internal" : "other";

    public static string DecompileMethodJson(string assemblyPath, string typeName, string methodName)
    {
        // 1. C# Decompilation via ICSharpCode.Decompiler
        var settings = new DecompilerSettings(LanguageVersion.Latest)
        {
            ThrowOnAssemblyResolveErrors = false
        };
        var decompiler = new CSharpDecompiler(assemblyPath, settings);
        var fullType = new FullTypeName(typeName.Replace('/', '+'));
        var typeDef = decompiler.TypeSystem.FindType(fullType).GetDefinition();

        var csharpCode = "// Type or method not found for C# decompilation.";
        if (typeDef is not null)
        {
            var methodEntity = typeDef.Methods.FirstOrDefault(m => m.Name == methodName);
            if (methodEntity is not null)
            {
                csharpCode = decompiler.DecompileAsString(methodEntity.MetadataToken);
            }
        }

        // 2. Indexed IL via Mono.Cecil
        var ilSb = new StringBuilder();
        using var asm = AssemblyDefinition.ReadAssembly(assemblyPath, new ReaderParameters { InMemory = true });
        var cecilType = asm.MainModule.Types.FirstOrDefault(t => t.FullName == typeName || t.Name == typeName);
        var cecilMethod = cecilType?.Methods.FirstOrDefault(m => m.Name == methodName && m.HasBody);
        if (cecilMethod is not null)
        {
            var instrs = cecilMethod.Body.Instructions;
            for (var i = 0; i < instrs.Count; i++)
            {
                var instr = instrs[i];
                ilSb.AppendLine($"[{i,4}] IL_{instr.Offset:X4}: {instr.OpCode,-12} {instr.Operand}");
            }
        }

        return JsonSerializer.Serialize(new
        {
            TypeName = typeName,
            MethodName = methodName,
            CSharp = csharpCode,
            IL = ilSb.ToString().TrimEnd()
        }, new JsonSerializerOptions { WriteIndented = true });
    }
}
