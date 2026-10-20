using System.Drawing;

namespace StepAnimator.Core.Model;

/// <summary>色の系統。実際の色は画面側 (App) が決める。</summary>
public enum Tone
{
    Neutral,
    Blue,
    Green,
    Orange,
    Red,
    Purple,
    Gray,
}

/// <summary>窓の種類。タイトルバーの色と中身の地の色が変わる。</summary>
public enum WinKind
{
    VisualStudio,
    Explorer,
    Browser,
    Terminal,
    Document,
    Dialog,
    Ssms,
    Viewer,
    Installer,
    Pane,
}

/// <summary>行の並べ方。</summary>
public enum LinesStyle
{
    /// <summary>コード。行番号つき・等幅。</summary>
    Code,

    /// <summary>端末。「&gt; 」で始まる行は 1 文字ずつ打ち込む。</summary>
    Terminal,

    /// <summary>フォルダーの木。末尾が「/」の行はフォルダー。</summary>
    Tree,

    /// <summary>箇条書き。</summary>
    Bullets,

    /// <summary>普通の文章。</summary>
    Plain,
}

/// <summary>ファイルの種類 (アイコンの色と文字)。</summary>
public enum FileKind
{
    Folder,
    Cs,
    Proj,
    Sln,
    Sql,
    Json,
    Html,
    Css,
    Md,
    Ps1,
    Cmd,
    Dll,
    Exe,
    Csv,
    Xlsx,
    Docx,
    Png,
    Bak,
    Ico,
    Js,
    Ts,
    Py,
    Java,
    C,
    Sh,
    Xml,
    Txt,
    Pptx,
    Pdf,
    Zip,
    Vue,
    Other,
}

/// <summary>ファイル名から種類を推し量る。</summary>
public static class FileKinds
{
    /// <summary>名前の拡張子から種類を返す。知らない拡張子は null。末尾が「/」ならフォルダー。</summary>
    public static FileKind? Of(string name)
    {
        if (name.EndsWith('/')) return FileKind.Folder;
        var ext = Path.GetExtension(name.Split(' ', '　', '（', '(')[0]).ToLowerInvariant();
        return ext switch
        {
            ".cs" => FileKind.Cs,
            ".csproj" => FileKind.Proj,
            ".slnx" or ".sln" => FileKind.Sln,
            ".sql" => FileKind.Sql,
            ".json" => FileKind.Json,
            ".html" or ".htm" or ".cshtml" => FileKind.Html,
            ".css" => FileKind.Css,
            ".md" => FileKind.Md,
            ".ps1" or ".psm1" => FileKind.Ps1,
            ".cmd" or ".bat" => FileKind.Cmd,
            ".dll" => FileKind.Dll,
            ".exe" => FileKind.Exe,
            ".csv" => FileKind.Csv,
            ".xlsx" or ".xlsm" => FileKind.Xlsx,
            ".docx" => FileKind.Docx,
            ".png" or ".jpg" or ".jpeg" or ".svg" or ".gif" => FileKind.Png,
            ".bak" => FileKind.Bak,
            ".ico" => FileKind.Ico,
            ".js" or ".mjs" or ".jsx" or ".cjs" => FileKind.Js,
            ".ts" or ".tsx" => FileKind.Ts,
            ".py" => FileKind.Py,
            ".java" or ".jar" or ".class" => FileKind.Java,
            ".c" or ".h" => FileKind.C,
            ".sh" => FileKind.Sh,
            ".xml" or ".yaml" or ".yml" or ".gradle" or ".cfg" or ".conf" => FileKind.Xml,
            ".txt" or ".log" => FileKind.Txt,
            ".pptx" => FileKind.Pptx,
            ".pdf" => FileKind.Pdf,
            ".zip" => FileKind.Zip,
            ".vue" => FileKind.Vue,
            _ => null,
        };
    }
}

/// <summary>
/// 場面に置く部品 1 つ。<see cref="Beat"/> 番目の操作のときに現れ、
/// <see cref="Until"/> 番目の操作が始まると消える (null なら手順の終わりまで残る)。
/// </summary>
public abstract class Element
{
    /// <summary>何番目の操作 (0 始まり) で現れるか。</summary>
    public int Beat { get; internal set; }

