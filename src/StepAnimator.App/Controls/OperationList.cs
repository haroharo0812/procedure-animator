using StepAnimator.App.Rendering;
using StepAnimator.Core.Model;

namespace StepAnimator.App.Controls;

/// <summary>
/// 手順の中の操作の一覧。いま行っている操作を青で、済んだ操作を ✓ で示す。
/// 行を押すと、その操作から再生する。
/// </summary>
public sealed class OperationList : ListBox
{
    private int _current = -1;
    private readonly Font _bold;

    public OperationList()
    {
        DrawMode = DrawMode.OwnerDrawVariable;
        BorderStyle = BorderStyle.None;
        IntegralHeight = false;
        Font = new Font(StageRenderer.UiFamily, 10.5f);
        _bold = new Font(Font, FontStyle.Bold);
        BackColor = Color.White;
    }

    public event Action<int>? BeatClicked;

    public void SetStep(Step step)
    {
        BeginUpdate();
        Items.Clear();
        foreach (var b in step.Beats) Items.Add(b.Text);
        _current = -1;
        EndUpdate();
    }

    public int Current
    {
        get => _current;
        set
        {
            if (_current == value) return;
            _current = value;
            if (value >= 0 && value < Items.Count) TopIndex = Math.Max(0, Math.Min(TopIndex, value));
            EnsureVisible(value);
            Invalidate();
        }
    }

    private void EnsureVisible(int index)
    {
        if (index < 0 || index >= Items.Count) return;
        var r = GetItemRectangle(index);
        if (r.Bottom > ClientSize.Height || r.Top < 0) TopIndex = index;
    }

    private const int NumberWidth = 44;

    protected override void OnMeasureItem(MeasureItemEventArgs e)
    {
        base.OnMeasureItem(e);
        if (e.Index < 0 || e.Index >= Items.Count) return;
        var w = Math.Max(80, ClientSize.Width - NumberWidth - 10);
        var size = TextRenderer.MeasureText(e.Graphics, (string)Items[e.Index], _bold, new Size(w, 0), TextFormatFlags.WordBreak);
        e.ItemHeight = Math.Min(255, size.Height + 12);
    }

    protected override void OnDrawItem(DrawItemEventArgs e)
    {
        if (e.Index < 0 || e.Index >= Items.Count) return;
        var g = e.Graphics;
        var r = e.Bounds;
        var current = e.Index == _current;
        var done = e.Index < _current;
        var bg = current ? Color.FromArgb(224, 238, 251) : Color.White;
        using (var b = new SolidBrush(bg)) g.FillRectangle(b, r);
        if (current)
        {
            using var bar = new SolidBrush(Palette.Accent);
            g.FillRectangle(bar, r.X, r.Y, 4, r.Height);
        }

        var badge = new Rectangle(r.X + 10, r.Y + 6, 26, 22);
        var badgeColor = current ? Palette.Accent : done ? Palette.Done : Color.FromArgb(200, 205, 214);
        using (var bb = new SolidBrush(badgeColor)) g.FillRectangle(bb, badge);
        TextRenderer.DrawText(g, done ? "✓" : (e.Index + 1).ToString(), _bold, badge, Color.White,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

        var textRect = new Rectangle(r.X + NumberWidth, r.Y + 6, r.Width - NumberWidth - 8, r.Height - 8);
        var color = current ? Palette.Ink : done ? Color.FromArgb(110, 116, 128) : Palette.Ink;
        TextRenderer.DrawText(g, (string)Items[e.Index], current ? _bold : Font, textRect, color, TextFormatFlags.WordBreak);
        using var line = new Pen(Color.FromArgb(236, 238, 242));
        g.DrawLine(line, r.X, r.Bottom - 1, r.Right, r.Bottom - 1);
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        // 幅が変わると折り返しが変わるので、高さを測り直す
        if (Items.Count == 0) return;
        var items = Items.Cast<object>().ToArray();
        BeginUpdate();
        Items.Clear();
        Items.AddRange(items);
        EndUpdate();
    }

    protected override void OnMouseClick(MouseEventArgs e)
    {
        base.OnMouseClick(e);
        var i = IndexFromPoint(e.Location);
        if (i >= 0) BeatClicked?.Invoke(i);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _bold.Dispose();
        base.Dispose(disposing);
    }
}
