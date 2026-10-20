using System.Text.Json;
using System.Text.Json.Serialization;

namespace StepAnimator.Core.Content.Scripts;

/// <summary>
/// フォルダー 1 つ分の手順の台本 (JSON)。座標は書かず、何を見せるかだけを書く。
/// 置き場所は <see cref="ScriptLayout"/> が自動で決める。
/// 書き方は Content\Projects\README.md を参照。
/// </summary>
public sealed class ProjectScript
{
    /// <summary>フォルダー名 (Desktop\Calude の直下)。</summary>
    public string Id { get; set; } = "";

    /// <summary>成果物の名前 (README の見出しなど)。</summary>
    public string Title { get; set; } = "";

    /// <summary>分類 (<see cref="ProjectCatalog.Categories"/> のどれか)。</summary>
    public string Category { get; set; } = "";

    /// <summary>dev = プログラム / research = 調査結果・文書 / mixed = 両方。</summary>
    public string Kind { get; set; } = "";

    /// <summary>何をどう作ったかの一言 (60〜140 字)。</summary>
    public string Summary { get; set; } = "";

    /// <summary>使った技術・形式 (C#、HTML、Excel など)。</summary>
    public List<string> Tech { get; set; } = [];

    public List<ChapterScript> Chapters { get; set; } = [];

    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
    };

    public static ProjectScript Parse(string json) =>
        JsonSerializer.Deserialize<ProjectScript>(json, Options) ?? throw new JsonException("台本が空です。");
}

public sealed class ChapterScript
{
    public string Title { get; set; } = "";
    public List<StepScript> Steps { get; set; } = [];
}

public sealed class StepScript
{
    public string Title { get; set; } = "";
    public string Aim { get; set; } = "";

    /// <summary>最初に開く画面。操作の途中で <see cref="OpScript.Screen"/> で切り替えられる。</summary>
    public ScreenScript? Screen { get; set; }

    public List<OpScript> Ops { get; set; } = [];

    /// <summary>確認すること。</summary>
    public List<string> Ok { get; set; } = [];

    /// <summary>つまずきやすい点。</summary>
    public List<string> Pit { get; set; } = [];

    /// <summary>参考にした実物 (フォルダー\ファイル)。</summary>
    public List<string> Ref { get; set; } = [];
}

/// <summary>画面 (窓) の種類と題名。</summary>
public sealed class ScreenScript
{
    /// <summary>
    /// terminal / editor / doc / browser / explorer / dialog / viewer / installer / vs / ssms / stage (窓なし)。
    /// </summary>
    public string Type { get; set; } = "stage";

    /// <summary>窓の題名 (browser は URL、editor はファイル名、explorer はフォルダーの場所)。</summary>
    public string? Title { get; set; }
}

/// <summary>操作 1 つ。text は必ず書き、そのほかに場面へ足すものを 1 つ以上書く。</summary>
public sealed class OpScript
{
    /// <summary>操作の文 (1 行 = 1 操作)。</summary>
    public string Text { get; set; } = "";

    /// <summary>この操作で画面を切り替える。</summary>
    public ScreenScript? Screen { get; set; }

    /// <summary>画面の中身を消してから足す (新しいページ)。</summary>
    public bool Clear { get; set; }

    /// <summary>太字の小見出し。</summary>
    public string? Heading { get; set; }

    /// <summary>
    /// 行。並べ方は画面で決まる (terminal = 端末、editor = コード、explorer = フォルダーの木、それ以外 = 箇条書き)。
    /// 行頭の * は色付きで目立たせる。端末で「&gt; 」から始まる行は打ち込むコマンド。
    /// </summary>
    public List<string>? Lines { get; set; }

    /// <summary>行の並べ方を明示する: code / terminal / tree / bullets / plain。</summary>
    public string? Style { get; set; }

    /// <summary>表の見出し。書くと新しい表になる (書かなければ前の表の続きの行)。</summary>
    public List<string>? Columns { get; set; }

    /// <summary>表の行。セル先頭の ! は赤、+ は緑、? は橙。</summary>
    public List<List<string>>? Rows { get; set; }

    /// <summary>箱 (部品・層・段階)。</summary>
    public List<BoxScript>? Boxes { get; set; }

    /// <summary>箱を矢印でつなぐ (左から右へ流れる)。</summary>
    public bool Flow { get; set; }

    /// <summary>入力欄 (値を 1 文字ずつ打ち込む)。</summary>
    public List<FieldScript>? Fields { get; set; }

    /// <summary>チェックボックス (先頭が「-」ならチェックなし)。</summary>
    public List<string>? Checks { get; set; }

    /// <summary>押すボタン。</summary>
    public string? Button { get; set; }

    /// <summary>ファイルのアイコン (末尾が / ならフォルダー)。</summary>
    public List<string>? Files { get; set; }

    /// <summary>進み具合の棒 (ビルド・インストール・発行など)。</summary>
    public string? Progress { get; set; }

    /// <summary>開いて選ぶメニュー。</summary>
    public MenuScript? Menu { get; set; }

    /// <summary>この操作で足したものを点線の枠で囲み、注記を付ける。</summary>
    public string? Mark { get; set; }

    /// <summary>この操作で足したものをポインターで押す (「クリック」「ダブルクリック」など)。</summary>
    public string? Click { get; set; }

    /// <summary>右側の説明の箱。</summary>
    public NoteScript? Note { get; set; }

    /// <summary>判子 (「完了」「ビルド成功」など、短く)。</summary>
    public string? Stamp { get; set; }
}

public sealed class BoxScript
{
    public string Title { get; set; } = "";
    public string? Text { get; set; }

    /// <summary>blue / green / orange / red / purple / gray / neutral。</summary>
    public string? Tone { get; set; }
}

public sealed class FieldScript
{
    public string Label { get; set; } = "";
    public string Value { get; set; } = "";
}

public sealed class MenuScript
{
    public List<string> Items { get; set; } = [];
    public int Selected { get; set; }
}

public sealed class NoteScript
{
    public string Title { get; set; } = "";
    public string? Text { get; set; }
    public string? Tone { get; set; }
}
