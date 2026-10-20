using System.Drawing;
using StepAnimator.Core.Model;

namespace StepAnimator.Core.Content.Scripts;

/// <summary>
/// 台本 (JSON) から手順の流れを組み立てる。部品の置き場所・大きさ・ページ送りはここで自動的に決める。
/// 文字は <see cref="TextMetrics"/> で測り、枠に収まらないものは折り返す (箇条書き) か「…」で切り詰める。
/// </summary>
public sealed class ScriptLayout
{
    /// <summary>直さないといけないこと (操作に動きが無い・必須の項目が無い など)。</summary>
    public List<string> Problems { get; } = [];

    /// <summary>直したほうがよいこと (文字を切り詰めた・行を減らした など)。</summary>
    public List<string> Warnings { get; } = [];

    public static readonly string[] Screens =
        ["terminal", "editor", "doc", "browser", "explorer", "dialog", "viewer", "installer", "vs", "ssms", "stage"];

    public static readonly string[] Kinds = ["dev", "research", "mixed"];

    public Track Build(ProjectScript p)
    {
        if (string.IsNullOrWhiteSpace(p.Id)) Problems.Add("id がありません");
        if (string.IsNullOrWhiteSpace(p.Title)) Problems.Add("title がありません");
        if (!ProjectCatalog.Categories.Contains(p.Category)) Problems.Add($"category「{p.Category}」は決められた分類にありません");
        if (!Kinds.Contains(p.Kind)) Problems.Add($"kind「{p.Kind}」は dev / research / mixed のどれかにしてください");
        if (p.Summary.Length < 20) Problems.Add("summary が短すぎます");
        if (p.Chapters.Count == 0) Problems.Add("章がありません");

        var t = new TrackBuilder("p:" + p.Id, p.Title, p.Summary);
        for (var ci = 0; ci < p.Chapters.Count; ci++)
        {
            var ch = p.Chapters[ci];
            var chNo = ci + 1;
            if (ch.Steps.Count == 0) Problems.Add($"第 {chNo} 章「{ch.Title}」に手順がありません");
            t.Chapter(ch.Title, c =>
            {
                foreach (var st in ch.Steps)
                {
                    var where = $"第 {chNo} 章「{st.Title}」";
                    if (st.Aim.Length <= 10) Problems.Add($"{where}: aim (ねらい) が短すぎます");
                    if (st.Ops.Count < 2) Problems.Add($"{where}: 操作が 2 つ以上必要です");
                    if (st.Ok.Count == 0) Problems.Add($"{where}: ok (確認すること) がありません");
                    if (st.Ref.Count == 0) Problems.Add($"{where}: ref (参考にした実物) がありません");
                    var title = st.Title;
                    c.Step(title, st.Aim, s => new StepLayout(this, where, st, s).Run());
                    foreach (var x in st.Ok) c.Ok(x);
                    foreach (var x in st.Pit) c.Pit(x);
                    foreach (var x in st.Ref) c.Ref(x);
                }
            });
        }
        var track = t.Build();
        foreach (var s in track.Steps)
        {
            if (s.Timeline.Total >= 120) Problems.Add($"手順 {s.Number}「{s.Title}」が {s.Timeline.Total:0} 秒あります (120 秒未満にしてください)");
        }
        return track;
    }

    internal static Tone ToneOf(string? tone, Tone fallback) => tone?.ToLowerInvariant() switch
    {
        "blue" => Tone.Blue,
        "green" => Tone.Green,
        "orange" => Tone.Orange,
        "red" => Tone.Red,
        "purple" => Tone.Purple,
        "gray" or "grey" => Tone.Gray,
        "neutral" => Tone.Neutral,
        _ => fallback,
    };

    /// <summary>手順 1 つの場面を組み立てる。</summary>
    private sealed class StepLayout(ScriptLayout owner, string where, StepScript step, StepBuilder s)
    {
        private const float W = StepBuilder.W;
        private const float H = StepBuilder.H;
        private const float Gap = 8;

        private readonly bool _hasSide = step.Ops.Any(o => o.Note is not null);
        private readonly bool _hasStamp = step.Ops.Any(o => !string.IsNullOrWhiteSpace(o.Stamp));
        private RectangleF Main => new(20, 14, _hasSide ? 640 : 920, 512);
        private static readonly RectangleF SideArea = new(674, 14, 266, 512);

