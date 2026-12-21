using System.Reflection;
#if NETCOREAPP
using System.Runtime.Loader;
#endif
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Xenon.Runtime.Security;

namespace Xenon.Runtime.Plugins;

public sealed class CompilationResult
{
    public bool Success { get; init; }
    public byte[]? AssemblyBytes { get; init; }
    public IReadOnlyList<string> Diagnostics { get; init; } = Array.Empty<string>();
    public IReadOnlyList<string> Warnings { get; init; } = Array.Empty<string>();
}

#if NETCOREAPP
internal sealed class PluginLoadContext : AssemblyLoadContext
{
    private readonly string? _dependenciesDirectory;

    public PluginLoadContext(string name, string? dependenciesDirectory = null)
        : base(name, isCollectible: true)
    {
        _dependenciesDirectory = dependenciesDirectory;
    }

    protected override Assembly? Load(AssemblyName assemblyName)
    {
        if (!string.IsNullOrEmpty(_dependenciesDirectory) && Directory.Exists(_dependenciesDirectory))
        {
            var candidate = Path.Combine(_dependenciesDirectory, $"{assemblyName.Name}.dll");
            if (File.Exists(candidate))
            {
                using var ms = new MemoryStream(File.ReadAllBytes(candidate));
                return LoadFromStream(ms);
            }
        }
        return null;
    }
}
#else
internal sealed class PluginLoadContext
{
    private readonly string? _dependenciesDirectory;

    public PluginLoadContext(string name, string? dependenciesDirectory = null)
    {
        _dependenciesDirectory = dependenciesDirectory;
    }

    public Assembly LoadFromStream(Stream stream)
    {
        using var ms = new MemoryStream();
        stream.CopyTo(ms);
        return Assembly.Load(ms.ToArray());
    }

    public void Unload() { }
}
#endif

public static class RoslynCompiler
{
    private const string FullGlobalUsings = """
        global using System;
        global using System.Collections.Generic;
        global using System.Linq;
        global using System.Threading.Tasks;
        global using Xenon.Runtime.Plugins;
        global using Xenon.Runtime.Hooks;
        global using Xenon.Runtime.Permissions;
        global using Xenon.Runtime.Storage;
        global using Oxide.Core;
        global using Oxide.Core.Configuration;
        global using Oxide.Core.Plugins;
        global using Oxide.Core.Libraries;
        global using Oxide.Core.Libraries.Covalence;
        global using Oxide.Game.Rust.Libraries;
        global using Oxide.Plugins;
        """;

    private const string SandboxGlobalUsings = """
        global using System;
        global using System.Collections.Generic;
        global using System.Linq;
        global using Xenon.Runtime.Plugins;
        global using Xenon.Runtime.Hooks;
        global using Xenon.Runtime.Permissions;
        global using Xenon.Runtime.Storage;
        global using Oxide.Core;
        global using Oxide.Core.Configuration;
        global using Oxide.Core.Plugins;
        global using Oxide.Core.Libraries;
        global using Oxide.Core.Libraries.Covalence;
        global using Oxide.Game.Rust.Libraries;
        global using Oxide.Plugins;
        """;

    private static readonly string[] SandboxBlockedAssemblyPrefixes =
    {
        "System.Net",
        "System.Diagnostics.Process",
        "System.Threading.Thread",
        "System.IO.FileSystem"
    };

    public static CompilationResult CompileFile(
        string filePath,
        bool sandboxMode = false,
        string? dependenciesDirectory = null)
    {
        var source = File.ReadAllText(filePath);
        var assemblyName = $"XenonPlugin_{Path.GetFileNameWithoutExtension(filePath)}_{Guid.NewGuid():N}";
        return CompileSource(source, assemblyName, filePath, sandboxMode, dependenciesDirectory);
    }

