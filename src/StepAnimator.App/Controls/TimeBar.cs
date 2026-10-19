using StepAnimator.App.Rendering;
using StepAnimator.Core.Model;

namespace StepAnimator.App.Controls;

/// <summary>
/// 手順の中の時間の帯。操作ごとに区切りを入れ、いまの位置を示す。
/// 押した場所の操作から再生する。
/// </summary>
public sealed class TimeBar : Control
{
    public TimeBar()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Height = 22;
        Cursor = Cursors.Hand;
        Font = new Font(StageRenderer.UiFamily, 8.5f);
    }

    public Step? Step { get; set; }
    public double Time { get; set; }

    public event Action<int>? BeatClicked;

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Parent?.BackColor ?? SystemColors.Control);
        if (Step is null) return;
        var tl = Step.Timeline;
        var r = new RectangleF(1, 3, Width - 3, Height - 7);
        using var bg = new SolidBrush(Color.FromArgb(226, 230, 236));
        using var done = new SolidBrush(Palette.Accent);
        g.FillRectangle(bg, r);
        var x = r.X + r.Width * (float)(Time / tl.Total);
        g.FillRectangle(done, r.X, r.Y, x - r.X, r.Height);
        using var sep = new Pen(Color.White, 2);
        using var center = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        for (var b = 0; b < tl.Count; b++)
        {
            var x0 = r.X + r.Width * (float)(tl.BeatStart(b) / tl.Total);
            var x1 = r.X + r.Width * (float)(tl.BeatEnd(b) / tl.Total);
            if (b > 0) g.DrawLine(sep, x0, r.Y, x0, r.Bottom);
            var passed = Time >= tl.BeatStart(b);
            g.DrawString((b + 1).ToString(), Font, passed ? Brushes.White : Brushes.DimGray, new RectangleF(x0, r.Y, x1 - x0, r.Height), center);
        }
    }

    protected override void OnMouseClick(MouseEventArgs e)
    {
        base.OnMouseClick(e);
        if (Step is null) return;
        var tl = Step.Timeline;
        var t = (e.X - 1.0) / Math.Max(1, Width - 3) * tl.Total;
        BeatClicked?.Invoke(tl.BeatAt(t));
    }
}