        private int _beat;
        private string _screen = "stage";
        private Element? _window;
        private Element? _stageTitle;
        private RectangleF _inner;
        private float _y;
        private readonly List<Element> _page = [];
        private readonly List<Element> _side = [];
        private readonly List<Element> _transient = [];
        private float _sideY = SideArea.Y;
        private StampEl? _stamp;
        private int _codeNo = 1;

        // 表の状態 (見出しと列幅は、同じ見出しの続きの行でそろえる)
        private string[]? _header;
        private float[]? _weights;
        private bool _headerOnPage;

        // この操作で足した部品
        private readonly List<Element> _added = [];

        public void Run()
        {
            for (var i = 0; i < step.Ops.Count; i++)
            {
                var op = step.Ops[i];
                var opWhere = $"{where} 操作 {i + 1}";
                if (string.IsNullOrWhiteSpace(op.Text)) owner.Problems.Add($"{opWhere}: text (操作の文) がありません");
                s.Op(op.Text);
                _beat = i;
                _added.Clear();
                CloseOld(_transient);
                _transient.Clear();

                if (i == 0) OpenScreen(op.Screen ?? step.Screen ?? new ScreenScript());
                else if (op.Screen is not null) OpenScreen(op.Screen);
                if (op.Clear) ClearPage();

                var content = PlaceContent(op, opWhere);
                Menu(op, opWhere);
                if (op.Mark is not null) Mark(op.Mark, content);
                Clicks(op, content, opWhere);
                if (op.Note is not null) Note(op.Note);
                if (!string.IsNullOrWhiteSpace(op.Stamp)) Stamp(op.Stamp);

                if (_added.Count == 0) owner.Problems.Add($"{opWhere}「{op.Text}」: 場面に足すもの (lines・rows・boxes など) がありません");
            }
        }

        private T Put<T>(T e) where T : Element
        {
            s.Add(e);
            _added.Add(e);
            return e;
        }

        /// <summary>前の操作で現れた部品を、この操作の始まりで消す。</summary>
        private void CloseOld(IEnumerable<Element> elements)
        {
            var old = elements.Where(e => e.Beat < _beat).ToArray();
            if (old.Length > 0) s.Close(old);
        }

        // ---- 画面 ------------------------------------------------------------------

        private void OpenScreen(ScreenScript sc)
        {
            var type = (sc.Type ?? "stage").ToLowerInvariant();
            if (!Screens.Contains(type))
            {
                owner.Problems.Add($"{where}: 画面の種類「{sc.Type}」はありません ({string.Join(" / ", Screens)})");
                type = "doc";
            }
            var close = new List<Element>(_page);
            if (_window is not null) close.Add(_window);
            if (_stageTitle is not null) close.Add(_stageTitle);
            CloseOld(close);
            _page.Clear();
            _window = null;
            _stageTitle = null;
            _screen = type;
            _header = null;
            _weights = null;
            _headerOnPage = false;
            _codeNo = 1;

            var m = Main;
            if (type == "stage")
            {
                _inner = m;
                if (!string.IsNullOrWhiteSpace(sc.Title))
                {
                    var title = sc.Title;
                    Fit(ref title, m.Width - 8, 18, bold: true);
                    _stageTitle = Put(new TextEl(m.X + 4, m.Y + 2, title, 18, Tone.Neutral, true));
                    _inner = RectangleF.FromLTRB(m.X, m.Y + 36, m.Right, m.Bottom);
                }
                _y = _inner.Y;
                return;
            }

            var kind = type switch
            {
                "terminal" => WinKind.Terminal,
                "editor" => WinKind.Pane,
                "doc" => WinKind.Document,
                "browser" => WinKind.Browser,
                "explorer" => WinKind.Explorer,
                "dialog" => WinKind.Dialog,
                "viewer" => WinKind.Viewer,
                "installer" => WinKind.Installer,
                "vs" => WinKind.VisualStudio,
                "ssms" => WinKind.Ssms,
                _ => WinKind.Document,
            };
            var winTitle = sc.Title ?? type switch
            {
                "terminal" => "ターミナル - PowerShell",
                "vs" => "Microsoft Visual Studio",
                "ssms" => "SQL Server Management Studio",
                _ => "",
            };
            _window = Put(new WindowEl(m, winTitle, kind));
            var top = Chrome.ContentTop(kind);
            _inner = RectangleF.FromLTRB(m.X + 10, m.Y + top + 10, m.Right - 10, m.Bottom - 10);
            _y = _inner.Y;
        }

