using System.Drawing;

namespace StepAnimator.Core.Model;

/// <summary>手順の流れを章・手順の順に組み立てる。手順番号は通し番号で自動的に振る。</summary>
public sealed class TrackBuilder(string id, string title, string summary)
{
    private readonly List<(string Title, Action<ChapterBuilder> Build)> _chapters = [];

    public TrackBuilder Chapter(string title, Action<ChapterBuilder> build)
    {
        _chapters.Add((title, build));
        return this;
    }

    public Track Build()
    {
        var chapters = new List<Chapter>();
        var stepNo = 1;
        for (var i = 0; i < _chapters.Count; i++)
        {
            var cb = new ChapterBuilder();
            _chapters[i].Build(cb);
            var steps = new List<Step>();
            foreach (var def in cb.Items)
            {
                var sb = new StepBuilder();
                def.Build(sb);
                foreach (var x in def.Checks) sb.Ok(x);
                foreach (var x in def.Pitfalls) sb.Pit(x);
                foreach (var x in def.References) sb.Ref(x);
                steps.Add(sb.Build(stepNo++, def.Title, def.Aim));
            }
            var chapter = new Chapter { Number = i + 1, Title = _chapters[i].Title, Steps = steps };
            foreach (var s in steps) s.Chapter = chapter;
            chapters.Add(chapter);
        }
        return new Track { Id = id, Title = title, Summary = summary, Chapters = chapters };
    }
}

public sealed class ChapterBuilder
{
    internal sealed record StepDef(string Title, string Aim, Action<StepBuilder> Build)
    {
        public List<string> Checks { get; } = [];
        public List<string> Pitfalls { get; } = [];
        public List<string> References { get; } = [];
    }

    internal List<StepDef> Items { get; } = [];

    /// <summary>手順を 1 つ足す。続けて書いた Ok / Pit / Ref はこの手順に付く。</summary>
    public ChapterBuilder Step(string title, string aim, Action<StepBuilder> build)
    {
        Items.Add(new StepDef(title, aim, build));
        return this;
    }

    /// <summary>直前の手順で確認できること。</summary>
    public ChapterBuilder Ok(string text)
    {
        Items[^1].Checks.Add(text);
        return this;
    }

    /// <summary>直前の手順のつまずきやすい点。</summary>
    public ChapterBuilder Pit(string text)
    {
        Items[^1].Pitfalls.Add(text);
        return this;
    }

    /// <summary>直前の手順で参考にした実物。</summary>
    public ChapterBuilder Ref(string text)
    {
        Items[^1].References.Add(text);
        return this;
    }
}

/// <summary>
/// 手順 1 つ分の場面を組み立てる。<see cref="Op"/> で操作を始め、
/// そのあとに置いた部品はその操作のときに現れる。場面は 960×540 の座標で描く。
/// </summary>
public sealed class StepBuilder
{
    public const float W = 960;
    public const float H = 540;

    private readonly List<Beat> _beats = [];
    private readonly List<Element> _elements = [];
    private readonly List<string> _checks = [];
    private readonly List<string> _pitfalls = [];
    private readonly List<string> _refs = [];
    private PointF _cursor = new(W / 2, H - 40);
    private int _order;

    /// <summary>次の操作を始める。</summary>
    public StepBuilder Op(string text)
    {
        _beats.Add(new Beat(text));
        _order = 0;
        return this;
    }

    public T Add<T>(T e) where T : Element
    {
        if (_beats.Count == 0) throw new InvalidOperationException("Op() で操作を始めてから部品を置いてください。");
        e.Beat = _beats.Count - 1;
        e.Order = _order++;
        _elements.Add(e);
        return e;
    }

    /// <summary>いまの操作が始まった時点で、指定した部品を消す (ダイアログを閉じるなど)。</summary>
    public void Close(params Element[] elements)
    {
        foreach (var e in elements) e.Until = _beats.Count - 1;
    }

    public WindowEl Win(float x, float y, float w, float h, string title, WinKind kind) =>
        Add(new WindowEl(new RectangleF(x, y, w, h), title, kind));

