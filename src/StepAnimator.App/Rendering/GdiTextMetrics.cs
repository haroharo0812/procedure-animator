using StepAnimator.Core.Model;

namespace StepAnimator.App.Rendering;

/// <summary>
/// 台本から場面を組み立てるときに、実際に描くフォントで文字を測る。
/// はみ出し検査 (<see cref="StageRenderer.Overflows"/>) と同じ測り方にそろえる。
/// </summary>
public static class GdiTextMetrics
{
    private static readonly object Gate = new();
    private static Bitmap? _bmp;
    private static Graphics? _g;
    private static readonly Dictionary<(float, bool, bool), Font> Fonts = [];

    /// <summary><see cref="TextMetrics.Measure"/> をこの測り方に切り替える。手順を組み立てる前に呼ぶ。</summary>
    public static void Install() => TextMetrics.Measure = Measure;

    private static SizeF Measure(string text, float size, bool bold, bool mono, float wrap)
    {
        lock (Gate)
        {
            _bmp ??= new Bitmap(1, 1);
            _g ??= Graphics.FromImage(_bmp);
            if (!Fonts.TryGetValue((size, bold, mono), out var font))
            {
                font = new Font(mono ? StageRenderer.MonoFamily : StageRenderer.UiFamily, size, bold ? FontStyle.Bold : FontStyle.Regular, GraphicsUnit.Pixel);
                Fonts[(size, bold, mono)] = font;
            }
            return wrap > 0 ? _g.MeasureString(text, font, (int)wrap) : _g.MeasureString(text, font);
        }
    }
}