        private void ClearPage()
        {
            CloseOld(_page);
            _page.RemoveAll(e => e.Beat < _beat);
            _y = _page.Count == 0 ? _inner.Y : _y;
            _headerOnPage = false;
        }

        private string DefaultStyle => _screen switch
        {
            "terminal" => "terminal",
            "editor" => "code",
            "explorer" => "tree",
            _ => "bullets",
        };

        // ---- 中身 ------------------------------------------------------------------

        /// <summary>中身 1 かたまり (高さを先に求め、置くときに部品を作る)。</summary>
        private sealed class Piece
        {
            public required Func<float> Height { get; init; }
            public required Func<float, PointF?> Place { get; init; }
            public Func<bool>? Trim { get; init; }
        }

        private List<RectangleF> PlaceContent(OpScript op, string opWhere)
        {
            var pieces = BuildPieces(op, opWhere);
            if (pieces.Count == 0) return [];
            float Total() => pieces.Sum(p => p.Height());

            if (_y + Total() > _inner.Bottom && _page.Any(e => e.Beat < _beat))
            {
                ClearPage();
                // 表の見出しの有無が変わるので組み立て直す
                pieces = BuildPieces(op, opWhere, quiet: true);
            }
            var trimmed = false;
            while (_y + Total() > _inner.Bottom)
            {
                var cut = false;
                foreach (var p in pieces)
                {
                    if (p.Trim is not null && p.Trim())
                    {
                        cut = true;
                        break;
                    }
                }
                if (!cut) break;
                trimmed = true;
            }
            if (trimmed) owner.Warnings.Add($"{opWhere}: 行が多くて画面に入りきらないので、後ろの行を省きました");
            if (_y + Total() > _inner.Bottom + 0.5f)
            {
                owner.Problems.Add($"{opWhere}: 中身が多すぎて画面に入りきりません (箱・入力欄・ファイルを減らすか、操作を分けてください)");
            }

            var rects = new List<RectangleF>();
            foreach (var p in pieces)
            {
                var h = p.Height();
                var before = _added.Count;
                var anchor = p.Place(_y);
                var bounds = _added.Skip(before).Select(e => e.Bounds).Where(b => b.Width > 0).ToList();
                if (bounds.Count > 0)
                {
                    var u = bounds.Aggregate(RectangleF.Union);
                    rects.Add(u);
                }
                _anchors.Add(anchor);
                _y += h;
            }
            return rects;
        }

        private readonly List<PointF?> _anchors = [];