    public BoxEl Box(float x, float y, float w, float h, string text, Tone tone = Tone.Blue, string? sub = null) =>
        Add(new BoxEl(new RectangleF(x, y, w, h), text, tone, sub));

    public ArrowEl Arrow(float x1, float y1, float x2, float y2, string? label = null, Tone tone = Tone.Gray) =>
        Add(new ArrowEl(new PointF(x1, y1), new PointF(x2, y2), label, tone));

    public TextEl Text(float x, float y, string text, float size = 15, Tone tone = Tone.Neutral, bool bold = false) =>
        Add(new TextEl(x, y, text, size, tone, bold));

    public LinesEl Lines(float x, float y, float w, float h, LinesStyle style, float size, params string[] lines) =>
        Add(new LinesEl(new RectangleF(x, y, w, h), lines, style, size));

    public LinesEl Code(float x, float y, float w, float h, params string[] lines) =>
        Lines(x, y, w, h, LinesStyle.Code, 12, lines);

    public LinesEl Term(float x, float y, float w, float h, params string[] lines) =>
        Lines(x, y, w, h, LinesStyle.Terminal, 13, lines);

    public LinesEl Tree(float x, float y, float w, float h, params string[] lines) =>
        Lines(x, y, w, h, LinesStyle.Tree, 14, lines);

    public LinesEl Bullets(float x, float y, float w, float h, params string[] lines) =>
        Lines(x, y, w, h, LinesStyle.Bullets, 15, lines);

    public TableEl Table(float x, float y, float w, float[] weights, string[] header, params string[][] rows) =>
        Add(new TableEl(new RectangleF(x, y, w, 0), header, rows, weights, 13));

    /// <summary>ポインターを動かして押す。caption は「クリック」「右クリック」「ダブルクリック」など。</summary>
    public ClickEl Click(float x, float y, string caption = "クリック")
    {
        var e = Add(new ClickEl(_cursor, new PointF(x, y), caption));
        _cursor = new PointF(x, y);
        return e;
    }

    public FieldEl Field(float x, float y, float w, string label, string value) =>
        Add(new FieldEl(new RectangleF(x, y, w, 28), label, value));

    public ButtonEl Button(float x, float y, float w, string text, bool primary = false) =>
        Add(new ButtonEl(new RectangleF(x, y, w, 30), text, primary));

    public StampEl Stamp(float x, float y, string text, Tone tone = Tone.Green) =>
        Add(new StampEl(x, y, text, tone));

    public FileEl File(float x, float y, string name, FileKind kind) =>
        Add(new FileEl(x, y, name, kind));

    /// <summary>注目枠。注記は枠の上に出す (below なら枠の下)。</summary>
    public MarkEl Mark(float x, float y, float w, float h, string? note = null, bool below = false) =>
        Add(new MarkEl(new RectangleF(x, y, w, h), note, below));

    public BarEl Bar(float x, float y, float w, string label) =>
        Add(new BarEl(new RectangleF(x, y, w, 22), label));

    public CheckEl CheckBox(float x, float y, string text, bool check = true) =>
        Add(new CheckEl(x, y, text, check));

    public MenuEl Menu(float x, float y, int selected, params string[] items) =>
        Add(new MenuEl(x, y, items, selected));

    /// <summary>この手順で確認できること。</summary>
    public StepBuilder Ok(string text)
    {
        _checks.Add(text);
        return this;
    }

    /// <summary>つまずきやすい点。</summary>
    public StepBuilder Pit(string text)
    {
        _pitfalls.Add(text);
        return this;
    }

    /// <summary>参考にした実物。</summary>
    public StepBuilder Ref(string text)
    {
        _refs.Add(text);
        return this;
    }

    internal Step Build(int number, string title, string aim) => new()
    {
        Number = number,
        Chapter = null!,
        Title = title,
        Aim = aim,
        Beats = _beats.ToList(),
        Elements = _elements.ToList(),
        Checks = _checks.ToList(),
        Pitfalls = _pitfalls.ToList(),
        References = _refs.ToList(),
    };
}
