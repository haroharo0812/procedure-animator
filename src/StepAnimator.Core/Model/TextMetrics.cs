using System.Drawing;

namespace StepAnimator.Core.Model;

/// <summary>
/// 文字の大きさを測る道具。台本 (JSON) から場面を自動で組み立てるときに、
/// 文字が枠に収まるかを確かめるために使う。
/// 画面側 (App) が実際のフォントで測る関数を <see cref="Measure"/> に入れる。
/// 入れていないときは、全角 1 文字 = 1em、半角 1 文字 = 0.62em の見積もりで測る (実物より少し大きめ)。
/// </summary>
public static class TextMetrics
{
    /// <summary>
    /// (文字, 大きさ px, 太字, 等幅, 折り返し幅 (0 なら折り返さない)) → 大きさ。
    /// </summary>
    public static Func<string, float, bool, bool, float, SizeF> Measure { get; set; } = Estimate;

    public static float Width(string text, float size, bool bold = false, bool mono = false) =>
        Measure(text, size, bold, mono, 0).Width;

    public static float Height(string text, float size, float wrapWidth, bool bold = false) =>
        Measure(text, size, bold, false, wrapWidth).Height;

    /// <summary>見積もり (フォントが無いところで使う)。</summary>
    public static SizeF Estimate(string text, float size, bool bold, bool mono, float wrap)
    {
        float Unit(char ch) => ch < 0x80 ? (mono ? 0.5f : 0.62f) : ch is >= '｡' and <= 'ﾟ' ? 0.5f : 1.0f;
        var lines = text.Split('\n');
        float maxW = 0;
        var count = 0;
        foreach (var line in lines)
        {
            var w = line.Sum(Unit) * size * (bold ? 1.06f : 1f) + size * 0.4f;
            if (wrap > 0 && w > wrap)
            {
                count += (int)Math.Ceiling(w / wrap);
                maxW = wrap;
            }
            else
            {
                count++;
                maxW = Math.Max(maxW, w);
            }
        }
        return new SizeF(maxW, count * size * 1.5f);
    }

    /// <summary>幅に収まるよう末尾を「…」にして切り詰める。切り詰めたら true。</summary>
    public static bool Fit(ref string text, float maxWidth, float size, bool bold = false, bool mono = false)
    {
        if (Width(text, size, bold, mono) <= maxWidth) return false;
        var lo = 0;
        var hi = text.Length;
        while (lo < hi)
        {
            var mid = (lo + hi + 1) / 2;
            if (Width(text[..mid] + "…", size, bold, mono) <= maxWidth) lo = mid;
            else hi = mid - 1;
        }
        text = text[..lo].TrimEnd() + "…";
        return true;
    }

    /// <summary>幅に収まるよう、1 行を複数行に折り返す (語の切れ目は気にせず、文字単位で切る)。</summary>
    public static List<string> Wrap(string text, float maxWidth, float size, bool bold = false, bool mono = false)
    {
        var result = new List<string>();
        var rest = text;
        while (rest.Length > 0)
        {
            if (Width(rest, size, bold, mono) <= maxWidth)
            {
                result.Add(rest);
                break;
            }
            var lo = 1;
            var hi = rest.Length;
            while (lo < hi)
            {
                var mid = (lo + hi + 1) / 2;
                if (Width(rest[..mid], size, bold, mono) <= maxWidth) lo = mid;
                else hi = mid - 1;
            }
            // 英単語の途中で切らないよう、近くの空白で切る
            var cut = lo;
            var space = rest.LastIndexOf(' ', Math.Max(0, lo - 1));
            if (space > lo * 0.6) cut = space + 1;
            result.Add(rest[..cut].TrimEnd());
            rest = rest[cut..].TrimStart();
        }
        return result;
    }
}
