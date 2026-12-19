using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Xenon.Runtime.Security;

public sealed class SecurityScanResult
{
    public required string FileHash { get; init; }
    public required IReadOnlyList<string> Findings { get; init; }
    public bool HasWarnings => Findings.Count > 0;
}

public sealed class ScriptSecurityScanner
{
    private static readonly (string Category, Regex Pattern)[] RiskyPatterns =
    {
        ("Threading", new(@"\b(System\.Threading|new\s+Thread\b|ThreadPool\.|Task\.Run\b)", RegexOptions.Compiled)),
        ("Networking", new(@"\b(System\.Net|HttpClient|WebClient|Socket|TcpClient|UdpClient|webrequest\.)", RegexOptions.Compiled)),
        ("Process Execution", new(@"\b(System\.Diagnostics\.Process|Process\.Start\b)", RegexOptions.Compiled)),
        ("Native / Unsafe", new(@"\b(DllImport|System\.Runtime\.InteropServices|Marshal\.|unsafe\s)", RegexOptions.Compiled)),
        ("Dynamic Assembly / Reflection", new(@"\b(Assembly\.Load|AssemblyLoadContext|Activator\.CreateInstance)\b", RegexOptions.Compiled)),
        ("Filesystem Write/Delete", new(@"\b(File\.Delete|File\.Write|Directory\.Delete|FileStream)\b", RegexOptions.Compiled))
    };

    private static readonly string[] SandboxBlockedTokens =
    {
        "System.Threading",
        "System.Net",
        "System.Diagnostics.Process",
        "System.Runtime.InteropServices",
        "DllImport",
        "Process.Start",
        "HttpClient",
        "WebClient",
        "TcpClient",
        "UdpClient",
        "ThreadPool",
        "Assembly.Load"
    };

    private readonly string _approvedPath;
    private readonly Dictionary<string, string> _approvedHashes;
    private readonly object _lock = new();

    public ScriptSecurityScanner(string dataDirectory)
    {
        Directory.CreateDirectory(dataDirectory);
        _approvedPath = Path.Combine(dataDirectory, "approved_scripts.json");
        _approvedHashes = Load();
    }

    public static SecurityScanResult ScanSource(string source)
    {
        using var sha = SHA256.Create();
        var hash = BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(source))).Replace("-", "");
        var findings = new List<string>();

        foreach (var (category, regex) in RiskyPatterns)
        {
            var matches = regex.Matches(source);
            if (matches.Count > 0)
            {
                var samples = matches.Select(m => m.Value).Distinct().Take(3);
                findings.Add($"{category}: {string.Join(", ", samples)}");
            }
        }

        return new SecurityScanResult
        {
            FileHash = hash,
            Findings = findings
        };
    }

    public static IReadOnlyList<string> CheckSandboxViolations(string source)
    {
        var violations = new List<string>();
        foreach (var token in SandboxBlockedTokens)
        {
            if (source.Contains(token, StringComparison.Ordinal))
                violations.Add(token);
        }
        return violations;
    }

    public bool IsApproved(string pluginName, string fileHash)
    {
        lock (_lock)
        {
            return _approvedHashes.TryGetValue(pluginName, out var saved) &&
                   string.Equals(saved, fileHash, StringComparison.OrdinalIgnoreCase);
        }
    }

    public void MarkApproved(string pluginName, string fileHash)
    {
        lock (_lock)
        {
            _approvedHashes[pluginName] = fileHash;
            File.WriteAllText(_approvedPath, JsonSerializer.Serialize(_approvedHashes, new JsonSerializerOptions { WriteIndented = true }));
        }
    }

    private Dictionary<string, string> Load()
    {
        if (!File.Exists(_approvedPath))
            return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        try
        {
            return JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(_approvedPath))
                   ?? new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        }
        catch
        {
            return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        }
    }
}