        private List<Piece> BuildPieces(OpScript op, string opWhere, bool quiet = false)
        {
            _anchors.Clear();
            var list = new List<Piece>();
            var warn = quiet ? new List<string>() : owner.Warnings;
            var iw = _inner.Width;

            // 小見出し
            if (!string.IsNullOrWhiteSpace(op.Heading))
            {
                var text = op.Heading;
                if (Fit(ref text, iw - 4, 16, bold: true)) warn.Add($"{opWhere}: 小見出しを切り詰めました「{op.Heading}」");
                list.Add(new Piece
                {
                    Height = () => 28,
                    Place = y => Anchor(Page(Put(new TextEl(_inner.X, y + 2, text, 16, Tone.Blue, true))), 40, 12),
                });
            }

            // 行
            if (op.Lines is { Count: > 0 })
            {
                var style = (op.Style ?? DefaultStyle).ToLowerInvariant();
                var (ls, size, mono) = style switch
                {
                    "code" => (LinesStyle.Code, 12f, true),
                    "terminal" => (LinesStyle.Terminal, 13f, true),
                    "tree" => (LinesStyle.Tree, 14f, false),
                    "plain" => (LinesStyle.Plain, 14f, false),
                    "bullets" => (LinesStyle.Bullets, 15f, false),
                    _ => (LinesStyle.Bullets, 15f, false),
                };
                if (style is not ("code" or "terminal" or "tree" or "plain" or "bullets")) owner.Problems.Add($"{opWhere}: style「{op.Style}」はありません");
                var lines = PrepareLines(op.Lines, ls, size, mono, iw, opWhere, warn);
                var lh = size * 1.55f;
                // コードと端末は、続けて足した行が 1 枚につながって見えるよう、すき間を空けない
                var joined = ls is LinesStyle.Code or LinesStyle.Terminal;
                list.Add(new Piece
                {
                    Height = () => lines.Count * lh + (joined ? 2 : 8 + Gap),
                    Place = y =>
                    {
                        var e = new LinesEl(new RectangleF(_inner.X, y, iw, lines.Count * lh + 8), lines.ToArray(), ls, size)
                        {
                            FirstNumber = ls == LinesStyle.Code ? _codeNo : 1,
                        };
                        if (ls == LinesStyle.Code) _codeNo += lines.Count;
                        Page(Put(e));
                        return new PointF(_inner.X + Math.Min(120, iw / 3), y + 4 + lh / 2);
                    },
                    Trim = () =>
                    {
                        if (lines.Count <= 1) return false;
                        lines.RemoveAt(lines.Count - 1);
                        return true;
                    },
                });
            }

            // 表
            if (op.Columns is { Count: > 0 } || op.Rows is { Count: > 0 })
            {
                // 前の表と同じ見出しなら、新しい表にせず続きの行として足す (列幅をそろえる)
                var newTable = op.Columns is { Count: > 0 } && (_header is null || !op.Columns.SequenceEqual(_header));
                var header = newTable ? op.Columns!.ToArray() : _header;
                if (header is null)
                {
                    owner.Problems.Add($"{opWhere}: rows の前に columns (表の見出し) を書いてください");
                }
                else
                {
                    var weights = newTable ? Weights(header, op) : _weights!;
                    var showHeader = newTable || !_headerOnPage;
                    var rows = (op.Rows ?? []).Select(r => FitRow(r, header, weights, iw, false, opWhere, warn)).ToList();
                    var head = FitRow(header.ToList(), header, weights, iw, true, opWhere, warn);
                    const float rh = 13 * 1.9f;
                    if (newTable)
                    {
                        _header = header;
                        _weights = weights;
                    }
                    list.Add(new Piece
                    {
                        Height = () => (rows.Count + (showHeader ? 1 : 0)) * rh + (ContinuesTable(op, header) ? 0 : Gap),
                        Place = y =>
                        {
                            Page(Put(new TableEl(new RectangleF(_inner.X, y, iw, 0), head, rows.ToArray(), weights, 13) { ShowHeader = showHeader }));
                            _headerOnPage = true;
                            return new PointF(_inner.X + Math.Min(80, iw * weights[0] / weights.Sum() / 2), y + (showHeader ? rh : 0) + rh / 2);
                        },
                        Trim = () =>
                        {
                            if (rows.Count <= 1) return false;
                            rows.RemoveAt(rows.Count - 1);
                            return true;
                        },
                    });
                }
            }

            // 箱
            if (op.Boxes is { Count: > 0 }) list.Add(BoxesPiece(op, opWhere, warn));

            // チェックボックス
            if (op.Checks is { Count: > 0 })
            {
                var items = op.Checks.Select(c =>
                {
                    var on = !c.StartsWith('-');
                    var text = on ? c : c[1..].TrimStart();
                    Fit(ref text, iw - 36, 14);
                    return (text, on);
                }).ToList();
                list.Add(new Piece
                {
                    Height = () => items.Count * 26 + Gap,
                    Place = y =>
                    {
                        for (var i = 0; i < items.Count; i++)
                            Page(Put(new CheckEl(_inner.X + 4, y + 4 + i * 26, items[i].text, items[i].on)));
                        return new PointF(_inner.X + 12, y + 12);
                    },
                });
            }

            // 入力欄
            if (op.Fields is { Count: > 0 })
            {
                var fw = Math.Min(iw - 8, 520);
                var fields = op.Fields.Select(f =>
                {
                    var label = f.Label;
                    Fit(ref label, fw, 12);
                    var value = f.Value;
                    if (FitWidth(ref value, fw - 16, 13)) warn.Add($"{opWhere}: 入力欄「{f.Label}」の値を切り詰めました");
                    return (label, value);
                }).ToList();
                list.Add(new Piece
                {
                    Height = () => fields.Count * 56 + 2,
                    Place = y =>
                    {
                        for (var i = 0; i < fields.Count; i++)
                            Page(Put(new FieldEl(new RectangleF(_inner.X + 4, y + 18 + i * 56, fw, 28), fields[i].label, fields[i].value)));
                        return new PointF(_inner.X + 4 + fw / 2, y + 32);
                    },
                });
            }

            // ボタン
            if (!string.IsNullOrWhiteSpace(op.Button))
            {
                var text = op.Button;
                Fit(ref text, 260, 13);
                var bw = Math.Min(300, Math.Max(110, TextMetrics.Width(text, 13) + 28));
                var fw = Math.Min(iw - 8, 520);
                list.Add(new Piece
                {
                    Height = () => 40,
                    Place = y =>
                    {
                        var x = _inner.X + 4 + fw - bw;
                        Page(Put(new ButtonEl(new RectangleF(x, y + 2, bw, 30), text, true)));
                        _button = new PointF(x + bw / 2, y + 17);
                        return _button;
                    },
                });
            }

            // ファイル
            if (op.Files is { Count: > 0 })
            {
                var perRow = Math.Max(1, (int)(iw / 120));
                var files = op.Files.ToList();
                var rowsCount = (files.Count + perRow - 1) / perRow;
                list.Add(new Piece
                {
                    Height = () => rowsCount * 84 + 4,
                    Place = y =>
                    {
                        for (var i = 0; i < files.Count; i++)
                        {
                            var name = files[i];
                            var kind = FileKinds.Of(name) ?? FileKind.Other;
                            var x = _inner.X + (i % perRow) * 120 + 40;
                            var fy = y + 6 + i / perRow * 84;
                            Page(Put(new FileEl(x, fy, name.TrimEnd('/'), kind)));
                        }
                        return new PointF(_inner.X + 60, y + 26);
                    },
                });
            }

            // 進み具合の棒
            if (!string.IsNullOrWhiteSpace(op.Progress))
            {
                var bw = Math.Min(iw - 8, 520);
                var label = op.Progress;
                Fit(ref label, bw - 80, 12, bold: true);
                list.Add(new Piece
                {
                    Height = () => 36,
                    Place = y =>
                    {
                        Page(Put(new BarEl(new RectangleF(_inner.X + 4, y + 6, bw, 22), label)));
                        return new PointF(_inner.X + 4 + bw / 2, y + 17);
                    },
                });
            }
            return list;
        }

