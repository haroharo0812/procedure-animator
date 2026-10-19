using System.Drawing.Drawing2D;
using System.Drawing.Text;
using StepAnimator.Core.Model;

namespace StepAnimator.App.Rendering;

/// <summary>
/// 手順の場面を、時刻 t の状態で描く。場面は 960×540 の座標で組み立ててあり、
/// 描く先の大きさに合わせて拡大・縮小する。
/// 低スペックの PC でも動くよう、使うのは四角・線・文字・簡単な多角形だけ。
/// 画像も半透明のぼかしも使わない。
/// </summary>
public sealed class StageRenderer : IDisposable
{
    public const float W = StepBuilder.W;
    public const float H = StepBuilder.H;

    public const string UiFamily = "Meiryo UI";
    public const string MonoFamily = "MS Gothic";

    private readonly Dictionary<(string, float, FontStyle), Font> _fonts = [];
    private readonly StringFormat _center = new() { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter };
    private readonly StringFormat _centerTop = new() { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Near, Trimming = StringTrimming.EllipsisCharacter };
    private readonly StringFormat _left = new() { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap };
    private readonly StringFormat _plain = new(StringFormat.GenericTypographic) { FormatFlags = StringFormatFlags.NoWrap | StringFormatFlags.MeasureTrailingSpaces };

    /// <summary>軽量描画 (アンチエイリアスなし)。</summary>
    public bool Light { get; set; }

    public Font Font(float size, FontStyle style = FontStyle.Regular, bool mono = false)
    {
        var key = (mono ? MonoFamily : UiFamily, size, style);
        if (!_fonts.TryGetValue(key, out var f))
        {
            f = new Font(key.Item1, size, style, GraphicsUnit.Pixel);
            _fonts[key] = f;
        }
        return f;
    }

    /// <summary>描く先の中での場面の位置と倍率。</summary>
    public static (float Scale, float Ox, float Oy) Fit(Rectangle bounds)
    {
        var scale = Math.Min(bounds.Width / W, bounds.Height / H);
        return (scale, bounds.X + (bounds.Width - W * scale) / 2, bounds.Y + (bounds.Height - H * scale) / 2);
    }

    /// <summary>場面の全部を、その時刻の状態で描く (画像の書き出し・テスト用)。</summary>
    public void Draw(Graphics g, Rectangle bounds, Step step, double t) =>
        DrawLayer(g, bounds, step, t, background: true, Layer.All);

    /// <summary>時刻 t に動いている部品 (現れている途中・ポインターが動いている) があるか。</summary>
    public static bool IsMoving(Step step, double t)
    {
        var tl = step.Timeline;
        foreach (var e in step.Elements)
        {
            var p = tl.Progress(e, t);
            if (p >= 0 && p < 1) return true;
        }
        return false;
    }

    private enum Layer
    {
        All,
        Finished,
        Moving,
    }

    private Bitmap? _cache;
    private (Step? Step, int Finished, int Beat, Size Size, bool Light) _cacheKey;

