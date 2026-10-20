using System.Reflection;
using StepAnimator.Core.Content.Scripts;
using StepAnimator.Core.Model;

namespace StepAnimator.Core.Content;

/// <summary>
/// ③ フォルダー別の手順。Desktop\Calude の直下のフォルダー 1 つにつき台本 (JSON) が 1 つあり、
/// Content\Projects\&lt;フォルダー名&gt;.json として埋め込んである。
/// </summary>
public static class ProjectCatalog
{
    /// <summary>分類 (画面の絞り込みと並び順に使う)。</summary>
    public static readonly string[] Categories =
    [
        "業務システム（C# / .NET）",
        "Web・モバイル アプリ（JavaScript / TypeScript）",
        "Java アプリ",
        "学習ゲーム・シミュレーター",
        "ビューアー・開発支援ツール",
        "技術仕様書・パラメータシート",
        "調査報告書・解説書",
        "学習ガイド・試験対策",
        "Copilot Studio・エージェント構築",
        "提案書・申請書・統制文書",
        "構築手順書（サーバー・基盤・自動化）",
        "ツール・ポートフォリオ",
    ];

    /// <summary>収録の対象から外したフォルダー (成果物ではないもの)。</summary>
    public static readonly IReadOnlyDictionary<string, string> Excluded = new Dictionary<string, string>
    {
        ["node_modules"] = "npm の部品置き場（各プロジェクトが使うライブラリーの実体）で、作った成果物ではないため",
    };

    private static IReadOnlyList<ProjectEntry>? _all;

    /// <summary>JSON として読めなかった台本。</summary>
    public static List<string> LoadErrors { get; } = [];

    /// <summary>分類の順、同じ分類の中はフォルダー名の順。</summary>
    public static IReadOnlyList<ProjectEntry> All => _all ??= Load();

    private static List<ProjectEntry> Load()
    {
        var asm = typeof(ProjectCatalog).Assembly;
        var list = new List<ProjectEntry>();
        foreach (var name in asm.GetManifestResourceNames().Where(n => n.StartsWith("projects/", StringComparison.Ordinal)))
        {
            using var stream = asm.GetManifestResourceStream(name)!;
            using var reader = new StreamReader(stream);
            try
            {
                list.Add(new ProjectEntry(ProjectScript.Parse(reader.ReadToEnd())));
            }
            catch (System.Text.Json.JsonException ex)
            {
                // 読めない台本は飛ばして、ほかのフォルダーは見られるようにする (テストで見つける)
                LoadErrors.Add($"{name}: {ex.Message}");
            }
        }
        return list
            .OrderBy(p => Array.IndexOf(Categories, p.Category) is var i && i < 0 ? int.MaxValue : i)
            .ThenBy(p => p.Id, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    /// <summary>台本のファイルを読む (書いた台本を確かめるとき)。</summary>
    public static ProjectEntry LoadFile(string path) => new(ProjectScript.Parse(File.ReadAllText(path)));

    public static ProjectEntry? Find(string trackId) =>
        trackId.StartsWith("p:", StringComparison.Ordinal) ? All.FirstOrDefault(p => "p:" + p.Id == trackId) : null;
}

/// <summary>フォルダー 1 つ分。手順の流れは初めて使うときに組み立てる。</summary>
public sealed class ProjectEntry(ProjectScript script)
{
    public ProjectScript Script { get; } = script;
    public string Id => Script.Id;
    public string Title => Script.Title;
    public string Category => Script.Category;
    public string Kind => Script.Kind;
    public string KindLabel => Kind switch { "dev" => "開発", "research" => "調査結果", _ => "開発＋調査結果" };
    public int StepCount => Script.Chapters.Sum(c => c.Steps.Count);
    public int OpCount => Script.Chapters.Sum(c => c.Steps.Sum(s => s.Ops.Count));

    private Track? _track;
    private ScriptLayout? _layout;

    public Track Track
    {
        get
        {
            if (_track is null)
            {
                _layout = new ScriptLayout();
                _track = _layout.Build(Script);
            }
            return _track;
        }
    }

    /// <summary>組み立てたときに見つかった問題 (直さないといけないこと)。</summary>
    public IReadOnlyList<string> Problems => (_ = Track) is null ? [] : _layout!.Problems.Distinct().ToList();

    /// <summary>組み立てたときの注意 (文字を切り詰めた など)。</summary>
    public IReadOnlyList<string> Warnings => (_ = Track) is null ? [] : _layout!.Warnings.Distinct().ToList();
}
