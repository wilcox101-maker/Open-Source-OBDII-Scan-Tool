using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Xunit;

namespace ObdLink.Core.Tests;

/// <summary>
/// v0.23.22: the project is pseudonymous (maintainer's rule: the real name stays out of public repos; the handle is
/// <c>wilcox101-maker</c>). No text file and no file name may contain the maintainer's first name or surname as a word.
/// Like <see cref="KeyGuardTests"/>, names are matched by SHA-256 of the lower-cased word, so this test never contains them.
/// The rule files <c>AGENTS.md</c> and <c>CLAUDE.md</c> are the maintainer's own and are skipped.
/// </summary>
public class PseudonymGuardTests
{
    /// <summary>SHA-256 of the lower-cased first name and surname.</summary>
    private static readonly HashSet<string> NameHashes = new(StringComparer.Ordinal)
    {
        "304528b7f627f4d57e2f066ea2a96602caecdb8ee424445f5e9e626435b5cb5a",
        "f3f6db8288de166b140e84a060e2bf6d1c5bfda314679120405ecb744171a2e2",
    };

    private static readonly string[] RuleFiles = { "AGENTS.md", "CLAUDE.md" };
    private static readonly string[] TextExt = { ".cs", ".md", ".txt", ".yml", ".yaml", ".json", ".xaml", ".csproj", ".sln", ".props", ".targets", ".ps1", ".sh", ".cmd", ".bat", ".xml", ".ini", ".abt", ".ab", ".csv", ".html", ".config", ".svg" };

    /// <summary>Letter runs not followed by a digit, so the handle's "wilcox101" is not a match but the bare surname is.</summary>
    private static readonly Regex Word = new(@"[A-Za-z]+(?![0-9])", RegexOptions.Compiled);

    internal static IEnumerable<string> NameWords(string text) =>
        Word.Matches(text).Select(m => m.Value).Where(w => NameHashes.Contains(Sha(w.ToLowerInvariant())));

    private static string Sha(string s) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(s))).ToLowerInvariant();

    private static string Root()
    {
        var d = new DirectoryInfo(AppContext.BaseDirectory);
        while (d is not null && !File.Exists(Path.Combine(d.FullName, "ObdLink.sln"))) d = d.Parent;
        return d!.FullName;
    }

    [Fact]
    public void No_file_or_file_name_contains_the_maintainers_real_name()
    {
        var root = Root();
        var hits = new List<string>();
        foreach (var f in KeyGuardTests.RepoFiles(root))
        {
            var rel = Path.GetRelativePath(root, f).Replace('\\', '/');
            if (rel.StartsWith("samples/real-logs/", StringComparison.Ordinal)) continue; // git-ignored, local only
            if (NameWords(rel).Any()) hits.Add(rel + " (file name)");
            if (RuleFiles.Contains(rel) || !TextExt.Contains(Path.GetExtension(f), StringComparer.OrdinalIgnoreCase)) continue;
            var lines = File.ReadAllLines(f);
            for (int i = 0; i < lines.Length; i++)
                if (NameWords(lines[i]).Any()) hits.Add($"{rel}:{i + 1}");
        }
        Assert.True(hits.Count == 0, "The maintainer's real name appears in: " + string.Join(", ", hits.Take(20)) + ". Use \"the maintainer\" or the handle.");
    }

    [Fact]
    public void Guard_matches_the_names_but_not_the_handle()
    {
        // The names are built from their characters so the literal never appears in the tree.
        string first = new(new[] { 'D', 'a', 'l', 'e' }), last = new(new[] { 'W', 'i', 'l', 'c', 'o', 'x' });
        Assert.Single(NameWords($"built for {first}'s truck"));
        Assert.Single(NameWords($"by {last.ToUpperInvariant()}"));
        Assert.Single(NameWords($"{first.ToLowerInvariant()}-f150.ab"));
        Assert.Empty(NameWords("maintainer: wilcox101-maker, https://github.com/wilcox101-maker"));
        Assert.Empty(NameWords("a dalek, the vale, Wilcoxon test"));
    }
}