        private PointF? _button;

        private static PointF? Anchor(TextEl e, float dx, float dy) => new PointF(e.X + dx, e.Y + dy);

        private T Page<T>(T e) where T : Element
        {
            _page.Add(e);
            return e;
        }

        /// <summary>行を幅に合わせる。箇条書きと文章は折り返し、コード・端末・木は「…」で切り詰める。</summary>
        private List<string> PrepareLines(List<string> src, LinesStyle style, float size, bool mono, float width, string opWhere, List<string> warn)
        {
            var result = new List<string>();
            var cut = 0;
            foreach (var raw0 in src)
            {
                var raw = raw0.Replace("\t", "    ").TrimEnd();
                var prefix = "";
                var body = raw;
                if (raw.StartsWith("\\*", StringComparison.Ordinal))
                {
                    prefix = "\\";
                    body = raw[1..];
                }
                else if (raw.StartsWith('*'))
                {
                    prefix = "*";
                    body = raw[1..];
                }

                switch (style)
                {
                    case LinesStyle.Code:
                    {
                        var b = body;
                        if (FitWidth(ref b, width - 38, size, mono: true)) cut++;
                        result.Add(prefix + b);
                        break;
                    }
                    case LinesStyle.Terminal:
                    {
                        var b = body;
                        if (b.StartsWith("> ", StringComparison.Ordinal))
                        {
                            var cmd = b[2..];
                            if (FitWidth(ref cmd, width - 38 - size, size, mono: true)) cut++;
                            b = "> " + cmd;
                        }
                        else if (FitWidth(ref b, width - 6, size, mono: true))
                        {
                            cut++;
                        }
                        result.Add(prefix + b);
                        break;
                    }
                    case LinesStyle.Tree:
                    {
                        var indent = body.Length - body.TrimStart().Length;
                        var text = body.Trim();
                        var folder = text.EndsWith('/');
                        if (folder) text = text[..^1];
                        if (FitWidth(ref text, width - 24 - indent / 2 * 16, size)) cut++;
                        result.Add(prefix + new string(' ', indent) + text + (folder ? "/" : ""));
                        break;
                    }
                    case LinesStyle.Bullets:
                    {
                        var indent = body.Length - body.TrimStart().Length;
                        var text = body.Trim();
                        // 1 行目は印のぶん、続きの行は印の後ろにそろえて折り返す
                        var head = TextMetrics.Wrap(text, width - 18 - indent * 8, size).FirstOrDefault() ?? "";
                        result.Add(prefix + new string(' ', indent) + head);
                        var rest = text[Math.Min(text.Length, head.Length)..].TrimStart();
                        if (rest.Length > 0)
                        {
                            foreach (var cont in TextMetrics.Wrap(rest, width - 28, size)) result.Add(prefix + "\t" + cont);
                        }
                        break;
                    }
                    default:
                    {
                        var text = body.Trim();
                        var wrapped = TextMetrics.Wrap(text, width - 4, size);
                        if (wrapped.Count == 0) wrapped.Add("");
                        result.AddRange(wrapped.Select(w => prefix + w));
                        break;
                    }
                }
            }
            if (cut > 0) warn.Add($"{opWhere}: 幅に入りきらない行を {cut} 行切り詰めました (先頭「{src[0]}」)");
            return result;
        }

