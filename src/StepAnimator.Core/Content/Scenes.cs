using StepAnimator.Core.Model;

namespace StepAnimator.Core.Content;

/// <summary>
/// 何度も出てくる場面 (Visual Studio の窓・ソリューション エクスプローラー・ダイアログ・端末など) を組み立てる道具。
/// 座標は 960×540。
/// </summary>
public static class Scenes
{
    // ---- Visual Studio の窓 -------------------------------------------------

    public const float VsX = 20, VsY = 14, VsW = 920, VsH = 512;

    /// <summary>ソリューション エクスプローラーの位置。</summary>
    public const float PaneX = 652, PaneY = 66, PaneW = 280, PaneH = 452;

    /// <summary>ツリーの 1 行の高さ (14pt × 1.55)。</summary>
    public const float TreeLine = 13 * 1.55f;

    /// <summary>ツリーの文字の始まり (ペインの見出しの下)。</summary>
    public const float TreeTop = PaneY + 26;

    public static WindowEl Vs(this StepBuilder s, string solution = "MyApp") =>
        s.Win(VsX, VsY, VsW, VsH, $"{solution} - Microsoft Visual Studio", WinKind.VisualStudio);

    /// <summary>メニューバーの項目の中心。</summary>
    public static (float X, float Y) VsMenuPoint(string label) =>
        (VsX + Chrome.MenuItemX(Chrome.VsMenus, label) + Chrome.MenuItemWidth(label) / 2,
         VsY + Chrome.TitleHeight + Chrome.BarHeight / 2);

    /// <summary>メニューバーの項目を押して、ドロップダウンから選ぶ。</summary>
    public static MenuEl VsMenu(this StepBuilder s, string label, int selected, params string[] items)
    {
        var (x, y) = VsMenuPoint(label);
        s.Click(x, y);
        return s.Menu(VsX + Chrome.MenuItemX(Chrome.VsMenus, label), VsY + Chrome.TitleHeight + Chrome.BarHeight, selected, items);
    }

    public static WindowEl SolutionPane(this StepBuilder s) =>
        s.Win(PaneX, PaneY, PaneW, PaneH, "ソリューション エクスプローラー", WinKind.Pane);

    /// <summary>ソリューション エクスプローラーの中身。行頭の * は新しく増えた行 (色付き)。</summary>
    public static LinesEl SolutionTree(this StepBuilder s, params string[] lines) =>
        s.Lines(PaneX + 6, TreeTop, PaneW - 12, PaneH - 32, LinesStyle.Tree, 13, lines);

    /// <summary>ツリーの i 行目 (0 始まり) の文字のあたり。</summary>
    public static (float X, float Y) TreePoint(int i, int indent = 0) =>
        (PaneX + 50 + indent * 16, TreeTop + 4 + i * TreeLine + TreeLine / 2);

    /// <summary>コードを書く場所 (エディター)。</summary>
    public static WindowEl Editor(this StepBuilder s, string file) =>
        s.Win(VsX + 8, PaneY, PaneX - VsX - 16, PaneH, file, WinKind.Pane);

    public static LinesEl EditorCode(this StepBuilder s, params string[] lines) =>
        s.Code(VsX + 12, PaneY + 26, PaneX - VsX - 24, PaneH - 30, lines);

    /// <summary>ツリーの行を右クリックして、右クリック メニューを出す。</summary>
    public static MenuEl RightClickTree(this StepBuilder s, int line, int indent, int selected, params string[] items)
    {
        var (x, y) = TreePoint(line, indent);
        s.Click(x, y, "右クリック");
        return s.Menu(PaneX - 236, y - 4, selected, items);
    }

    /// <summary>右クリック メニューの「追加 ▶」から開く子メニュー。</summary>
    public static MenuEl SubMenu(this StepBuilder s, MenuEl parent, int selected, params string[] items)
    {
        var y = parent.Y + MenuEl.ItemHeight * parent.Selected;
        s.Click(parent.X + 60, y + MenuEl.ItemHeight / 2);
        return s.Menu(parent.X - 220, y, selected, items);
    }

    // ---- ダイアログ ---------------------------------------------------------

    public const float DlgX = 110, DlgY = 70, DlgW = 560, DlgH = 400;

    public static WindowEl Dialog(this StepBuilder s, string title, float x = DlgX, float y = DlgY, float w = DlgW, float h = DlgH) =>
        s.Win(x, y, w, h, title, WinKind.Dialog);

    /// <summary>ダイアログ右下のボタンを置いて押す。</summary>
    public static ButtonEl PressDialogButton(this StepBuilder s, string text, float x = DlgX + DlgW - 130, float y = DlgY + DlgH - 46, bool primary = true)
    {
        var b = s.Button(x, y, 110, text, primary);
        s.Click(x + 55, y + 15);
        return b;
    }

