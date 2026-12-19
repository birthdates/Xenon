using Mono.Cecil.Cil;
using Xenon.Patcher.Patching;
using Xenon.Runtime.Plugins;
using Xenon.Runtime.Security;
using Xunit;

namespace Xenon.Tests;

public sealed class SecurityAndPatcherTests
{
    [Fact]
    public void Sandbox_Blocks_TypeAlias_Bypass()
    {
        var source = """
            using BadAlias = System.Threading.Thread;
            public class MaliciousPlugin : Plugin
            {
                public void OnStartup() => BadAlias.Sleep(1);
            }
            """;

        var result = RoslynCompiler.CompileSource(source, "SandboxTest", sandboxMode: true);
        Assert.False(result.Success);
        Assert.NotEmpty(result.Diagnostics);
    }

    [Fact]
    public void SecurityScanner_Flags_Risky_APIs()
    {
        var scan = ScriptSecurityScanner.ScanSource("var p = System.Diagnostics.Process.Start(\"ls\");");
        Assert.True(scan.HasWarnings);
        Assert.Contains(scan.Findings, f => f.Contains("Process Execution"));
    }

    [Fact]
    public void TryRelocateByPattern_Finds_Shifted_Index()
    {
        var col = new Mono.Collections.Generic.Collection<Instruction>
        {
            Instruction.Create(OpCodes.Nop),
            Instruction.Create(OpCodes.Nop),
            Instruction.Create(OpCodes.Ldarg_0),
            Instruction.Create(OpCodes.Ldc_I4_1),
            Instruction.Create(OpCodes.Ret)
        };

        var found = AssemblyPatcher.TryRelocateByPattern(col, new[] { "Ldarg_0", "Ldc_I4_1", "Ret" }, out var idx);
        Assert.True(found);
        Assert.Equal(2, idx);
    }
}