            /// <summary>列幅の割合。見出しと、続きの行も含めた中身の幅から決める。</summary>
        private float[] Weights(string[] header, OpScript first)
        {
            var rows = new List<List<string>>(first.Rows ?? []);
            var idx = step.Ops.IndexOf(first);
            for (var i = idx + 1; i < step.Ops.Count; i++)
            {
                var o = step.Ops[i];
                if (o.Screen is not null || o.Columns is { Count: > 0 } && !o.Columns.SequenceEqual(header)) break;
                if (o.Rows is not null) rows.AddRange(o.Rows);
            }
            var n = header.Length;
            var need = new float[n];
            for (var c = 0; c < n; c++)
            {
                need[c] = TextMetrics.Width(header[c], 13, bold: true) + 14;
                foreach (var r in rows)
                {
                    if (c < r.Count) need[c] = Math.Max(need[c], TextMetrics.Width(CellText(r[c]), 13) + 14);
                }
                need[c] = Math.Max(need[c], 48);
            }
            var width = _inner.Width;
            var sum = need.Sum();
            if (sum <= width) return need.Select(x => x / sum * width).ToArray();

            // 狭い列はそのまま、広い列で残りを分け合う
            var alloc = new float[n];
            var open = Enumerable.Range(0, n).ToList();
            var rest = width;
            while (open.Count > 0)
            {
                var share = rest / open.Count;
                var small = open.Where(c => need[c] <= share).ToList();
                if (small.Count == 0)
                {
                    foreach (var c in open) alloc[c] = share;
                    break;
                }
                foreach (var c in small)
                {
                    alloc[c] = need[c];
                    rest -= need[c];
                    open.Remove(c);
                }
            }
            return alloc;
        }

        /// <summary>次の操作がこの表の続きの行を足し、この操作では表のあとに何も置かないなら true (すき間を空けずにつなぐ)。</summary>
        private bool ContinuesTable(OpScript op, string[] header)
        {
            if (op.Boxes is { Count: > 0 } || op.Checks is { Count: > 0 } || op.Fields is { Count: > 0 } || op.Files is { Count: > 0 }
                || !string.IsNullOrWhiteSpace(op.Button) || !string.IsNullOrWhiteSpace(op.Progress)) return false;
            var i = step.Ops.IndexOf(op);
            if (i < 0 || i + 1 >= step.Ops.Count) return false;
            var next = step.Ops[i + 1];
            return next.Screen is null && !next.Clear && string.IsNullOrWhiteSpace(next.Heading) && next.Lines is not { Count: > 0 }
                && next.Rows is { Count: > 0 } && (next.Columns is not { Count: > 0 } || next.Columns.SequenceEqual(header));
        }

        private static string CellText(string cell) => cell.Length > 1 && cell[0] is '!' or '+' or '?' ? cell[1..] : cell;

        private string[] FitRow(List<string> row, string[] header, float[] weights, float width, bool bold, string opWhere, List<string> warn)
        {
            if (row.Count != header.Length && !bold) owner.Problems.Add($"{opWhere}: 表の行「{string.Join(" | ", row)}」の列数が見出し ({header.Length} 列) と違います");
            var total = weights.Sum();
            var result = new string[header.Length];
            for (var c = 0; c < header.Length; c++)
            {
                var cell = c < row.Count ? row[c] : "";
                var mark = cell.Length > 1 && cell[0] is '!' or '+' or '?' ? cell[..1] : "";
                var text = mark.Length > 0 ? cell[1..] : cell;
                var cw = width * weights[c] / total - 8;
                if (FitWidth(ref text, cw - 2, 13, bold)) warn.Add($"{opWhere}: 表のセルを切り詰めました「{cell}」");
                result[c] = mark + text;
            }
            return result;
        }