    /// <summary>
    /// 「新しいプロジェクトの追加」の 5 操作 (右クリック → テンプレート → 名前と場所 → フレームワーク → 確認)。
    /// </summary>
    public static void AddProject(this StepBuilder s, string template, string description, string name, string folder,
        string[] treeBefore, string[] treeAfter, string? extra = null)
    {
        s.Op("ソリューション エクスプローラーで「ソリューション 'MyApp'」を右クリック →［追加］→［新しいプロジェクト］を選ぶ");
        s.Vs();
        s.SolutionPane();
        var before = s.SolutionTree(treeBefore);
        var m1 = s.RightClickTree(0, 0, 2, "ソリューションのビルド", "ソリューションのリビルド", "追加  ▶", "-", "プロパティ");
        var m2 = s.SubMenu(m1, 0, "新しいプロジェクト...", "既存のプロジェクト...", "新しいソリューション フォルダー");

        s.Op($"「新しいプロジェクトの追加」の検索欄に「{template}」と入力し、言語が C# の［{template}］を選んで［次へ］を押す");
        s.Close(m1, m2);
        var d1 = s.Dialog("新しいプロジェクトの追加");
        var f1 = s.Field(DlgX + 20, DlgY + 60, 340, "テンプレートの検索", template);
        var c1 = s.Text(DlgX + 380, DlgY + 64, "C#　 Windows　 すべての種類", 12, Tone.Gray);
        var b1 = s.Box(DlgX + 20, DlgY + 110, 520, 64, $"{template}（C#）", Tone.Blue, description);
        var b2 = s.Box(DlgX + 20, DlgY + 184, 520, 44, $"{template}（Visual Basic）", Tone.Gray);
        s.Click(DlgX + 200, DlgY + 140);
        var n1 = s.PressDialogButton("次へ");

        s.Op($"プロジェクト名に {name}、場所に …\\MyApp\\{folder} を入力して［次へ］を押す");
        s.Close(d1, f1, c1, b1, b2, n1);
        var d2 = s.Dialog("新しいプロジェクトを構成します");
        var t2 = s.Text(DlgX + 20, DlgY + 40, template, 16, Tone.Blue, true);
        var f2 = s.Field(DlgX + 20, DlgY + 100, 520, "プロジェクト名", name);
        var f3 = s.Field(DlgX + 20, DlgY + 160, 520, "場所", $@"C:\Users\…\Desktop\Calude\MyApp\{folder}\");
        var n2 = s.PressDialogButton("次へ");

        s.Op("フレームワークで「.NET 10.0（長期的なサポート）」を選んで［作成］を押す");
        s.Close(d2, t2, f2, f3, n2);
        var d3 = s.Dialog("追加情報");
        var f4 = s.Field(DlgX + 20, DlgY + 100, 520, "フレームワーク", ".NET 10.0 (長期的なサポート)");
        var n3 = s.PressDialogButton("作成");

        s.Op($"ソリューション エクスプローラーに {name} が増えたことを確かめる" + (extra is null ? "" : $"（{extra}）"));
        s.Close(d3, f4, n3, before);
        s.SolutionTree(treeAfter);
        s.Mark(PaneX + 4, TreeTop + 2, PaneW - 8, TreeLine * treeAfter.Length + 6, $"{name} ができた", below: true);
        s.Stamp(360, 300, "追加完了");
    }

    /// <summary>「フォルダーを右クリック →［追加］→［クラス］→ 名前 →［追加］」の 2 操作。</summary>
    public static void AddClass(this StepBuilder s, string[] tree, int folderLine, int indent, string fileName,
        string kind = "クラス")
    {
        var node = tree[folderLine].Trim().TrimStart('*').Trim();
        var where = node.EndsWith('/') ? $"{node.TrimEnd('/')} フォルダー" : node;
        s.Op($"{where}を右クリック →［追加］→［{kind}］を選ぶ");
        s.Vs();
        s.SolutionPane();
        s.SolutionTree(tree);
        var m1 = s.RightClickTree(folderLine, indent, 0, "追加  ▶", "-", "切り取り", "コピー", "名前の変更");
        var selected = kind switch
        {
            "クラス" => 3,
            "ユーザー コントロール (Windows フォーム)" => 4,
            _ => 0,
        };
        var m2 = s.SubMenu(m1, selected, "新しい項目...", "既存の項目...", "新しいフォルダー", "クラス...", "ユーザー コントロール (Windows フォーム)...");

        s.Op($"名前に {fileName} と入力して［追加］を押す");
        s.Close(m1, m2);
        var d = s.Dialog("新しい項目の追加", 120, 110, 520, 300);
        var b = s.Box(140, 160, 480, 44, kind, Tone.Blue);
        var f = s.Field(140, 300, 480, "名前", fileName);
        var n = s.PressDialogButton("追加", 510, 360);
        s.Op($"{fileName} がエディターに開いたら、ひな形を消して次のコードを入力する");
        s.Close(d, b, f, n);
    }

    // ---- コード (VS のエディター) ------------------------------------------------

    /// <summary>コードの 1 行の高さ (12pt × 1.55)。</summary>
    public const float CodeLine = 12 * 1.55f;

    /// <summary>エディターの line 行目 (1 始まり) の上端。</summary>
    public static float EditorLineY(int line) => PaneY + 26 + 4 + (line - 1) * CodeLine;

    /// <summary>エディターの first 行目から続きのコードを足す。</summary>
    public static LinesEl EditorPart(this StepBuilder s, int first, params string[] lines) =>
        s.Add(new LinesEl(new System.Drawing.RectangleF(VsX + 12, EditorLineY(first) - 4, PaneX - VsX - 24, lines.Length * CodeLine + 6),
            lines, LinesStyle.Code, 12) { FirstNumber = first });

    /// <summary>エディターの行に注目枠を付ける。</summary>
    public static MarkEl MarkEditor(this StepBuilder s, int line, int count, string note, bool below = false) =>
        s.Mark(VsX + 46, EditorLineY(line) - 2, PaneX - VsX - 62, count * CodeLine + 2, note, below);

    /// <summary>右側 (ソリューション エクスプローラーの上) に出す説明の箱。</summary>
    public static BoxEl Note(this StepBuilder s, float y, float h, string title, string sub, Tone tone = Tone.Blue) =>
        s.Box(PaneX, y, PaneW, h, title, tone, sub);

    /// <summary>保存してビルドし、エラーが無いことを確かめる操作。</summary>
    public static void SaveAndBuild(this StepBuilder s, string project = "MyApp.Core")
    {
        s.Op("Ctrl+S で保存し、Ctrl+Shift+B でビルドして、エラーが 0 件であることを確かめる");
        s.Win(VsX + 8, 404, PaneX - VsX - 16, 114, "出力 - ビルド", WinKind.Pane);
        s.Lines(VsX + 14, 430, PaneX - VsX - 28, 84, LinesStyle.Plain, 12,
            $"ビルドを開始しました: プロジェクト: {project}, 構成: Debug Any CPU",
            $"{project} -> …\\bin\\Debug\\net10.0\\{project}.dll",
            "========== ビルド: 1 正常終了、0 失敗、0 最新の状態、0 スキップ ==========");
        s.Stamp(PaneX - 90, 380, "ビルド成功");
    }

    // ---- 大きなコードの窓 (SQL・スクリプト・文書) -------------------------------

    public const float BigX = 20, BigY = 14, BigW = 620, BigH = 512;

    public static WindowEl BigEditor(this StepBuilder s, string title) =>
        s.Win(BigX, BigY, BigW, BigH, title, WinKind.Pane);

    public static float BigLineY(int line) => BigY + 24 + 4 + (line - 1) * CodeLine;

    /// <summary>大きな窓の first 行目からコードを足す。</summary>
    public static LinesEl BigCode(this StepBuilder s, int first, params string[] lines) =>
        s.Add(new LinesEl(new System.Drawing.RectangleF(BigX + 4, BigLineY(first) - 4, BigW - 8, lines.Length * CodeLine + 6),
            lines, LinesStyle.Code, 12) { FirstNumber = first });

    public static MarkEl MarkBig(this StepBuilder s, int line, int count, string note, bool below = false) =>
        s.Mark(BigX + 38, BigLineY(line) - 2, BigW - 52, count * CodeLine + 2, note, below);

    /// <summary>大きな窓の右側の説明の箱。</summary>
    public static BoxEl Side(this StepBuilder s, float y, float h, string title, string sub, Tone tone = Tone.Blue) =>
        s.Box(BigX + BigW + 14, y, StepBuilder.W - BigX - BigW - 34, h, title, tone, sub);

    // ---- 端末・ブラウザー・エクスプローラー -------------------------------

    public static WindowEl Terminal(this StepBuilder s, float x, float y, float w, float h, string title = "ターミナル - PowerShell") =>
        s.Win(x, y, w, h, title, WinKind.Terminal);

    /// <summary>端末の窓と打ち込む行。</summary>
    public static LinesEl TermBlock(this StepBuilder s, float x, float y, float w, float h, params string[] lines)
    {
        s.Terminal(x, y, w, h);
        return s.Term(x + 6, y + 30, w - 12, h - 34, lines);
    }

    public static WindowEl Browser(this StepBuilder s, float x, float y, float w, float h, string url) =>
        s.Win(x, y, w, h, url, WinKind.Browser);

    public static WindowEl Explorer(this StepBuilder s, float x, float y, float w, float h, string path) =>
        s.Win(x, y, w, h, path, WinKind.Explorer);

    /// <summary>コードの窓 (VS 以外の場面で使う)。</summary>
    public static LinesEl CodeWindow(this StepBuilder s, float x, float y, float w, float h, string title, params string[] lines)
    {
        s.Win(x, y, w, h, title, WinKind.Pane);
        return s.Code(x + 4, y + 24, w - 8, h - 28, lines);
    }
}