    /// <summary>
    /// 画面用の描き方。現れ終わった部品は画像にしておき (部品が 1 つ現れ終わるたびに作り直す)、
    /// 毎コマ描くのは「いま動いている部品」とポインターだけにする。低スペックの PC 向けの工夫。
    /// 部品は時刻の順に並んでいるので、動いている部品は必ず、現れ終わった部品より手前にある。
    /// </summary>
    public void DrawCached(Graphics g, Rectangle bounds, Step step, double t)
    {
        if (bounds.Width <= 0 || bounds.Height <= 0) return;
        var tl = step.Timeline;
        var finished = 0;
        foreach (var e in step.Elements)
        {
            if (e is not ClickEl && tl.Progress(e, t) >= 1) finished++;
        }
        var key = (step, finished, tl.BeatAt(t), bounds.Size, Light);
        if (_cache is null || key != _cacheKey)
        {
            if (_cache is null || _cache.Size != bounds.Size)
            {
                _cache?.Dispose();
                _cache = new Bitmap(bounds.Width, bounds.Height, System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
            }
            using var cg = Graphics.FromImage(_cache);
            DrawLayer(cg, new Rectangle(Point.Empty, bounds.Size), step, t, background: true, Layer.Finished);
            _cacheKey = key;
        }
        g.CompositingMode = CompositingMode.SourceCopy;
        g.DrawImageUnscaled(_cache, bounds.Location);
        g.CompositingMode = CompositingMode.SourceOver;
        DrawLayer(g, bounds, step, t, background: false, Layer.Moving);
    }

    private void DrawLayer(Graphics g, Rectangle bounds, Step step, double t, bool background, Layer layer)
    {
        g.SmoothingMode = Light ? SmoothingMode.None : SmoothingMode.AntiAlias;
        g.TextRenderingHint = Light ? TextRenderingHint.SingleBitPerPixelGridFit : TextRenderingHint.AntiAliasGridFit;
        g.PixelOffsetMode = PixelOffsetMode.HighSpeed;
        g.CompositingQuality = CompositingQuality.HighSpeed;
        g.InterpolationMode = InterpolationMode.Low;

        if (background)
        {
            using var bg = new SolidBrush(Palette.Backdrop);
            g.FillRectangle(bg, bounds);
        }
        var (scale, ox, oy) = Fit(bounds);
        var state = g.Save();
        g.TranslateTransform(ox, oy);
        g.ScaleTransform(scale, scale);
        g.SetClip(new RectangleF(0, 0, W, H));

        if (background)
        {
            using (var stage = new SolidBrush(Palette.Stage)) g.FillRectangle(stage, 0, 0, W, H);
            DrawGrid(g);
        }

        var tl = step.Timeline;
        var beat = tl.BeatAt(t);
        ClickEl? active = null;
        foreach (var e in step.Elements)
        {
            var p = tl.Progress(e, t);
            if (p < 0) continue;
            if (e is ClickEl c)
            {
                if (c.Beat == beat) active = c;
                continue;
            }
            var done = p >= 1;
            if (layer == Layer.Finished && !done) continue;
            if (layer == Layer.Moving && done) continue;
            DrawElement(g, e, (float)p, t);
        }
        if (active is not null && layer != Layer.Finished) DrawClick(g, active, (float)Math.Max(0, tl.Progress(active, t)));

        g.Restore(state);
    }

    private static void DrawGrid(Graphics g)
    {
        using var pen = new Pen(Palette.Grid);
        for (var x = 40; x < W; x += 40) g.DrawLine(pen, x, 0, x, H);
        for (var y = 40; y < H; y += 40) g.DrawLine(pen, 0, y, W, y);
    }

    private void DrawElement(Graphics g, Element e, float p, double t)
    {
        switch (e)
        {
            case WindowEl w: DrawWindow(g, w, p); break;
            case BoxEl b: DrawBox(g, b, p); break;
            case ArrowEl a: DrawArrow(g, a, p); break;
            case TextEl x: DrawText(g, x, p); break;
            case LinesEl l: DrawLines(g, l, p); break;
            case TableEl tb: DrawTable(g, tb, p); break;
            case FieldEl f: DrawField(g, f, p); break;
            case ButtonEl bt: DrawButton(g, bt, p); break;
            case StampEl s: DrawStamp(g, s, p); break;
            case FileEl fi: DrawFile(g, fi, p); break;
            case MarkEl m: DrawMark(g, m, p, t); break;
            case BarEl br: DrawBar(g, br, p); break;
            case CheckEl ck: DrawCheck(g, ck, p); break;
            case MenuEl mn: DrawMenu(g, mn, p); break;
        }
    }

    // ---- 動きの曲線 ----------------------------------------------------------

    private static float EaseOut(float p) => 1 - (1 - p) * (1 - p) * (1 - p);

    private static Color A(Color c, float alpha) => Color.FromArgb(Math.Clamp((int)(c.A * alpha), 0, 255), c);

    // ---- 窓 -------------------------------------------------------------------

    private void DrawWindow(Graphics g, WindowEl w, float p)
    {
        var q = EaseOut(p);
        var r = w.R;
        if (q < 1)
        {
            var dx = r.Width * 0.04f * (1 - q);
            var dy = r.Height * 0.04f * (1 - q);
            r = RectangleF.Inflate(r, -dx, -dy);
        }
        var a = Math.Min(1f, p * 1.6f);
        var (bar, barText, body) = Palette.Window(w.Kind);
        using var shadow = new SolidBrush(A(Palette.Shadow, a));
        using var bodyBrush = new SolidBrush(A(body, a));
        using var barBrush = new SolidBrush(A(bar, a));
        using var border = new Pen(A(Palette.WindowBorder, a));
        using var textBrush = new SolidBrush(A(barText, a));

        var top = Chrome.ContentTop(w.Kind);
        var titleH = w.Kind == WinKind.Pane ? 22f : Chrome.TitleHeight;
        if (w.Kind != WinKind.Pane) g.FillRectangle(shadow, r.X + 4, r.Y + 5, r.Width, r.Height);
        g.FillRectangle(bodyBrush, r);
        g.FillRectangle(barBrush, r.X, r.Y, r.Width, titleH);
        g.DrawRectangle(border, r.X, r.Y, r.Width, r.Height);

        if (w.Kind == WinKind.Browser)
        {
            g.DrawString("←  →  ↻", Font(12), textBrush, new RectangleF(r.X + 6, r.Y, 56, titleH), _left);
        }
        else
        {
            var titleFont = Font(w.Kind == WinKind.Pane ? 12 : 13, w.Kind == WinKind.Pane ? FontStyle.Bold : FontStyle.Regular);
            g.DrawString(w.Title, titleFont, textBrush, new RectangleF(r.X + 10, r.Y, r.Width - 100, titleH), _left);
        }
        if (w.Kind != WinKind.Pane && q > 0.9f)
        {
            g.DrawString("—   □   ✕", Font(12), textBrush, new RectangleF(r.Right - 92, r.Y, 86, titleH), _left);
        }

        // メニューバー・アドレスバー
        if (q >= 1)
        {
            var menus = Chrome.MenusOf(w.Kind);
            if (menus is not null)
            {
                using var mb = new SolidBrush(Palette.MenuBar);
                g.FillRectangle(mb, r.X + 1, r.Y + titleH, r.Width - 2, Chrome.BarHeight);
                var x = r.X;
                foreach (var m in menus)
                {
                    var mx = x + Chrome.MenuItemX(menus, m);
                    g.DrawString(m, Font(12), Brushes.Black, new RectangleF(mx, r.Y + titleH, Chrome.MenuItemWidth(m), Chrome.BarHeight), _center);
                }
            }
            else if (w.Kind == WinKind.Browser)
            {
                // Edge のようにタイトルバーの中にアドレス欄を置く (中身の場所を広く取る)
                var addr = new RectangleF(r.X + 62, r.Y + 4, r.Width - 170, titleH - 8);
                g.FillRectangle(Brushes.White, addr);
                using var ap = new Pen(Palette.WindowBorder);
                g.DrawRectangle(ap, addr.X, addr.Y, addr.Width, addr.Height);
                g.DrawString(w.Title, Font(12), Brushes.Black, RectangleF.Inflate(addr, -6, 0), _left);
            }
        }
        _ = top;
    }

    // ---- 箱・文字・矢印 --------------------------------------------------------

    private void DrawBox(Graphics g, BoxEl b, float p)
    {
        var q = EaseOut(p);
        var r = b.R;
        var h = Math.Max(2, r.Height * q);
        var rr = new RectangleF(r.X, r.Y + (r.Height - h) / 2, r.Width, h);
        var (fill, line, text) = Palette.Tone(b.Tone);
        using var fb = new SolidBrush(fill);
        using var pen = new Pen(line, 2);
        g.FillRectangle(fb, rr);
        g.DrawRectangle(pen, rr.X, rr.Y, rr.Width, rr.Height);
        if (p < 0.6f) return;
        var a = Math.Min(1, (p - 0.6f) / 0.4f);
        using var tb = new SolidBrush(A(text, a));
        if (b.Sub is null)
        {
            g.DrawString(b.Text, Font(15, FontStyle.Bold), tb, RectangleF.Inflate(r, -6, -2), _center);
        }
        else
        {
            // 見出しと補足をひとかたまりにして、箱の上下中央に置く
            var headFont = Font(15, FontStyle.Bold);
            var subFont = Font(12);
            var headH = g.MeasureString(b.Text, headFont, (int)(r.Width - 12)).Height;
            var subH = g.MeasureString(b.Sub, subFont, (int)(r.Width - 12)).Height;
            var y = r.Y + Math.Max(1, (r.Height - headH - subH - 2) / 2);
            g.DrawString(b.Text, headFont, tb, new RectangleF(r.X + 6, y, r.Width - 12, headH), _center);
            using var sb = new SolidBrush(A(Palette.SubText, a));
            g.DrawString(b.Sub, subFont, sb, new RectangleF(r.X + 6, y + headH + 2, r.Width - 12, Math.Max(subH, r.Bottom - y - headH - 3)), _centerTop);
        }
    }

    private void DrawText(Graphics g, TextEl x, float p)
    {
        var (_, line, text) = Palette.Tone(x.Tone);
        var c = x.Tone == Tone.Neutral ? Palette.Ink : x.Tone == Tone.Gray ? Palette.SubText : line;
        _ = text;
        using var b = new SolidBrush(A(c, p));
        g.DrawString(x.Text, Font(x.Size, x.Bold ? FontStyle.Bold : FontStyle.Regular), b, x.X, x.Y + (1 - EaseOut(p)) * 6);
    }

    private void DrawArrow(Graphics g, ArrowEl a, float p)
    {
        var q = EaseOut(p);
        var end = new PointF(a.A.X + (a.B.X - a.A.X) * q, a.A.Y + (a.B.Y - a.A.Y) * q);
        var (_, line, _) = Palette.Tone(a.Tone);
        using var pen = new Pen(line, 2.5f);
        g.DrawLine(pen, a.A, end);
        if (p > 0.85f)
        {
            var dx = a.B.X - a.A.X;
            var dy = a.B.Y - a.A.Y;
            var len = MathF.Sqrt(dx * dx + dy * dy);
            if (len > 0.1f)
            {
                var ux = dx / len;
                var uy = dy / len;
                PointF[] head =
                [
                    end,
                    new(end.X - ux * 11 - uy * 6, end.Y - uy * 11 + ux * 6),
                    new(end.X - ux * 11 + uy * 6, end.Y - uy * 11 - ux * 6),
                ];
                using var hb = new SolidBrush(line);
                g.FillPolygon(hb, head);
            }
        }
        if (a.Label is not null && p >= 1)
        {
            var mid = new PointF((a.A.X + a.B.X) / 2, (a.A.Y + a.B.Y) / 2);
            var f = Font(12);
            var size = g.MeasureString(a.Label, f);
            var rect = new RectangleF(mid.X - size.Width / 2 - 2, mid.Y - size.Height / 2, size.Width + 4, size.Height);
            using var lb = new SolidBrush(Palette.Stage);
            g.FillRectangle(lb, rect);
            using var tb = new SolidBrush(line);
            g.DrawString(a.Label, f, tb, rect, _center);
        }
    }

    // ---- 行 ---------------------------------------------------------------------

    private static double LineWeight(LinesEl l, string line) =>
        l.Style == LinesStyle.Terminal
            ? line.StartsWith("> ", StringComparison.Ordinal) ? 0.25 + 0.035 * line.Length : 0.12
            : 1.0;

    private void DrawLines(Graphics g, LinesEl l, float p)
    {
        var r = l.R;
        var mono = l.Style is LinesStyle.Code or LinesStyle.Terminal;
        var font = Font(l.Size, FontStyle.Regular, mono);
        var lh = l.LineHeight;
        if (l.Style == LinesStyle.Code)
        {
            using var bb = new SolidBrush(Color.White);
            g.FillRectangle(bb, r);
            using var gb = new SolidBrush(Palette.Gutter);
            g.FillRectangle(gb, r.X, r.Y, 30, r.Height);
        }
        else if (l.Style == LinesStyle.Terminal)
        {
            using var bb = new SolidBrush(Palette.TerminalBody);
            g.FillRectangle(bb, r);
        }

        var total = l.Lines.Sum(x => LineWeight(l, x));
        var target = p * total;
        var clip = g.Clip;
        g.SetClip(r, CombineMode.Intersect);
        double acc = 0;
        for (var i = 0; i < l.Lines.Length; i++)
        {
            var raw = l.Lines[i];
            var w = LineWeight(l, raw);
            if (target <= acc) break;
            var frac = (float)Math.Clamp((target - acc) / w, 0, 1);
            acc += w;
            var y = r.Y + 4 + i * lh;
            if (y > r.Bottom) break;

            var (highlight, line) = Split(raw);
            if (highlight)
            {
                using var hb = new SolidBrush(l.Style == LinesStyle.Terminal ? Palette.TerminalHighlight : Palette.Highlight);
                g.FillRectangle(hb, r.X + (l.Style == LinesStyle.Code ? 30 : 0), y - 1, r.Width - (l.Style == LinesStyle.Code ? 30 : 0), lh);
            }
            switch (l.Style)
            {
                case LinesStyle.Code:
                {
                    g.DrawString((i + l.FirstNumber).ToString(), Font(l.Size - 2, FontStyle.Regular, true), Brushes.Gray, r.X + 2, y + 1);
                    var shown = line[..(int)Math.Round(line.Length * frac)];
                    using var cb = new SolidBrush(CodeColor(line));
                    g.DrawString(shown, font, cb, r.X + 36, y, _plain);
                    break;
                }
                case LinesStyle.Terminal:
                {
                    if (line.StartsWith("> ", StringComparison.Ordinal))
                    {
                        var cmd = line[2..];
                        var shown = cmd[..(int)Math.Round(cmd.Length * frac)];
                        using var pb = new SolidBrush(Palette.TerminalPrompt);
                        g.DrawString("PS>", font, pb, r.X + 2, y, _plain);
                        g.DrawString(shown + (frac < 1 ? "▌" : ""), font, Brushes.White, r.X + 36, y, _plain);
                    }
                    else
                    {
                        var c = line.StartsWith('!') ? Palette.TerminalError : line.StartsWith('+') ? Palette.TerminalOk : Palette.TerminalText;
                        var text = line.StartsWith('!') || line.StartsWith('+') ? line[1..] : line;
                        using var tb = new SolidBrush(A(c, frac));
                        g.DrawString(text, font, tb, r.X + 2, y, _plain);
                    }
                    break;
                }
                case LinesStyle.Tree:
                    DrawTreeLine(g, line, r.X, y, lh, font, frac);
                    break;
                case LinesStyle.Bullets:
                {
                    using var tb = new SolidBrush(A(Palette.Ink, frac));
                    var indent = line.Length - line.TrimStart().Length;
                    var text = line.Trim();
                    var bullet = text.Length == 0 || text[0] is '■' or '・' or '◆' or '※' || char.IsDigit(text[0]) ? "" : indent > 0 ? "－ " : "・";
                    g.DrawString(bullet + text, font, tb, r.X + indent * 8, y + (1 - frac) * 4, _plain);
                    break;
                }
                default:
                {
                    using var tb = new SolidBrush(A(Palette.Ink, frac));
                    g.DrawString(line, font, tb, r.X, y + (1 - frac) * 4, _plain);
                    break;
                }
            }
        }
        g.Clip = clip;
    }

    /// <summary>行頭の * は「色付きで目立たせる」印。\* と書くと * そのものを出す。</summary>
    public static (bool Highlight, string Line) Split(string raw) =>
        raw.StartsWith("\\*", StringComparison.Ordinal) ? (false, raw[1..])
        : raw.StartsWith('*') ? (true, raw[1..])
        : (false, raw);

    private static Color CodeColor(string line)
    {
        var t = line.TrimStart();
        if (t.StartsWith("//", StringComparison.Ordinal) || t.StartsWith("--", StringComparison.Ordinal) || t.StartsWith("rem ", StringComparison.Ordinal) || t.StartsWith('#')) return Palette.CodeComment;
        if (t.StartsWith('<')) return Palette.CodeTag;
        return Palette.Ink;
    }

    private void DrawTreeLine(Graphics g, string line, float x0, float y, float lh, Font font, float frac)
    {
        var indent = (line.Length - line.TrimStart().Length) / 2;
        var text = line.Trim();
        var folder = text.EndsWith('/');
        if (folder) text = text[..^1];
        var x = x0 + 4 + indent * 16;
        var a = frac;
        var iy = y + lh / 2 - 6;
        if (folder)
        {
            using var fb = new SolidBrush(A(Palette.Folder, a));
            g.FillRectangle(fb, x, iy + 2, 14, 10);
            g.FillRectangle(fb, x, iy, 6, 3);
        }
        else
        {
            var kind = KindOf(text);
            var c = kind is null ? Palette.SubText : Palette.FileColor(kind.Value);
            using var ib = new SolidBrush(A(c, a));
            if (kind is null) g.FillRectangle(ib, x + 3, iy + 3, 7, 7);
            else g.FillRectangle(ib, x + 1, iy, 11, 13);
        }
        using var tb = new SolidBrush(A(Palette.Ink, a));
        g.DrawString(text, font, tb, x + 18, y + (1 - frac) * 4, _plain);
    }

    /// <summary>ファイル名から種類を推し量る (ツリーのアイコン用)。</summary>
    public static FileKind? KindOf(string name)
    {
        var ext = Path.GetExtension(name.Split(' ', '　', '（', '(')[0]).ToLowerInvariant();
        return ext switch
        {
            ".cs" => FileKind.Cs,
            ".csproj" => FileKind.Proj,
            ".slnx" or ".sln" => FileKind.Sln,
            ".sql" => FileKind.Sql,
            ".json" => FileKind.Json,
            ".html" => FileKind.Html,
            ".css" => FileKind.Css,
            ".md" => FileKind.Md,
            ".ps1" => FileKind.Ps1,
            ".cmd" => FileKind.Cmd,
            ".dll" => FileKind.Dll,
            ".exe" => FileKind.Exe,
            ".csv" => FileKind.Csv,
            ".xlsx" => FileKind.Xlsx,
            ".docx" => FileKind.Docx,
            ".png" => FileKind.Png,
            ".ico" => FileKind.Ico,
            _ => null,
        };
    }

    // ---- 表 -----------------------------------------------------------------------

    private void DrawTable(Graphics g, TableEl t, float p)
    {
        var r = t.R;
        var rh = t.RowHeight;
        var total = t.Weights.Sum();
        var xs = new float[t.Weights.Length + 1];
        xs[0] = r.X;
        for (var i = 0; i < t.Weights.Length; i++) xs[i + 1] = xs[i] + r.Width * t.Weights[i] / total;

        var visible = (int)Math.Floor(p * (t.Rows.Length + 1) + 0.001);
        using var line = new Pen(Palette.TableLine);
        using var hb = new SolidBrush(Palette.TableHead);
        g.FillRectangle(hb, r.X, r.Y, r.Width, rh);
        for (var c = 0; c < t.Header.Length && c < t.Weights.Length; c++)
        {
            g.DrawString(t.Header[c], Font(t.Size, FontStyle.Bold), Brushes.Black, new RectangleF(xs[c] + 4, r.Y, xs[c + 1] - xs[c] - 8, rh), _left);
        }
        g.DrawRectangle(line, r.X, r.Y, r.Width, rh);
        for (var i = 0; i < visible && i < t.Rows.Length; i++)
        {
            var y = r.Y + rh * (i + 1);
            g.FillRectangle(i % 2 == 0 ? Brushes.White : Palette.StripeBrush, r.X, y, r.Width, rh);
            for (var c = 0; c < t.Rows[i].Length && c < t.Weights.Length; c++)
            {
                var cell = t.Rows[i][c];
                var color = Palette.Ink;
                if (cell.Length > 1 && cell[0] is '!' or '+' or '?')
                {
                    color = cell[0] switch { '!' => Palette.Red, '+' => Palette.Green, _ => Palette.Orange };
                    cell = cell[1..];
                }
                using var cb = new SolidBrush(color);
                g.DrawString(cell, Font(t.Size), cb, new RectangleF(xs[c] + 4, y, xs[c + 1] - xs[c] - 8, rh), _left);
            }
            g.DrawRectangle(line, r.X, y, r.Width, rh);
        }
        var bottom = r.Y + rh * (Math.Min(visible, t.Rows.Length) + 1);
        for (var c = 1; c < t.Weights.Length; c++) g.DrawLine(line, xs[c], r.Y, xs[c], bottom);
    }

    // ---- 入力欄・ボタン・判子・ファイル --------------------------------------------

    private void DrawField(Graphics g, FieldEl f, float p)
    {
        var r = f.R;
        var a = Math.Min(1, p * 4);
        using var lb = new SolidBrush(A(Palette.SubText, a));
        g.DrawString(f.Label, Font(12), lb, r.X, r.Y - 18);
        g.FillRectangle(Brushes.White, r);
        var typing = p < 1;
        using var pen = new Pen(A(typing ? Palette.Blue : Palette.WindowBorder, a), typing ? 2 : 1);
        g.DrawRectangle(pen, r.X, r.Y, r.Width, r.Height);
        var frac = Math.Clamp((p - 0.15f) / 0.85f, 0, 1);
        var shown = f.Value[..(int)Math.Round(f.Value.Length * frac)];
        g.DrawString(shown + (typing && p > 0.15f ? "|" : ""), Font(13), Brushes.Black, new RectangleF(r.X + 6, r.Y, r.Width - 12, r.Height), _left);
    }

    private void DrawButton(Graphics g, ButtonEl b, float p)
    {
        var r = b.R;
        var a = Math.Min(1, p * 2);
        using var fill = new SolidBrush(A(b.Primary ? Palette.Blue : Color.White, a));
        using var pen = new Pen(A(b.Primary ? Palette.Blue : Palette.WindowBorder, a));
        using var tb = new SolidBrush(A(b.Primary ? Color.White : Palette.Ink, a));
        g.FillRectangle(fill, r);
        g.DrawRectangle(pen, r.X, r.Y, r.Width, r.Height);
        g.DrawString(b.Text, Font(13), tb, r, _center);
    }

    private void DrawStamp(Graphics g, StampEl s, float p)
    {
        var q = EaseOut(p);
        var scale = 1.8f - 0.8f * q;
        var state = g.Save();
        g.TranslateTransform(s.X, s.Y);
        g.RotateTransform(-8);
        g.ScaleTransform(scale, scale);
        var f = Font(18, FontStyle.Bold);
        var size = g.MeasureString(s.Text, f);
        var r = new RectangleF(-size.Width / 2 - 10, -size.Height / 2 - 4, size.Width + 20, size.Height + 8);
        var (fill, line, _) = Palette.Tone(s.Tone);
        using var fb = new SolidBrush(A(fill, Math.Min(1, p * 2) * 0.92f));
        using var pen = new Pen(A(line, Math.Min(1, p * 2)), 3);
        using var tb = new SolidBrush(A(line, Math.Min(1, p * 2)));
        g.FillRectangle(fb, r);
        g.DrawRectangle(pen, r.X, r.Y, r.Width, r.Height);
        g.DrawString(s.Text, f, tb, r, _center);
        g.Restore(state);
    }

    private void DrawFile(Graphics g, FileEl f, float p)
    {
        var q = EaseOut(p);
        var x = f.X;
        var y = f.Y - 18 * (1 - q);
        var a = Math.Min(1, p * 2);
        if (f.Kind == FileKind.Folder)
        {
            using var fb = new SolidBrush(A(Palette.Folder, a));
            using var pen = new Pen(A(Palette.FolderLine, a));
            g.FillRectangle(fb, x + 2, y + 2, 16, 8);
            g.FillRectangle(fb, x + 2, y + 8, 36, 28);
            g.DrawRectangle(pen, x + 2, y + 8, 36, 28);
        }
        else
        {
            using var body = new SolidBrush(A(Color.White, a));
            using var pen = new Pen(A(Palette.WindowBorder, a));
            PointF[] page = [new(x + 4, y), new(x + 28, y), new(x + 36, y + 8), new(x + 36, y + 38), new(x + 4, y + 38)];
            g.FillPolygon(body, page);
            g.DrawPolygon(pen, page);
            using var band = new SolidBrush(A(Palette.FileColor(f.Kind), a));
            g.FillRectangle(band, x, y + 20, 32, 13);
            using var tb = new SolidBrush(A(Color.White, a));
            g.DrawString(Palette.FileLabel(f.Kind), Font(9, FontStyle.Bold), tb, new RectangleF(x, y + 20, 32, 13), _center);
        }
        using var nb = new SolidBrush(A(Palette.Ink, a));
        g.DrawString(f.Name, Font(11), nb, new RectangleF(x - 40, y + 40, 120, 30), _center);
    }

    private void DrawMark(Graphics g, MarkEl m, float p, double t)
    {
        var q = EaseOut(p);
        var r = RectangleF.Inflate(m.R, 10 * (1 - q), 10 * (1 - q));
        using var pen = new Pen(A(Palette.Orange, Math.Min(1, p * 2)), 2.5f) { DashStyle = DashStyle.Dash };
        g.DrawRectangle(pen, r.X, r.Y, r.Width, r.Height);
        _ = t;
        if (m.Note is not null && p > 0.5f)
        {
            var f = Font(12, FontStyle.Bold);
            var size = g.MeasureString(m.Note, f);
            // 注記は枠の右端に寄せる (コードや文章は左寄せなので、右側は空いていることが多い)
            var nr = new RectangleF(m.R.Right - size.Width - 8, m.R.Y - size.Height - 2, size.Width + 8, size.Height + 1);
            if (m.Below || nr.Y < 0) nr.Y = m.R.Bottom + 3;
            using var nb = new SolidBrush(Palette.Orange);
            g.FillRectangle(nb, nr);
            g.DrawString(m.Note, f, Brushes.White, nr, _center);
        }
    }

    private void DrawBar(Graphics g, BarEl b, float p)
    {
        var r = b.R;
        g.FillRectangle(Brushes.White, r);
        using var fb = new SolidBrush(Palette.Green);
        g.FillRectangle(fb, r.X, r.Y, r.Width * p, r.Height);
        using var pen = new Pen(Palette.WindowBorder);
        g.DrawRectangle(pen, r.X, r.Y, r.Width, r.Height);
        var label = p >= 1 ? $"{b.Label}　完了" : $"{b.Label}　{(int)(p * 100)}%";
        g.DrawString(label, Font(12, FontStyle.Bold), Brushes.Black, r, _center);
    }

    private void DrawCheck(Graphics g, CheckEl c, float p)
    {
        var a = Math.Min(1, p * 2.5f);
        using var pen = new Pen(A(Palette.Ink, a), 1.5f);
        using var box = new SolidBrush(A(c.Check && p > 0.5f ? Palette.Blue : Color.White, a));
        g.FillRectangle(box, c.X, c.Y, 16, 16);
        g.DrawRectangle(pen, c.X, c.Y, 16, 16);
        if (c.Check && p > 0.5f)
        {
            using var ck = new Pen(Color.White, 2.5f);
            g.DrawLines(ck, [new PointF(c.X + 3, c.Y + 8), new PointF(c.X + 7, c.Y + 12), new PointF(c.X + 13, c.Y + 4)]);
        }
        using var tb = new SolidBrush(A(Palette.Ink, a));
        g.DrawString(c.Text, Font(14), tb, c.X + 24, c.Y - 2);
    }

    private void DrawMenu(Graphics g, MenuEl m, float p)
    {
        var f = Font(13);
        var w = m.Items.Max(i => g.MeasureString(i, f).Width) + 40;
        var full = MenuEl.ItemHeight * m.Items.Length + 4;
        var h = full * Math.Min(1, p / 0.4f);
        var clip = g.Clip;
        g.SetClip(new RectangleF(m.X - 2, m.Y - 2, w + 10, h + 10), CombineMode.Intersect);
        using var shadow = new SolidBrush(Palette.Shadow);
        g.FillRectangle(shadow, m.X + 3, m.Y + 4, w, full);
        g.FillRectangle(Brushes.White, m.X, m.Y, w, full);
        using var pen = new Pen(Palette.WindowBorder);
        g.DrawRectangle(pen, m.X, m.Y, w, full);
        for (var i = 0; i < m.Items.Length; i++)
        {
            var y = m.Y + 2 + i * MenuEl.ItemHeight;
            if (m.Items[i] == "-")
            {
                g.DrawLine(pen, m.X + 8, y + MenuEl.ItemHeight / 2, m.X + w - 8, y + MenuEl.ItemHeight / 2);
                continue;
            }
            if (i == m.Selected && p > 0.6f)
            {
                using var sb = new SolidBrush(Palette.MenuSelect);
                g.FillRectangle(sb, m.X + 2, y, w - 4, MenuEl.ItemHeight);
            }
            g.DrawString(m.Items[i], f, Brushes.Black, new RectangleF(m.X + 24, y, w - 28, MenuEl.ItemHeight), _left);
        }
        g.Clip = clip;
    }

    // ---- ポインター --------------------------------------------------------------

    private void DrawClick(Graphics g, ClickEl c, float p)
    {
        var move = EaseOut(Math.Min(1, p / 0.6f));
        var x = c.From.X + (c.To.X - c.From.X) * move;
        var y = c.From.Y + (c.To.Y - c.From.Y) * move;
        if (p > 0.6f)
        {
            var q = (p - 0.6f) / 0.4f;
            var rad = 6 + 18 * q;
            using var rp = new Pen(A(Palette.Orange, 1 - q * 0.7f), 3);
            g.DrawEllipse(rp, c.To.X - rad, c.To.Y - rad, rad * 2, rad * 2);
        }
        PointF[] arrow =
        [
            new(x, y), new(x, y + 20), new(x + 5, y + 15), new(x + 9, y + 24), new(x + 12, y + 22), new(x + 8, y + 14), new(x + 14, y + 14),
        ];
        g.FillPolygon(Brushes.White, arrow);
        using var ap = new Pen(Color.Black, 1.4f);
        g.DrawPolygon(ap, arrow);
        if (p > 0.55f)
        {
            var f = Font(12, FontStyle.Bold);
            var size = g.MeasureString(c.Caption, f);
            var bx = Math.Min(W - size.Width - 12, x + 18);
            var by = Math.Min(H - size.Height - 6, y + 20);
            var r = new RectangleF(bx, by, size.Width + 8, size.Height + 2);
            using var bb = new SolidBrush(Palette.Caption);
            g.FillRectangle(bb, r);
            g.DrawString(c.Caption, f, Brushes.White, r, _center);
        }
    }

    // ---- はみ出し検査 (テストから使う) --------------------------------------------

    /// <summary>文字が枠からはみ出す部品を挙げる。</summary>
    public IEnumerable<string> Overflows(Graphics g, Step step)
    {
        foreach (var e in step.Elements)
        {
            var b = e.Bounds;
            if (b.X < 0 || b.Y < 0 || b.Right > W + 0.5f || b.Bottom > H + 0.5f)
                yield return $"{Describe(e)} が場面の外に出ている ({b})";
            switch (e)
            {
                case BoxEl box:
                {
                    var tw = g.MeasureString(box.Text, Font(15, FontStyle.Bold)).Width;
                    if (tw > box.R.Width - 8) yield return $"箱「{box.Text}」の文字が幅 {box.R.Width} を超える ({tw:0})";
                    var headH = g.MeasureString(box.Text, Font(15, FontStyle.Bold), (int)(box.R.Width - 12)).Height;
                    var subH = box.Sub is null ? 0 : g.MeasureString(box.Sub, Font(12), (int)(box.R.Width - 12)).Height + 2;
                    if (headH + subH > box.R.Height + 1) yield return $"箱「{box.Text}」の文字が高さ {box.R.Height} に収まらない ({headH + subH:0})";
                    break;
                }
                case ButtonEl bt:
                {
                    var tw = g.MeasureString(bt.Text, Font(13)).Width;
                    if (tw > bt.R.Width - 4) yield return $"ボタン「{bt.Text}」の文字が幅を超える";
                    break;
                }
                case FieldEl f:
                {
                    var tw = g.MeasureString(f.Value + "|", Font(13)).Width;
                    if (tw > f.R.Width - 10) yield return $"入力欄「{f.Label}」の値が幅を超える ({f.Value})";
                    break;
                }
                case LinesEl l:
                {
                    var mono = l.Style is LinesStyle.Code or LinesStyle.Terminal;
                    var font = Font(l.Size, FontStyle.Regular, mono);
                    var bottom = l.R.Y + 4 + l.Lines.Length * l.LineHeight;
                    if (bottom > l.R.Bottom + 2) yield return $"行の並び ({l.Lines.Length} 行, 先頭「{l.Lines[0]}」) が高さを超える";
                    foreach (var raw in l.Lines)
                    {
                        var line = Split(raw).Line;
                        float indent = l.Style switch
                        {
                            LinesStyle.Code => 36,
                            LinesStyle.Terminal => line.StartsWith("> ", StringComparison.Ordinal) ? 36 : 2,
                            LinesStyle.Tree => 22 + (line.Length - line.TrimStart().Length) / 2 * 16,
                            LinesStyle.Bullets => 16 + (line.Length - line.TrimStart().Length) * 8,
                            _ => 0,
                        };
                        var text = l.Style == LinesStyle.Terminal && line.StartsWith("> ", StringComparison.Ordinal) ? line[2..] + "▌" : line.Trim();
                        var tw = g.MeasureString(text, font, 10000, _plain).Width;
                        if (indent + tw > l.R.Width + 1) yield return $"行「{line.Trim()}」が幅 {l.R.Width} を超える ({indent + tw:0})";
                    }
                    break;
                }
                case TableEl t:
                {
                    var total = t.Weights.Sum();
                    if (t.Header.Length != t.Weights.Length) yield return $"表「{t.Header[0]}」の見出しと列幅の数が違う";
                    foreach (var row in t.Rows.Prepend(t.Header))
                    {
                        if (row.Length != t.Weights.Length) yield return $"表「{t.Header[0]}」の行「{row[0]}」の列数が違う";
                        for (var c = 0; c < row.Length && c < t.Weights.Length; c++)
                        {
                            var cell = row[c].Length > 1 && row[c][0] is '!' or '+' or '?' ? row[c][1..] : row[c];
                            var tw = g.MeasureString(cell, Font(t.Size, row == t.Header ? FontStyle.Bold : FontStyle.Regular), 10000, _plain).Width;
                            var cw = t.R.Width * t.Weights[c] / total - 8;
                            if (tw > cw + 1) yield return $"表のセル「{cell}」が列幅 {cw:0} を超える ({tw:0})";
                        }
                    }
                    break;
                }
                case TextEl x:
                {
                    var sz = g.MeasureString(x.Text, Font(x.Size, x.Bold ? FontStyle.Bold : FontStyle.Regular));
                    if (x.X + sz.Width > W + 1 || x.Y + sz.Height > H + 1) yield return $"文字「{x.Text}」が場面の外に出る";
                    break;
                }
                case MenuEl m:
                {
                    var w = m.Items.Max(i => g.MeasureString(i, Font(13)).Width) + 40;
                    if (m.X + w > W || m.Y + MenuEl.ItemHeight * m.Items.Length > H) yield return $"メニュー「{m.Items[0]}」が場面の外に出る";
                    break;
                }
                case WindowEl w:
                {
                    var tw = g.MeasureString(w.Title, Font(13)).Width;
                    if (w.Kind != WinKind.Browser && tw > w.R.Width - 100) yield return $"窓「{w.Title}」のタイトルが長すぎる";
                    break;
                }
            }
        }
    }

    private static string Describe(Element e) => e switch
    {
        WindowEl w => $"窓「{w.Title}」",
        BoxEl b => $"箱「{b.Text}」",
        TextEl t => $"文字「{t.Text}」",
        FileEl f => $"ファイル「{f.Name}」",
        _ => e.GetType().Name,
    };

    public void Dispose()
    {
        _cache?.Dispose();
        foreach (var f in _fonts.Values) f.Dispose();
        _fonts.Clear();
        _center.Dispose();
        _centerTop.Dispose();
        _left.Dispose();
        _plain.Dispose();
    }
}