        private Piece BoxesPiece(OpScript op, string opWhere, List<string> warn)
        {
            var boxes = op.Boxes!;
            var n = boxes.Count;
            var maxCols = _inner.Width >= 760 ? 4 : 3;
            var rowsCount = (n + maxCols - 1) / maxCols;
            var cols = (n + rowsCount - 1) / rowsCount;
            var gap = op.Flow ? 40f : 14f;
            var bw = Math.Min(340, (_inner.Width - gap * (cols - 1)) / cols);
            var x0 = _inner.X + (_inner.Width - (cols * bw + gap * (cols - 1))) / 2;
            var rowGap = op.Flow ? 30f : 12f;

            var prepared = boxes.Select(b =>
            {
                var title = b.Title;
                if (Fit(ref title, bw - 16, 15, bold: true)) warn.Add($"{opWhere}: 箱の見出しを切り詰めました「{b.Title}」");
                var sub = b.Text;
                var headH = TextMetrics.Height(title, 15, bw - 12, bold: true);
                var subH = sub is null ? 0 : TextMetrics.Height(sub, 12, bw - 12) + 2;
                if (sub is not null && subH > 120)
                {
                    while (sub.Length > 4 && TextMetrics.Height(sub + "…", 12, bw - 12) + 2 > 120) sub = sub[..^2];
                    sub += "…";
                    subH = TextMetrics.Height(sub, 12, bw - 12) + 2;
                    warn.Add($"{opWhere}: 箱「{b.Title}」の説明を切り詰めました");
                }
                return (title, sub, h: Math.Max(46, headH + subH + 12), tone: ToneOf(b.Tone, Tone.Blue));
            }).ToList();
            var rowH = Enumerable.Range(0, rowsCount)
                .Select(r => prepared.Skip(r * cols).Take(cols).Max(p => p.h)).ToArray();

            return new Piece
            {
                Height = () => rowH.Sum() + rowGap * (rowsCount - 1) + Gap + 4,
                Place = y =>
                {
                    var top = y + 2;
                    BoxEl? prev = null;
                    PointF? first = null;
                    for (var r = 0; r < rowsCount; r++)
                    {
                        for (var c = 0; c < cols; c++)
                        {
                            var i = r * cols + c;
                            if (i >= n) break;
                            var p = prepared[i];
                            var rect = new RectangleF(x0 + c * (bw + gap), top, bw, rowH[r]);
                            if (op.Flow && prev is not null)
                            {
                                if (c > 0)
                                {
                                    Page(Put(new ArrowEl(new PointF(prev.R.Right + 3, prev.R.Y + prev.R.Height / 2),
                                        new PointF(rect.X - 3, rect.Y + rect.Height / 2), null, Tone.Gray)));
                                }
                                else
                                {
                                    Page(Put(new ArrowEl(new PointF(prev.R.X + prev.R.Width / 2, prev.R.Bottom + 2),
                                        new PointF(rect.X + rect.Width / 2, rect.Y - 2), null, Tone.Gray)));
                                }
                            }
                            prev = Page(Put(new BoxEl(rect, p.title, p.tone, p.sub)));
                            first ??= new PointF(rect.X + rect.Width / 2, rect.Y + rect.Height / 2);
                        }
                        top += rowH[r] + rowGap;
                    }
                    return first;
                },
            };
        }

        // ---- メニュー・注目枠・ポインター・説明・判子 ------------------------------------

        private void Menu(OpScript op, string opWhere)
        {
            if (op.Menu is not { Items.Count: > 0 } menu) return;
            var items = menu.Items.Select(i =>
            {
                var t = i;
                Fit(ref t, 300, 13);
                return t;
            }).ToArray();
            var x = _inner.X + 8;
            var h = MenuEl.ItemHeight * items.Length + 4;
            var y = Math.Min(_inner.Y + 4, H - h - 4);
            if (y < 0)
            {
                owner.Problems.Add($"{opWhere}: メニューの項目が多すぎます");
                return;
            }
            var sel = Math.Clamp(menu.Selected, 0, items.Length - 1);
            _added.Add(s.Click(x + 30, Math.Max(4, y - 6)));
            var m = Put(new MenuEl(x, y, items, sel));
            _transient.Add(m);
        }

