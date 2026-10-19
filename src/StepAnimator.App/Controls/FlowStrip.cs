using StepAnimator.App.Rendering;
using StepAnimator.Core.Model;

namespace StepAnimator.App.Controls;

/// <summary>
/// 章の並び (全体の流れ) を左から右へ描く帯。いまの章は青、見終えた章は緑。
/// 押すとその章の最初の手順へ移る。
/// </summary>
public sealed class FlowStrip : Control
{
    private readonly ToolTip _tip = new();
    private int _hover = -1;

    public FlowStrip()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Height = 58;
        BackColor = Color.White;
        Font = new Font(StageRenderer.UiFamily, 9f);
        Cursor = Cursors.Hand;
    }

    public Track? Track { get; set; }
    public int CurrentChapter { get; set; }

    /// <summary>章ごとに、見終えた手順の数。</summary>
    public Func<Chapter, int>? ViewedCount { get; set; }

    public event Action<Chapter>? ChapterClicked;

    private RectangleF[] Cells()
    {
        if (Track is null) return [];
        var n = Track.Chapters.Count;
        var w = (Width - 16f) / n;
        return Enumerable.Range(0, n).Select(i => new RectangleF(8 + i * w, 6, w - 4, 26)).ToArray();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(BackColor);
        if (Track is null) return;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        var cells = Cells();
        using var center = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        using var bold = new Font(Font, FontStyle.Bold);
        for (var i = 0; i < cells.Length; i++)
        {
            var ch = Track.Chapters[i];
            var r = cells[i];
            var viewed = ViewedCount?.Invoke(ch) ?? 0;
            var done = viewed >= ch.Steps.Count;
            var current = i == CurrentChapter;
            var fill = current ? Palette.Accent : done ? Color.FromArgb(214, 238, 220) : Color.FromArgb(234, 237, 242);
            if (i == _hover && !current) fill = Color.FromArgb(204, 228, 247);
            // 矢羽根の形で「順に進む」ことを見せる
            PointF[] shape =
            [
                new(r.X, r.Y), new(r.Right - 6, r.Y), new(r.Right + 2, r.Y + r.Height / 2), new(r.Right - 6, r.Bottom),
                new(r.X, r.Bottom), new(r.X + (i == 0 ? 0 : 8), r.Y + r.Height / 2),
            ];
            using (var b = new SolidBrush(fill)) g.FillPolygon(b, shape);
            var textColor = current ? Color.White : done ? Palette.Done : Palette.Ink;
            using (var tb = new SolidBrush(textColor))
            {
                var label = done && !current ? $"✓{ch.Number}" : ch.Number.ToString();
                g.DrawString(label, current ? bold : Font, tb, r, center);
            }
            // 章の中の進み具合 (細い棒)
            if (viewed > 0 && !done)
            {
                using var pb = new SolidBrush(Palette.Done);
                g.FillRectangle(pb, r.X + 6, r.Bottom - 3, (r.Width - 12) * viewed / ch.Steps.Count, 3);
            }
        }
        var chapter = Track.Chapters[Math.Clamp(CurrentChapter, 0, Track.Chapters.Count - 1)];
        using var info = new SolidBrush(Palette.Ink);
        var text = $"{Track.Title}　全 {Track.Chapters.Count} 章 / {Track.Steps.Count} 手順　　▶ 第 {chapter.Number} 章　{chapter.Title}（手順 {chapter.FirstStep}〜{chapter.LastStep}）";
        g.DrawString(text, bold, info, 10, 35);
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        var cells = Cells();
        var i = Array.FindIndex(cells, r => r.Contains(e.Location));
        if (i == _hover) return;
        _hover = i;
        Invalidate();
        if (i >= 0 && Track is not null)
        {
            var ch = Track.Chapters[i];
            _tip.SetToolTip(this, $"第 {ch.Number} 章　{ch.Title}（手順 {ch.FirstStep}〜{ch.LastStep}）");
        }
        else _tip.SetToolTip(this, null);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        _hover = -1;
        Invalidate();
    }

    protected override void OnMouseClick(MouseEventArgs e)
    {
        base.OnMouseClick(e);
        var i = Array.FindIndex(Cells(), r => r.Contains(e.Location));
        if (i >= 0 && Track is not null) ChapterClicked?.Invoke(Track.Chapters[i]);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _tip.Dispose();
        base.Dispose(disposing);
    }
}