    /// <summary>同じ操作の中で何番目に現れるか。</summary>
    public int Order { get; internal set; }

    /// <summary>この番号の操作が始まったら消す。</summary>
    public int? Until { get; internal set; }

    /// <summary>現れる時刻 (手順の頭からの秒)。<see cref="Timeline"/> が決める。</summary>
    public double Start { get; internal set; }

    /// <summary>現れきるまでの秒。</summary>
    public double Duration { get; internal set; }

    /// <summary>現れる動きにかける基本の秒。</summary>
    public abstract double BaseDuration { get; }

    /// <summary>場面の上で占める範囲 (はみ出し検査用)。</summary>
    public abstract RectangleF Bounds { get; }
}

/// <summary>アプリの窓 (Visual Studio・ブラウザー・端末など)。</summary>
public sealed class WindowEl(RectangleF r, string title, WinKind kind) : Element
{
    public RectangleF R { get; } = r;
    public string Title { get; } = title;
    public WinKind Kind { get; } = kind;
    public override double BaseDuration => 0.45;
    public override RectangleF Bounds => R;
}

/// <summary>四角い箱 (部品・層・区分など)。</summary>
public sealed class BoxEl(RectangleF r, string text, Tone tone, string? sub) : Element
{
    public RectangleF R { get; } = r;
    public string Text { get; } = text;
    public Tone Tone { get; } = tone;
    public string? Sub { get; } = sub;
    public override double BaseDuration => 0.4;
    public override RectangleF Bounds => R;
}

/// <summary>矢印。始点から終点へ伸びる。</summary>
public sealed class ArrowEl(PointF a, PointF b, string? label, Tone tone) : Element
{
    public PointF A { get; } = a;
    public PointF B { get; } = b;
    public string? Label { get; } = label;
    public Tone Tone { get; } = tone;
    public override double BaseDuration => 0.5;

    public override RectangleF Bounds => RectangleF.FromLTRB(
        Math.Min(A.X, B.X), Math.Min(A.Y, B.Y), Math.Max(A.X, B.X), Math.Max(A.Y, B.Y));
}

/// <summary>文字。改行 (\n) で複数行。</summary>
public sealed class TextEl(float x, float y, string text, float size, Tone tone, bool bold) : Element
{
    public float X { get; } = x;
    public float Y { get; } = y;
    public string Text { get; } = text;
    public float Size { get; } = size;
    public Tone Tone { get; } = tone;
    public bool Bold { get; } = bold;
    public override double BaseDuration => 0.3;
    public override RectangleF Bounds => new(X, Y, 1, Size);
}

/// <summary>複数行 (コード・端末・フォルダーの木・箇条書き)。1 行ずつ現れる。</summary>
public sealed class LinesEl(RectangleF r, string[] lines, LinesStyle style, float size) : Element
{
    public RectangleF R { get; } = r;
    public string[] Lines { get; } = lines;
    public LinesStyle Style { get; } = style;
    public float Size { get; } = size;
    public float LineHeight => Size * 1.55f;

    /// <summary>コードの行番号の始まり (続きのコードを別の部品で足すとき)。</summary>
    public int FirstNumber { get; init; } = 1;

    public override double BaseDuration
    {
        get
        {
            if (Style != LinesStyle.Terminal) return Math.Max(0.4, 0.2 * Lines.Length);
            // 端末は打ち込む行に時間をかけ、出力行はすばやく出す
            double d = 0;
            foreach (var l in Lines) d += l.StartsWith("> ", StringComparison.Ordinal) ? 0.25 + 0.035 * l.Length : 0.12;
            return Math.Max(0.4, d);
        }
    }

    public override RectangleF Bounds => R;
}

/// <summary>表。見出し行のあと、1 行ずつ埋まる。セル先頭の ! は赤、+ は緑、? は橙で示す。</summary>
public sealed class TableEl(RectangleF r, string[] header, string[][] rows, float[] weights, float size) : Element
{
    public RectangleF R { get; } = r;
    public string[] Header { get; } = header;
    public string[][] Rows { get; } = rows;
    public float[] Weights { get; } = weights;
    public float Size { get; } = size;
    public float RowHeight => Size * 1.9f;