        private void Mark(string note, List<RectangleF> content)
        {
            if (content.Count == 0)
            {
                owner.Warnings.Add($"{where}: mark を付ける中身がありません");
                return;
            }
            var u = content.Aggregate(RectangleF.Union);
            u = RectangleF.Inflate(u, 4, 3);
            u = RectangleF.FromLTRB(Math.Max(2, u.X), Math.Max(2, u.Y), Math.Min(W - 2, u.Right), Math.Min(H - 2, u.Bottom));
            var text = note;
            Fit(ref text, Math.Min(420, Math.Max(120, u.Width - 10)), 12, bold: true);
            var below = u.Y - 24 < _inner.Y - 6 && u.Bottom + 24 < H;
            Page(Put(new MarkEl(u, text, below)));
        }

        private void Clicks(OpScript op, List<RectangleF> content, string opWhere)
        {
            if (!string.IsNullOrWhiteSpace(op.Button) && _button is PointF b)
            {
                _added.Add(s.Click(b.X, b.Y, op.Click ?? "クリック"));
                _button = null;
                return;
            }
            if (op.Click is null) return;
            var target = _anchors.FirstOrDefault(a => a is not null);
            if (target is null && content.Count > 0)
            {
                var r = content[0];
                target = new PointF(r.X + Math.Min(60, r.Width / 2), r.Y + Math.Min(12, r.Height / 2));
            }
            if (target is not PointF p)
            {
                owner.Warnings.Add($"{opWhere}: click で押すものがありません");
                return;
            }
            var caption = op.Click;
            Fit(ref caption, 200, 12, bold: true);
            _added.Add(s.Click(Math.Clamp(p.X, 4, W - 20), Math.Clamp(p.Y, 4, H - 30), caption));
        }

        private void Note(NoteScript note)
        {
            var w = SideArea.Width;
            var title = note.Title;
            if (Fit(ref title, w - 16, 15, bold: true)) owner.Warnings.Add($"{where}: 説明の箱の見出しを切り詰めました「{note.Title}」");
            var sub = string.IsNullOrWhiteSpace(note.Text) ? null : note.Text;
            var headH = TextMetrics.Height(title, 15, w - 12, bold: true);
            var subH = sub is null ? 0 : TextMetrics.Height(sub, 12, w - 12) + 2;
            var limit = SideArea.Height - (_hasStamp ? 70 : 0);
            if (headH + subH + 12 > Math.Min(limit, 220))
            {
                while (sub is not null && sub.Length > 4 && headH + TextMetrics.Height(sub + "…", 12, w - 12) + 14 > Math.Min(limit, 220)) sub = sub[..^2];
                if (sub is not null) sub += "…";
                subH = sub is null ? 0 : TextMetrics.Height(sub, 12, w - 12) + 2;
                owner.Warnings.Add($"{where}: 説明の箱「{note.Title}」の文を切り詰めました");
            }
            var h = Math.Max(48, headH + subH + 12);
            var bottom = SideArea.Y + limit;
            if (_sideY + h > bottom)
            {
                CloseOld(_side);
                _side.RemoveAll(e => e.Beat < _beat);
                _sideY = SideArea.Y;
            }
            var box = Put(new BoxEl(new RectangleF(SideArea.X, _sideY, w, h), title, ToneOf(note.Tone, Tone.Blue), sub));
            _side.Add(box);
            _sideY += h + 10;
        }

        private void Stamp(string text)
        {
            var t = text.Trim();
            Fit(ref t, 200, 18, bold: true);
            if (_stamp is not null) CloseOld([_stamp]);
            var (x, y) = _hasSide ? (SideArea.X + SideArea.Width / 2, SideArea.Bottom - 34) : (Main.Right - 110, Main.Bottom - 44);
            _stamp = Put(new StampEl(x, y, t, Tone.Green));
        }

        // ---- 文字を収める --------------------------------------------------------------

        private static bool Fit(ref string text, float width, float size, bool bold = false) =>
            TextMetrics.Fit(ref text, width, size, bold);

        private static bool FitWidth(ref string text, float width, float size, bool bold = false, bool mono = false) =>
            TextMetrics.Fit(ref text, width, size, bold, mono);
    }
}
