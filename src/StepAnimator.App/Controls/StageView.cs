using StepAnimator.App.Rendering;
using StepAnimator.Core.Model;

namespace StepAnimator.App.Controls;

/// <summary>場面 (アニメーション) を描く部品。描くのは <see cref="StageRenderer"/> に任せる。</summary>
public sealed class StageView : Control
{
    private readonly StageRenderer _renderer = new();

    public StageView()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        BackColor = Palette.Backdrop;
    }

    public Step? Step { get; set; }
    public double Time { get; set; }

    /// <summary>場面の下に重ねる字幕 (「場面を大きく」のとき)。null なら出さない。</summary>
    public string? Caption { get; set; }

    private readonly Font _captionFont = new(StageRenderer.UiFamily, 12f, FontStyle.Bold);

    public bool Light
    {
        get => _renderer.Light;
        set
        {
            _renderer.Light = value;
            Invalidate();
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        if (Step is null)
        {
            e.Graphics.Clear(BackColor);
            return;
        }
        if (Caption is null)
        {
            _renderer.DrawCached(e.Graphics, ClientRectangle, Step, Time);
            return;
        }
        // 字幕の帯の分だけ場面を上に詰める
        const int band = 52;
        var area = new Rectangle(0, 0, Width, Math.Max(10, Height - band));
        _renderer.DrawCached(e.Graphics, area, Step, Time);
        var r = new Rectangle(0, area.Bottom, Width, band);
        using (var b = new SolidBrush(Color.FromArgb(24, 28, 36))) e.Graphics.FillRectangle(b, r);
        TextRenderer.DrawText(e.Graphics, Caption, _captionFont, Rectangle.Inflate(r, -16, -4), Color.White,
            TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _renderer.Dispose();
            _captionFont.Dispose();
        }
        base.Dispose(disposing);
    }
}