    public static CompilationResult CompileSource(
        string source,
        string assemblyName,
        string? filePath = null,
        bool sandboxMode = false,
        string? dependenciesDirectory = null)
    {
        if (sandboxMode)
        {
            var violations = ScriptSecurityScanner.CheckSandboxViolations(source);
            if (violations.Count > 0)
            {
                return new CompilationResult
                {
                    Success = false,
                    Diagnostics = violations.Select(v => $"[SANDBOX] Disallowed API or namespace: '{v}'").ToArray()
                };
            }
        }

        var globalTree = CSharpSyntaxTree.ParseText(
            sandboxMode ? SandboxGlobalUsings : FullGlobalUsings,
            path: "__XenonGlobalUsings.g.cs");
        var syntaxTree = CSharpSyntaxTree.ParseText(source, path: filePath ?? string.Empty);

        var seenPaths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var references = new List<MetadataReference>();
        foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
        {
            if (asm.IsDynamic || string.IsNullOrWhiteSpace(asm.Location)) continue;
            if (sandboxMode && IsBlockedInSandbox(asm.GetName().Name)) continue;
            if (seenPaths.Add(asm.Location))
                references.Add(MetadataReference.CreateFromFile(asm.Location));
        }

        if (!sandboxMode && !string.IsNullOrEmpty(dependenciesDirectory) && Directory.Exists(dependenciesDirectory))
        {
            foreach (var dll in Directory.GetFiles(dependenciesDirectory, "*.dll"))
            {
                if (seenPaths.Add(dll))
                {
                    references.Add(MetadataReference.CreateFromFile(dll));
                }
            }
        }

        var compilation = CSharpCompilation.Create(
            assemblyName,
            new[] { globalTree, syntaxTree },
            references,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary)
                .WithOptimizationLevel(OptimizationLevel.Release));

        if (sandboxMode)
        {
            var semanticViolations = CheckSemanticSandbox(compilation, syntaxTree);
            if (semanticViolations.Count > 0)
            {
                return new CompilationResult
                {
                    Success = false,
                    Diagnostics = semanticViolations
                };
            }
        }

        using var ms = new MemoryStream();
        var emitResult = compilation.Emit(ms);

        var warnings = emitResult.Diagnostics
            .Where(d => d.Severity == DiagnosticSeverity.Warning)
            .Select(d => d.ToString())
            .ToArray();

        if (!emitResult.Success)
        {
            var errors = emitResult.Diagnostics
                .Where(d => d.Severity == DiagnosticSeverity.Error)
                .Select(d => d.ToString())
                .ToArray();

            return new CompilationResult
            {
                Success = false,
                Diagnostics = errors,
                Warnings = warnings
            };
        }

        return new CompilationResult
        {
            Success = true,
            AssemblyBytes = ms.ToArray(),
            Warnings = warnings
        };
    }

    private static bool IsBlockedInSandbox(string? assemblyName)
    {
        if (string.IsNullOrEmpty(assemblyName)) return false;
        return SandboxBlockedAssemblyPrefixes.Any(p =>
            assemblyName.StartsWith(p, StringComparison.OrdinalIgnoreCase));
    }

    private static IReadOnlyList<string> CheckSemanticSandbox(CSharpCompilation compilation, SyntaxTree tree)
    {
        var model = compilation.GetSemanticModel(tree);
        var root = tree.GetRoot();
        var violations = new HashSet<string>(StringComparer.Ordinal);

        foreach (var node in root.DescendantNodes())
        {
            var symbol = model.GetSymbolInfo(node).Symbol;
            if (symbol is null) continue;

            var ns = symbol.ContainingNamespace?.ToDisplayString() ?? string.Empty;
            var full = symbol.ToDisplayString();

            if (ns.StartsWith("System.Threading", StringComparison.Ordinal) ||
                ns.StartsWith("System.Net", StringComparison.Ordinal) ||
                ns.StartsWith("System.Diagnostics", StringComparison.Ordinal) && full.Contains("Process", StringComparison.Ordinal) ||
                ns.StartsWith("System.Runtime.InteropServices", StringComparison.Ordinal) ||
                full.StartsWith("System.Environment.Exit", StringComparison.Ordinal) ||
                full.StartsWith("System.Reflection.Assembly.Load", StringComparison.Ordinal))
            {
                violations.Add($"[SANDBOX] Disallowed symbol '{full}'");
            }
        }

        return violations.ToArray();
    }
}