    /// <summary>見出し行を描くか (前の表の続きの行を足すときは描かない)。</summary>
    public bool ShowHeader { get; init; } = true;

    public override double BaseDuration => 0.3 + 0.28 * Rows.Length;
    public override RectangleF Bounds => new(R.X, R.Y, R.Width, RowHeight * (Rows.Length + (ShowHeader ? 1 : 0)));
}

/// <summary>マウスの操作。直前の位置からポインターが動いてきて押す。</summary>
public sealed class ClickEl(PointF from, PointF to, string caption) : Element
{
    public PointF From { get; } = from;
    public PointF To { get; } = to;
    public string Caption { get; } = caption;
    public override double BaseDuration => 1.0;
    public override RectangleF Bounds => new(To.X, To.Y, 1, 1);
}

/// <summary>入力欄。値を 1 文字ずつ打ち込む。</summary>
public sealed class FieldEl(RectangleF r, string label, string value) : Element
{
    public RectangleF R { get; } = r;
    public string Label { get; } = label;
    public string Value { get; } = value;
    public override double BaseDuration => 0.35 + 0.045 * Value.Length;
    public override RectangleF Bounds => R;
}

/// <summary>ボタン。</summary>
public sealed class ButtonEl(RectangleF r, string text, bool primary) : Element
{
    public RectangleF R { get; } = r;
    public string Text { get; } = text;
    public bool Primary { get; } = primary;
    public override double BaseDuration => 0.3;
    public override RectangleF Bounds => R;
}

/// <summary>判子 (完了・自動生成など)。大きく押されて縮む。</summary>
public sealed class StampEl(float x, float y, string text, Tone tone) : Element
{
    public float X { get; } = x;
    public float Y { get; } = y;
    public string Text { get; } = text;
    public Tone Tone { get; } = tone;
    public override double BaseDuration => 0.45;
    public override RectangleF Bounds => new(X - 40, Y - 16, 80, 32);
}

/// <summary>ファイルのアイコン。上から落ちてくる。</summary>
public sealed class FileEl(float x, float y, string name, FileKind kind) : Element
{
    public float X { get; } = x;
    public float Y { get; } = y;
    public string Name { get; } = name;
    public FileKind Kind { get; } = kind;
    public override double BaseDuration => 0.4;
    public override RectangleF Bounds => new(X, Y, 40, 48);
}

/// <summary>注目枠。点線の枠と注記。</summary>
public sealed class MarkEl(RectangleF r, string? note, bool below) : Element
{
    public RectangleF R { get; } = r;
    public string? Note { get; } = note;
    public bool Below { get; } = below;
    public override double BaseDuration => 0.5;
    public override RectangleF Bounds => R;
}

/// <summary>進み具合の棒。</summary>
public sealed class BarEl(RectangleF r, string label) : Element
{
    public RectangleF R { get; } = r;
    public string Label { get; } = label;
    public override double BaseDuration => 1.2;
    public override RectangleF Bounds => R;
}

/// <summary>チェックボックス。</summary>
public sealed class CheckEl(float x, float y, string text, bool check) : Element
{
    public float X { get; } = x;
    public float Y { get; } = y;
    public string Text { get; } = text;
    public bool Check { get; } = check;
    public override double BaseDuration => 0.4;
    public override RectangleF Bounds => new(X, Y, 16, 16);
}

/// <summary>メニュー。開いてから <see cref="Selected"/> 番目が選ばれる。</summary>
public sealed class MenuEl(float x, float y, string[] items, int selected) : Element
{
    public float X { get; } = x;
    public float Y { get; } = y;
    public string[] Items { get; } = items;
    public int Selected { get; } = selected;
    public const float ItemHeight = 24f;
    public override double BaseDuration => 0.7;
    public override RectangleF Bounds => new(X, Y, 1, ItemHeight * Items.Length);
}
