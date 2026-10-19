using StepAnimator.Core.Model;

namespace StepAnimator.Core.Content;

// 開発手順 第 11 章〜第 19 章 (画面・起動・テスト・ビルド・実行・配布・文書)
public static partial class DevTrack
{
    private static readonly string[] AppTree =
    [
        "ソリューション 'MyApp' (3 プロジェクト)",
        "  src/",
        "    MyApp.App",
        "      Controls/",
        "      Forms/",
        "      Views/",
        "      appsettings.json",
        "      Form1.cs",
        "      Program.cs",
        "    MyApp.Core",
        "  tests/",
        "    MyApp.Tests",
    ];

    private static readonly string[] TestTree =
    [
        "ソリューション 'MyApp' (3 プロジェクト)",
        "  src/",
        "    MyApp.App",
        "    MyApp.Core",
        "  tests/",
        "    MyApp.Tests",
        "      依存関係",
    ];

    // 第 11 章 --------------------------------------------------------------------
    private static void UiParts(TrackBuilder t) => t.Chapter("画面の土台と部品を作る", c => c
        .Step("見た目をそろえる UiTheme.cs を作る",
            "色・文字の大きさ・よく使うボタンの形を 1 か所に決め、どの画面でも同じ見た目にする。",
            s =>
            {
                s.AddClass(AppTree, 2, 2, "UiTheme.cs");
                s.Editor("UiTheme.cs");
                s.EditorCode(
                    "namespace MyApp.App;",
                    "",
                    "/// <summary>画面の色と文字をそろえる。</summary>",
                    "internal static class UiTheme",
                    "{",
                    "    public static readonly Font Body = new(\"Meiryo UI\", 10f);",
                    "    public static readonly Font Heading = new(\"Meiryo UI\", 12f, FontStyle.Bold);",
                    "    public static readonly Color Accent = Color.FromArgb(15, 108, 189);",
                    "    public static readonly Color Panel = Color.FromArgb(245, 247, 250);",
                    "",
                    "    /// <summary>「次にやること」の帯に置く青いボタン。</summary>",
                    "    public static Button NextButton(string text) => new()",
                    "    {",
                    "        Text = text, AutoSize = true, BackColor = Accent,",
                    "        ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = Heading,",
                    "    };",
                    "}");

                s.Op("文字（Font）と色（Color）を名前付きで決めておく");
                s.MarkEditor(6, 4, "ここを直せば全画面が変わる");

                s.Op("よく使う部品（次へ進む青いボタン）を作るメソッドも置く");
                s.MarkEditor(12, 5, "同じ形のボタンを何度でも作れる", below: true);
                s.Note(300, 90, "見た目は 1 か所で決める", "画面ごとに色を書くと、少しずつずれていく");

                s.SaveAndBuild("MyApp.App");
            })
        .Ok("ビルドが成功する")
        .Pit("Font はたくさん new すると Windows の資源を使う。static readonly で使い回す")
        .Ref(@"source-tutorial-generator\src\SourceTutor.App\UiTheme.cs / entra-ad-spec-viewer\src\SpecViewer.App\AppTheme.cs")

        .Step("タブの中身（RegisterView）をユーザー コントロールで作る",
            "タブ 1 枚分の画面を、独立した部品（UserControl）として作る。フォームに全部を書かず、タブごとに分ける。",
            s =>
            {
                s.AddClass(AppTree, 5, 3, "RegisterView.cs", "ユーザー コントロール (Windows フォーム)");
                s.Editor("RegisterView.cs");
                s.EditorCode(
                    "using MyApp.Core.Services;",
                    "",
                    "namespace MyApp.App.Views;",
                    "",
                    "/// <summary>① ソース登録タブの中身。</summary>",
                    "public sealed partial class RegisterView : UserControl",
                    "{",
                    "    private readonly TextBox _folder = new() { Dock = DockStyle.Top };",
                    "    private readonly Button _register = new()",
                    "        { Text = \"データベースへ登録\", Dock = DockStyle.Top };",
                    "    private readonly ListBox _result = new() { Dock = DockStyle.Fill };",
                    "    public RegisterView(AppServices services)",
                    "    {",
                    "        InitializeComponent();",
                    "        Controls.Add(_result);",
                    "        Controls.Add(_register);",
                    "        Controls.Add(_folder);",
                    "        _register.Click += async (_, _) => await RegisterAsync(services);",
                    "    }",
                    "}");

                s.Op("部品（入力欄・ボタン・一覧）はフィールドとしてコードで作る");
                s.MarkEditor(8, 4, "部品を作る");

                s.Op("Dock を使う部品は「下に来るものから先に」 Controls.Add する（Fill を最初に足す）");
                s.MarkEditor(15, 3, "Fill → Top → Top の順");
                s.Box(Scenes.PaneX, 300, Scenes.PaneW, 40, "_folder（Top）", Tone.Blue);
                s.Box(Scenes.PaneX, 344, Scenes.PaneW, 40, "_register（Top）", Tone.Purple);
                s.Box(Scenes.PaneX, 388, Scenes.PaneW, 110, "_result（Fill）", Tone.Green, "残りを全部使う");

                s.Op("ボタンを押したときの処理は第 12 章で RegisterAsync として書く。同じ形で ② の BrowseView も作る");
                s.MarkEditor(18, 1, "押したら RegisterAsync を呼ぶ", below: true);

                s.Op("RegisterView.Designer.cs は自動生成。デザイナーは使わないので中身はそのままにする");
                s.Stamp(500, 140, "Designer.cs は自動生成");
            })
        .Ok("Views に RegisterView.cs（と自動生成の RegisterView.Designer.cs）ができている")
        .Pit("Controls.Add の順番を逆にすると、Fill の部品が上の部品の下に潜り込んで隠れる")
        .Pit("RegisterAsync はまだ無いので、この時点ではビルドすると CS0103 が出る。第 12 章で書き足すと消える")
        .Ref(@"source-tutorial-generator\src\SourceTutor.App\Views（タブごとの View）"));

    // 第 12 章 --------------------------------------------------------------------
    private static void Forms(TrackBuilder t) => t.Chapter("画面（フォーム）を作る", c => c
        .Step("Form1 の名前を MainForm に変える",
            "テンプレートが作った Form1 を、役割の分かる名前（MainForm）に変える。ファイル名とクラス名を同時に変える。",
            s =>
            {
                s.Op("ソリューション エクスプローラーで Form1.cs を選び、F2 キーを押す");
                s.Vs();
                s.SolutionPane();
                var t0 = s.SolutionTree(AppTree);
                var (x, y) = Scenes.TreePoint(7, 3);
                s.Click(x, y, "選んで F2");

                s.Op("MainForm.cs と入力して Enter を押す");
                s.Field(Scenes.PaneX - 260, y - 14, 230, "新しい名前", "MainForm.cs");

                s.Op("「コード要素 'Form1' への参照もすべて名前を変更しますか?」に［はい］を押す");
                var d = s.Dialog("Microsoft Visual Studio", 140, 180, 460, 170);
                var tx = s.Text(160, 220, "このプロジェクトのコード要素 'Form1' への\n参照もすべて名前を変更しますか?", 14);
                var ok = s.PressDialogButton("はい", 470, 300);

                s.Op("ツリーの名前が MainForm.cs になり、Program.cs の new Form1() も new MainForm() に変わったことを確かめる");
                s.Close(d, tx, ok, t0);
                string[] renamed = [.. AppTree];
                renamed[7] = "*      MainForm.cs";
                s.SolutionTree(renamed);
                s.Editor("Program.cs");
                s.EditorCode(
                    "        ApplicationConfiguration.Initialize();",
                    "*        Application.Run(new MainForm());");
                s.Stamp(400, 300, "名前変更");
            })
        .Ok("MainForm.cs・MainForm.Designer.cs・MainForm.resx の 3 つの名前がそろって変わっている")
        .Pit("［いいえ］を押すとクラス名が Form1 のまま残り、ファイル名と食い違う")
        .Ref(@"サンプル_SourceTutorialGenerator.md 手順 93「MainForm.cs を作る」")

        .Step("MainForm にタブを並べる",
            "第 1 章で決めたタブ（①②）を TabControl に並べ、各タブに View を入れる。",
            s =>
            {
                s.Op("MainForm.cs を右クリック →［コードの表示］（F7）でコードを開く");
                s.Vs();
                s.SolutionPane();
                string[] tree = [.. AppTree];
                tree[7] = "      MainForm.cs";
                s.SolutionTree(tree);
                var (x, y) = Scenes.TreePoint(7, 3);
                s.Click(x, y, "右クリック →［コードの表示］");

                s.Op("コンストラクターで AppServices を受け取り、TabControl にタブを足すコードを書く");
                s.Editor("MainForm.cs");
                s.EditorCode(
                    "using MyApp.App.Views;",
                    "using MyApp.Core.Services;",
                    "",
                    "namespace MyApp.App;",
                    "",
                    "public partial class MainForm : Form",
                    "{",
                    "    public MainForm(AppServices services)",
                    "    {",
                    "        InitializeComponent();",
                    "        Text = \"MyApp\";",
                    "        var tabs = new TabControl { Dock = DockStyle.Fill, Font = UiTheme.Body };",
                    "        tabs.TabPages.Add(Page(\"① ソース登録\", new RegisterView(services)));",
                    "        tabs.TabPages.Add(Page(\"② ソース閲覧\", new BrowseView(services)));",
                    "        Controls.Add(tabs);",
                    "    }",
                    "    private static TabPage Page(string title, Control view)",
                    "    {",
                    "        view.Dock = DockStyle.Fill;",
                    "        return new TabPage(title) { Controls = { view } };",
                    "    }",
                    "}");

                s.Op("タブの見出しに ①② の番号を付けて、作業の順に並べる");
                s.MarkEditor(13, 2, "作業の順に足す", below: true);

                s.Op("出来上がりの形を確かめる");
                s.Win(Scenes.PaneX, 290, Scenes.PaneW, 220, "MyApp", WinKind.Viewer);
                s.Box(Scenes.PaneX + 6, 320, 130, 28, "① ソース登録", Tone.Purple);
                s.Box(Scenes.PaneX + 140, 320, 130, 28, "② ソース閲覧", Tone.Gray);
                s.Field(Scenes.PaneX + 4, 372, Scenes.PaneW - 20, "フォルダー", @"C:\work\sample");
                s.Button(Scenes.PaneX + 4, 408, Scenes.PaneW - 20, "データベースへ登録", true);
            })
        .Ok("MainForm のコンストラクターが AppServices を受け取る")
        .Pit("InitializeComponent() を消すと、Designer.cs に書かれた設定（大きさなど）が反映されない")
        .Ref(@"source-tutorial-generator\src\SourceTutor.App\Forms\MainForm.cs")

        .Step("ボタンを押したときの処理（イベント）を書く",
            "ボタン → 画面 → サービス → リポジトリ → データベースの順に呼び出しをつなぐ。重い処理は await で待ち、画面を固めない。",
            s =>
            {
                s.Op("RegisterView.cs に RegisterAsync メソッドを書き足す");
                s.Vs();
                s.SolutionPane();
                s.SolutionTree(AppTree);
                s.Editor("RegisterView.cs");
                s.EditorCode(
                    "    private async Task RegisterAsync(AppServices services)",
                    "    {",
                    "        if (!Directory.Exists(_folder.Text))",
                    "        {",
                    "            MessageBox.Show(\"フォルダーが見つかりません。\", \"登録\");",
                    "            return;",
                    "        }",
                    "        _register.Enabled = false;",
                    "        try",
                    "        {",
                    "            var root = _folder.Text;",
                    "            var p = await Task.Run(() => services.Registration.Register(root));",
                    "            _result.Items.Add($\"{p.Name} を登録しました（Id {p.Id}）\");",
                    "        }",
                    "        finally",
                    "        {",
                    "            _register.Enabled = true;",
                    "        }",
                    "    }");

                s.Op("入力の確かめ（フォルダーがあるか）を先に行い、だめならメッセージを出して戻る");
                s.MarkEditor(3, 5, "先に入力を確かめる");

                s.Op("Task.Run で重い処理を裏で動かし、await で終わるのを待つ（その間も画面は動く）");
                s.MarkEditor(12, 1, "画面を固めない", below: true);

                s.Op("処理中はボタンを押せなくし、finally で必ず元に戻す");
                s.MarkEditor(8, 1, "二重押し防止");

                s.Op("呼び出しのつながりを確かめる");
                s.Box(Scenes.PaneX, 290, Scenes.PaneW, 34, "ボタン（App）", Tone.Purple);
                s.Arrow(Scenes.PaneX + 140, 326, Scenes.PaneX + 140, 336);
                s.Box(Scenes.PaneX, 338, Scenes.PaneW, 34, "RegistrationService（Core）", Tone.Blue);
                s.Arrow(Scenes.PaneX + 140, 374, Scenes.PaneX + 140, 384);
                s.Box(Scenes.PaneX, 386, Scenes.PaneW, 34, "ProjectRepository（Core）", Tone.Blue);
                s.Arrow(Scenes.PaneX + 140, 422, Scenes.PaneX + 140, 432);
                s.Box(Scenes.PaneX, 434, Scenes.PaneW, 34, "SQL Server", Tone.Orange);
            })
        .Ok("RegisterView から RegistrationService が呼ばれる形になり、ビルドが成功する")
        .Pit("await を付けずに重い処理を直接呼ぶと、終わるまで画面が「応答なし」になる")
        .Pit("Task.Run の中から _folder.Text などの部品に触ると例外になる。値は先に変数（root）へ取り出しておく")
        .Ref(@"source-tutorial-generator\src\SourceTutor.App\Views\RegisterView.cs"));

    // 第 13 章 --------------------------------------------------------------------
    private static void Startup(TrackBuilder t) => t.Chapter("起動処理を作る", c => c
        .Step("Program.cs に起動の手順を書く",
            "設定を読む → 部品を組み立てる → データベースにつながるか確かめる → 画面を出す、の順に起動する。",
            s =>
            {
                s.Op("MyApp.App の Program.cs をダブルクリックで開く");
                s.Vs();
                s.SolutionPane();
                s.SolutionTree(AppTree);
                var (x, y) = Scenes.TreePoint(8, 3);
                s.Click(x, y, "ダブルクリック");

                s.Op("中身を次のコードに書き換える");
                s.Editor("Program.cs");
                s.EditorCode(
                    "using MyApp.Core.Data;",
                    "using MyApp.Core.Services;",
                    "",
                    "namespace MyApp.App;",
                    "",
                    "internal static class Program",
                    "{",
                    "    [STAThread]",
                    "    private static void Main()",
                    "    {",
                    "        ApplicationConfiguration.Initialize();",
                    "        var path = Path.Combine(AppContext.BaseDirectory, \"appsettings.json\");",
                    "        var services = new AppServices(AppConfig.Load(path));",
                    "        if (!services.Database.CanConnect())",
                    "        {",
                    "            MessageBox.Show(\"データベースにつながりません。\", \"MyApp\");",
                    "            return;",
                    "        }",
                    "        Application.Run(new MainForm(services));",
                    "    }");

                s.Op("[STAThread] と ApplicationConfiguration.Initialize() はテンプレートのまま残す（Windows フォームの決まりごと）");
                s.MarkEditor(8, 1, "消さない");
                s.MarkEditor(11, 1, "高 DPI・既定のフォントなどの初期設定", below: true);

                s.Op("AppContext.BaseDirectory は EXE があるフォルダー。そこにコピーされた appsettings.json を読む");
                s.MarkEditor(12, 2, "設定 → 組み立て");

                s.Op("つながらないときは分かる言葉で知らせて終わる（いきなり例外の画面を出さない）");
                s.MarkEditor(14, 5, "起動前の確認");

                s.SaveAndBuild("MyApp.App");
            })
        .Ok("ソリューション全体のビルドが成功する")
        .Pit("Environment.CurrentDirectory で設定を探すと、ショートカットから起動したときに見つからない。BaseDirectory を使う")
        .Ref(@"source-tutorial-generator\src\SourceTutor.App\Program.cs"));

    // 第 14 章 --------------------------------------------------------------------
    private static void Tests(TrackBuilder t) => t.Chapter("単体テストを書く", c => c
        .Step("テスト用のデータ（TestData.cs）を作る",
            "テストのたびに同じ状態を用意できるよう、一時フォルダーに小さなサンプルを作るクラスを用意する。",
            s =>
            {
                s.AddClass(TestTree, 5, 2, "TestData.cs");
                s.Editor("TestData.cs");
                s.EditorCode(
                    "namespace MyApp.Tests;",
                    "",
                    "/// <summary>テスト用の小さなフォルダーを一時フォルダーに作る。</summary>",
                    "internal sealed class TestData : IDisposable",
                    "{",
                    "    public string Root { get; } = Directory.CreateTempSubdirectory(\"myapp-\").FullName;",
                    "",
                    "    public TestData()",
                    "    {",
                    "        File.WriteAllLines(Path.Combine(Root, \"A.cs\"), [\"class A\", \"{\", \"}\"]);",
                    "        File.WriteAllText(Path.Combine(Root, \"b.sql\"), \"SELECT 1;\");",
                    "        Directory.CreateDirectory(Path.Combine(Root, \"bin\"));",
                    "        File.WriteAllText(Path.Combine(Root, \"bin\", \"skip.cs\"), \"// 数えない\");",
                    "    }",
                    "",
                    "    public void Dispose() => Directory.Delete(Root, recursive: true);",
                    "}");

                s.Op("中身が分かっている小さなファイルを作る（A.cs は 3 行、bin の中は数えないはず）");
                s.MarkEditor(10, 4, "答えが分かっているデータ");

                s.Op("IDisposable にして、テストが終わったら一時フォルダーを消す");
                s.MarkEditor(16, 1, "後片付け", below: true);
                s.Note(300, 90, "本物のデータに頼らない", "どの PC でも、何度でも同じ結果になる");
            })
        .Ok("TestData.cs ができている")
        .Pit("Desktop など本物のフォルダーを読むテストにすると、PC によって結果が変わる")
        .Ref(@"source-tutorial-generator\tests\SourceTutor.Tests\TestData.cs")

        .Step("テストを書く（準備 → 実行 → 確認）",
            "[Fact] を付けたメソッドに、準備（Arrange）・実行（Act）・確認（Assert）の 3 段でテストを書く。",
            s =>
            {
                s.AddClass(TestTree, 5, 2, "ScanServiceTests.cs");
                s.Editor("ScanServiceTests.cs");
                s.EditorCode(
                    "using MyApp.Core.Services;",
                    "",
                    "namespace MyApp.Tests;",
                    "",
                    "public sealed class ScanServiceTests",
                    "{",
                    "    [Fact]",
                    "    public void Scan_binとobjの中は数えない()",
                    "    {",
                    "        // 準備 (Arrange)",
                    "        using var data = new TestData();",
                    "        // 実行 (Act)",
                    "        var files = new ScanService().Scan(data.Root);",
                    "        // 確認 (Assert)",
                    "        Assert.Equal(2, files.Count);",
                    "        Assert.Contains(files, f => f.Path == \"A.cs\" && f.Lines == 3);",
                    "        Assert.DoesNotContain(files, f => f.Path.Contains(\"bin\"));",
                    "    }",
                    "}");

                s.Op("[Fact] が付いたメソッドが 1 つのテスト。メソッド名に「何を確かめるか」を書く");
                s.MarkEditor(7, 2, "テストの名前 = 確かめること");

                s.Op("準備・実行・確認の 3 段に分けて書く");
                s.MarkEditor(10, 4, "準備と実行");
                s.MarkEditor(15, 3, "期待どおりかを確かめる", below: true);

                s.Op("同じ形で Scan_拡張子で種類を分ける と、MarkdownExporterTests（# 見出しと表の行が出るか）も書く");
                s.Note(300, 110, "MarkdownExporterTests", "一時ファイルに書かせて、\"# Demo\" と \"| A.cs | 3 |\" が含まれるかを確かめる", Tone.Green);
            })
        .Ok("テストのクラスが 2 つ（ScanServiceTests・MarkdownExporterTests）、テストが 3 つある")
        .Pit("1 つのテストで色々確かめすぎると、失敗したときに原因が分かりにくい。確かめることを絞る")
        .Ref(@"entra-ad-spec-viewer\tests\SpecViewer.Tests（177 件）"));

    // 第 15 章 --------------------------------------------------------------------
    private static void BuildChapter(TrackBuilder t) => t.Chapter("ビルドする", c => c
        .Step("ソリューション全体をビルドする",
            "3 つのプロジェクトをまとめて機械が実行できる形（DLL・EXE）にする。",
            s =>
            {
                s.Op("［ビルド］メニュー →［ソリューションのビルド］を選ぶ（Ctrl+Shift+B）");
                s.Vs();
                var m = s.VsMenu("ビルド", 0, "ソリューションのビルド", "ソリューションのリビルド", "ソリューションのクリーン", "-", "MyApp.App のビルド");

                s.Op("［出力］ウィンドウで、Core → App → Tests の順にビルドされることを確かめる");
                s.Close(m);
                s.Win(Scenes.VsX + 8, 70, 900, 260, "出力 - ビルド", WinKind.Pane);
                s.Lines(Scenes.VsX + 14, 96, 888, 230, LinesStyle.Plain, 13,
                    "ビルドを開始しました...",
                    "1>------ ビルド開始: プロジェクト: MyApp.Core, 構成: Debug Any CPU ------",
                    @"1>MyApp.Core -> C:\…\src\MyApp.Core\bin\Debug\net10.0\MyApp.Core.dll",
                    "2>------ ビルド開始: プロジェクト: MyApp.App, 構成: Debug Any CPU ------",
                    @"2>MyApp.App -> C:\…\src\MyApp.App\bin\Debug\net10.0-windows\MyApp.App.dll",
                    "3>------ ビルド開始: プロジェクト: MyApp.Tests, 構成: Debug Any CPU ------",
                    @"3>MyApp.Tests -> C:\…\tests\MyApp.Tests\bin\Debug\net10.0\MyApp.Tests.dll",
                    "*========== ビルド: 3 正常終了、0 失敗、0 最新の状態、0 スキップ ==========");

                s.Op("参照される Core が先にビルドされる（参照の向きから順番が自動で決まる）");
                s.Box(80, 360, 200, 50, "1. MyApp.Core", Tone.Blue);
                s.Arrow(282, 385, 338, 385);
                s.Box(340, 360, 200, 50, "2. MyApp.App", Tone.Purple);
                s.Arrow(542, 385, 598, 385);
                s.Box(600, 360, 200, 50, "3. MyApp.Tests", Tone.Green);

                s.Op("最後の行が「3 正常終了、0 失敗」なら成功");
                s.Stamp(780, 460, "ビルド成功");
            })
        .Ok("「ビルド: 3 正常終了、0 失敗」と出る")
        .Pit("［出力］が見えないときは［表示］→［出力］で開く")
        .Ref(@"サンプル_SourceTutorialGenerator.md 第 17 章「ビルドする」")

        .Step("エラーを読んで、上から 1 件ずつ直す",
            "エラー一覧の読み方と、直してから再ビルドするまでの流れを身に付ける。",
            s =>
            {
                s.Op("ビルドに失敗したら［表示］→［エラー一覧］を開く");
                s.Vs();
                s.Win(Scenes.VsX + 8, 300, 900, 210, "エラー一覧", WinKind.Pane);
                s.Table(Scenes.VsX + 14, 328, 888, [0.8f, 4f, 2f, 0.6f], ["コード", "説明", "ファイル", "行"],
                    ["!CS0246", "型または名前空間の名前 'SqlConnection' が見つかりませんでした", "SqlDatabase.cs", "9"],
                    ["!CS0103", "現在のコンテキストに 'conn' という名前は存在しません", "SqlDatabase.cs", "12"],
                    ["?CS8618", "null 非許容のプロパティ 'Name' に値が入っていません", "Project.cs", "7"]);

                s.Op("一番上の 1 件だけを見る（下のエラーは、上の 1 件が原因で出ていることが多い）");
                s.Mark(Scenes.VsX + 12, 352, 892, 26, "まずこれだけ", below: true);

                s.Op("行をダブルクリックすると、エディターのその行へ飛ぶ");
                s.Click(400, 365, "ダブルクリック");
                s.CodeWindow(Scenes.VsX + 8, 66, 620, 220, "SqlDatabase.cs",
                    "*// using Microsoft.Data.SqlClient;  ← 書き忘れ",
                    "",
                    "namespace MyApp.Core.Data;",
                    "",
                    "public sealed class SqlDatabase(AppConfig config)",
                    "{",
                    "    public SqlConnection Open()   ← 9 行目：SqlConnection が分からない");

                s.Op("原因を直す（ここでは using の書き忘れ）。Ctrl+. で直し方の候補も出る");
                s.Menu(300, 120, 0, "using Microsoft.Data.SqlClient; を追加する", "Microsoft.Data.SqlClient.SqlConnection に変更する");

                s.Op("もう一度ビルドし、エラーが消えたことを確かめる。消えるまでくり返す");
                s.Stamp(700, 200, "エラー 0 件");
            })
        .Ok("エラー一覧が空になる")
        .Pit("警告（黄色の CS8618 など）はビルドを止めないが、null の扱いの間違いを教えてくれている。放置しない")
        .Pit("エラーの文章で検索するときは、コード（CS0246 など）で調べると早い")
        .Ref(@"サンプル_SourceTutorialGenerator.md「困ったときは」")

        .Step("ビルドで自動的にできるもの（作らなくてよいもの）を知る",
            "bin と obj はビルドがそのたびに作り直すフォルダー。手で作らず、触らず、Git にも入れない。",
            s =>
            {
                s.Op("エクスプローラーで src\\MyApp.App を開き、bin と obj ができていることを確かめる");
                s.Explorer(30, 30, 560, 480, @"src\MyApp.App");
                s.Tree(40, 64, 540, 440,
                    "MyApp.App/",
                    "*  bin/",
                    "*    Debug/",
                    "*      net10.0-windows/",
                    "          MyApp.App.exe",
                    "          MyApp.App.dll",
                    "          MyApp.Core.dll",
                    "          Microsoft.Data.SqlClient.dll",
                    "          appsettings.json",
                    "*  obj/",
                    "      project.assets.json",
                    "      MyApp.App.AssemblyInfo.cs",
                    "  Views/",
                    "  MainForm.cs",
                    "  Program.cs",
                    "  MyApp.App.csproj");

                s.Op("bin には実行に要るもの一式（EXE・DLL・設定）がそろう");
                s.Side(60, 100, "bin = できあがり", "参照した Core の DLL と NuGet の DLL も一緒にコピーされる", Tone.Green);

                s.Op("obj はビルドの途中の作業場所（パッケージの一覧・自動生成のコード）");
                s.Side(180, 100, "obj = 作業場所", "project.assets.json は NuGet の復元結果", Tone.Gray);

                s.Op("おかしくなったら［ビルド］→［ソリューションのクリーン］で消して、ビルドし直してよい");
                s.Side(300, 100, "消しても作り直せる", "だから Git には入れない（.gitignore 済み）", Tone.Orange);
                s.Stamp(780, 460, "手で作らない");
            })
        .Ok("bin\\Debug\\net10.0-windows に MyApp.App.exe がある")
        .Pit("bin の中の DLL をほかのフォルダーへ手でコピーして使わない。配布は第 18 章の発行（publish）で行う")
        .Ref(@"サンプル_SourceTutorialGenerator.md 第 16 章「ビルドで自動生成されるファイル」"));

    // 第 16 章 --------------------------------------------------------------------
    private static void Run(TrackBuilder t) => t.Chapter("実行して動きを確かめる", c => c
        .Step("F5 でデバッグ実行する",
            "Visual Studio から画面を起動し、途中で止めたり値を見たりできる状態（デバッグ実行）で動かす。",
            s =>
            {
                s.Op("MyApp.App を右クリック →［スタートアップ プロジェクトに設定］を選ぶ（太字になる）");
                s.Vs();
                s.SolutionPane();
                s.SolutionTree(AppTree);
                var m = s.RightClickTree(2, 2, 2, "ビルド", "リビルド", "スタートアップ プロジェクトに設定", "-", "プロパティ");

                s.Op("ツールバーの［▶ MyApp.App］を押す（F5 キーでもよい）");
                s.Close(m);
                s.Button(400, 66, 160, "▶ MyApp.App", true);
                s.Click(480, 81, "F5");

                s.Op("ビルドが自動で走り、MyApp の画面が開く");
                s.Win(120, 140, 520, 340, "MyApp", WinKind.Viewer);
                s.Box(128, 172, 130, 30, "① ソース登録", Tone.Purple);
                s.Box(262, 172, 130, 30, "② ソース閲覧", Tone.Gray);
                s.Field(136, 230, 488, "フォルダー", "");
                s.Button(136, 266, 488, "データベースへ登録", true);

                s.Op("止めるときは画面の ✕ で閉じるか、Visual Studio の［■ デバッグの停止］（Shift+F5）");
                s.Stamp(780, 300, "起動できた");
            })
        .Ok("MyApp の画面が開き、タブ ①② が見える")
        .Pit("「データベースにつながりません」と出たら、SQL Server のサービスが動いているか、接続文字列のインスタンス名が合っているかを確かめる")
        .Pit("スタートアップ プロジェクトが Core のままだと「クラス ライブラリは直接起動できません」と出る")
        .Ref(@"サンプル_SourceTutorialGenerator.md 第 18 章「実行して動きを確かめる」")

        .Step("ブレークポイントで止めて値を確かめる",
            "思ったとおりに動かないとき、処理を途中で止めて変数の中身を見る方法を覚える。",
            s =>
            {
                s.Op("RegisterView.cs の var p = await ... の行の左端（灰色の帯）をクリックし、赤い丸（ブレークポイント）を付ける");
                s.Vs();
                s.Editor("RegisterView.cs");
                s.EditorCode(
                    "        _register.Enabled = false;",
                    "        try",
                    "        {",
                    "            var root = _folder.Text;",
                    "*            var p = await Task.Run(() => services.Registration.Register(root));",
                    "            _result.Items.Add($\"{p.Name} を登録しました（Id {p.Id}）\");",
                    "        }");
                s.Text(Scenes.VsX + 12, Scenes.EditorLineY(5) - 6, "●", 18, Tone.Red, true);
                s.Click(Scenes.VsX + 20, Scenes.EditorLineY(5) + 8, "F9");

                s.Op("F5 で実行し、画面でフォルダーを入れて［データベースへ登録］を押す");
                s.Field(Scenes.PaneX, 120, Scenes.PaneW, "フォルダー", @"C:\work\sample");
                s.Button(Scenes.PaneX, 160, Scenes.PaneW, "データベースへ登録", true);
                s.Click(Scenes.PaneX + 140, 175);

                s.Op("赤い丸の行で止まる（黄色の矢印）。下の［ローカル］で変数の値を見る");
                s.Mark(Scenes.VsX + 40, Scenes.EditorLineY(5) - 2, 590, Scenes.CodeLine + 2, "ここで止まっている");
                s.Win(Scenes.VsX + 8, 300, 620, 160, "ローカル", WinKind.Pane);
                s.Table(Scenes.VsX + 14, 326, 608, [1f, 2.4f, 1.4f], ["名前", "値", "型"],
                    ["root", "\"C:\\\\work\\\\sample\"", "string"],
                    ["services", "{MyApp.Core.Services.AppServices}", "AppServices"],
                    ["this", "{MyApp.App.Views.RegisterView}", "RegisterView"]);

                s.Op("F10 で 1 行ずつ進め、F5 で続きを最後まで動かす");
                s.Box(Scenes.PaneX, 220, Scenes.PaneW, 120, "F10 = 1 行進む", Tone.Blue, "F11 = メソッドの中へ入る\nShift+F11 = メソッドから出る\nF5 = 続行");
            })
        .Ok("ブレークポイントで止まり、root に入力したフォルダーが入っていることが見える")
        .Pit("Release 構成で実行すると、最適化で変数が見えないことがある。普段は Debug で動かす")
        .Ref("参考 3 本はいずれも Debug でデバッグし、Release で発行している")

        .Step("画面を順に操作して、データベースまで届いたかを確かめる",
            "利用者と同じ順番で画面を操作し、結果が画面とデータベースの両方に出ることを確かめる。",
            s =>
            {
                s.Op("① ソース登録タブで、フォルダー欄に試すフォルダーのパスを入れる");
                s.Win(30, 30, 520, 300, "MyApp", WinKind.Viewer);
                s.Box(38, 62, 130, 30, "① ソース登録", Tone.Purple);
                s.Box(172, 62, 130, 30, "② ソース閲覧", Tone.Gray);
                s.Field(46, 120, 488, "フォルダー", @"C:\work\sample");

                s.Op("［データベースへ登録］を押す");
                s.Button(46, 156, 488, "データベースへ登録", true);
                s.Click(290, 171);

                s.Op("下の一覧に「sample を登録しました（Id 1）」と出る");
                s.Lines(46, 200, 488, 120, LinesStyle.Plain, 14, "*sample を登録しました（Id 1）");

                s.Op("SSMS で SELECT を実行し、Project と SourceFile に行が入ったことを確かめる");
                s.Win(400, 300, 540, 220, "SQLQuery1.sql - MyAppDb", WinKind.Ssms);
                s.Code(408, 352, 524, 46,
                    "SELECT p.Name, COUNT(*) AS Files FROM dbo.Project p",
                    "JOIN dbo.SourceFile f ON f.ProjectId = p.Id GROUP BY p.Name;");
                s.Table(408, 410, 524, [2f, 1f], ["Name", "Files"], ["sample", "12"]);

                s.Op("② ソース閲覧タブに切り替え、登録したものが一覧に出ることを確かめる");
                s.Stamp(240, 420, "画面 → DB まで確認");
            })
        .Ok("画面の結果と、データベースの行数が一致する")
        .Pit("同じフォルダーを 2 回登録すると Project が 2 行になる。重複を防ぎたいなら Name に一意制約を付ける")
        .Ref(@"source-tutorial-generator の ① → ④ → ⑥ の流れ（README「進め方」）"));

    // 第 17 章 --------------------------------------------------------------------
    private static void RunTests(TrackBuilder t) => t.Chapter("単体テストを動かす", c => c
        .Step("テスト エクスプローラーで全部のテストを動かす",
            "書いたテストをまとめて実行し、全部が合格（緑）になることを確かめる。コマンドでも同じことができる。",
            s =>
            {
                s.Op("［テスト］メニュー →［テスト エクスプローラー］を開く");
                s.Vs();
                var m = s.VsMenu("テスト", 1, "すべてのテストを実行", "テスト エクスプローラー", "-", "コード カバレッジの分析");

                s.Op("左上の［すべてのテストを実行］（Ctrl+R, A）を押す");
                s.Close(m);
                s.Win(Scenes.VsX + 8, 70, 600, 440, "テスト エクスプローラー", WinKind.Pane);
                s.Button(Scenes.VsX + 16, 98, 200, "▶▶ すべてのテストを実行", true);
                s.Click(Scenes.VsX + 116, 113);

                s.Op("ツリーが緑のチェックになり、「合格」の数が出ることを確かめる");
                s.Tree(Scenes.VsX + 16, 140, 580, 200,
                    "*MyApp.Tests (3)",
                    "*  MyApp.Tests/",
                    "*    MarkdownExporterTests",
                    "*      Write_表の行がファイルの数だけ出る",
                    "*    ScanServiceTests",
                    "*      Scan_binとobjの中は数えない",
                    "*      Scan_拡張子で種類を分ける");
                s.Text(Scenes.VsX + 16, 350, "✔ 合格: 3　✖ 失敗: 0　実行時間: 0.4 秒", 15, Tone.Green, true);

                s.Op("失敗（赤）したら、そのテストを選んで下の詳細でどの Assert が外れたかを見る");
                s.Box(Scenes.VsX + 16, 390, 580, 110, "失敗したときの見方", Tone.Red, "Assert.Equal() 失敗\n期待値: 2　実際の値: 3\n→ bin の中まで数えていないかを確かめる");

                s.Op("コマンドなら dotnet test で同じことができる（自動化や CI で使う）");
                s.TermBlock(630, 70, 300, 200,
                    "> dotnet test",
                    "テストの実行を開始しています...",
                    "+成功!   -失敗: 0、合格: 3",
                    "+スキップ: 0、合計: 3");
                s.Stamp(780, 330, "全部合格");
            })
        .Ok("合格 3・失敗 0 になる")
        .Pit("テストがツリーに出てこないときは、いったんソリューションをビルドする")
        .Ref(@"entra-ad-spec-viewer（dotnet test tests\SpecViewer.Tests\SpecViewer.Tests.csproj）"));

    // 第 18 章 --------------------------------------------------------------------
    private static void Scripts(TrackBuilder t) => t.Chapter("補助スクリプトを用意して配布する", c => c
        .Step("データベースを 1 回で作る setup-database.ps1 を書く",
            "第 5 章の 2 本の SQL を、新しい PC でも 1 回のコマンドで流せるようにする。",
            s =>
            {
                s.Op("build フォルダーに setup-database.ps1 を作り、次の内容を書く");
                s.BigEditor(@"build\setup-database.ps1");
                s.BigCode(1,
                    "# MyApp のデータベースを作る (何度実行してもよい)",
                    "param([string]$Server = '.\\SQLEXPRESS')",
                    "$ErrorActionPreference = 'Stop'",
                    "$db = Join-Path $PSScriptRoot '..\\db'",
                    "",
                    "foreach ($file in '01_schema.sql', '02_seed_master.sql') {",
                    "    Write-Host \"実行: $file\"",
                    "    sqlcmd -S $Server -E -b -i (Join-Path $db $file)",
                    "    if ($LASTEXITCODE -ne 0) { throw \"$file で失敗しました\" }",
                    "}",
                    "Write-Host 'データベースの準備ができました。'");

                s.Op("ファイルの番号順（01 → 02）に流し、失敗したらそこで止める");
                s.MarkBig(6, 4, "順番に流す・失敗で止める", below: true);
                s.Side(40, 100, "$PSScriptRoot", "スクリプトがある場所。どこから実行しても db フォルダーが見つかる");

                s.Op("ターミナルで実行して確かめる");
                s.Terminal(20, 330, 620, 190);
                s.Term(26, 360, 608, 150,
                    @"> powershell -ExecutionPolicy Bypass -File build\setup-database.ps1",
                    "実行: 01_schema.sql",
                    "実行: 02_seed_master.sql",
                    "+データベースの準備ができました。");
                s.Side(160, 100, "-ExecutionPolicy Bypass", "このスクリプトだけ実行を許す（PC 全体の設定は変えない）", Tone.Orange);
            })
        .Ok("新しい PC でも 1 コマンドでデータベースができる")
        .Pit("sqlcmd が見つからないときは SQL Server のコマンド ライン ユーティリティを入れる")
        .Ref(@"source-tutorial-generator\build\setup-database.ps1")

        .Step("発行（publish）して配る EXE を作る",
            "Visual Studio が無い PC でも動くよう、実行に要るものを 1 つのフォルダーにまとめる。",
            s =>
            {
                s.Op("ターミナルで dotnet publish を Release 構成で実行する");
                s.TermBlock(30, 30, 900, 150,
                    @"> dotnet publish src\MyApp.App -c Release -o publish",
                    "  MyApp.Core -> …\\bin\\Release\\net10.0\\MyApp.Core.dll",
                    "  MyApp.App -> …\\bin\\Release\\net10.0-windows\\MyApp.App.dll",
                    @"+  MyApp.App -> C:\…\Desktop\Calude\MyApp\publish\");

                s.Op("publish フォルダーに EXE・DLL・設定がそろったことを確かめる");
                s.Explorer(30, 200, 600, 200, @"Desktop\Calude\MyApp\publish");
                s.File(60, 250, "MyApp.App.exe", FileKind.Exe);
                s.File(170, 250, "MyApp.App.dll", FileKind.Dll);
                s.File(280, 250, "MyApp.Core.dll", FileKind.Dll);
                s.File(390, 250, "Microsoft.Data.SqlClient.dll", FileKind.Dll);
                s.File(500, 250, "appsettings.json", FileKind.Json);

                s.Op("相手の PC に .NET 10 デスクトップ ランタイムが無いなら、--self-contained で .NET ごと入れる");
                s.Box(645, 200, 295, 90, "--self-contained true -r win-x64", Tone.Orange, "フォルダーは大きくなるが、.NET を入れていない PC でも動く");

                s.Op("Release は Debug より速く小さい。配るのは必ず Release");
                s.Box(645, 310, 295, 90, "-c Release", Tone.Blue, "最適化あり・デバッグ用の情報を減らす");
                s.Stamp(480, 460, "配布物ができた");
            })
        .Ok(@"publish\MyApp.App.exe をダブルクリックして起動できる")
        .Pit("publish フォルダーは Git に入れない（.gitignore に publish/ を足しておく）")
        .Ref(@"expense-build-quest\起動.cmd（dist が無ければ dotnet publish してから起動）")

        .Step("起動用の .cmd とデスクトップのショートカットを作る",
            "利用者がダブルクリック 1 回で起動できるようにする。初回は自動で発行まで行う。",
            s =>
            {
                s.Op("ソリューション直下に 起動.cmd を作る（publish が無ければ作ってから起動）");
                s.BigEditor("起動.cmd");
                s.BigCode(1,
                    "@echo off",
                    "rem MyApp を起動する。publish が無ければ発行してから起動する。",
                    "chcp 65001 >nul",
                    "pushd \"%~dp0\"",
                    "if not exist \"publish\\MyApp.App.exe\" (",
                    "  dotnet publish src\\MyApp.App -c Release -o publish -nologo || pause",
                    ")",
                    "start \"\" \"publish\\MyApp.App.exe\"",
                    "popd");
                s.MarkBig(5, 3, "初回だけ発行");

                s.Op("build\\create-shortcut.ps1 で、デスクトップにショートカットを作る");
                s.BigCode(11,
                    "# デスクトップに「MyApp」のショートカットを作る",
                    "$shell = New-Object -ComObject WScript.Shell",
                    "$desk = [Environment]::GetFolderPath('Desktop')",
                    "$lnk = $shell.CreateShortcut((Join-Path $desk 'MyApp.lnk'))",
                    "$lnk.TargetPath = (Resolve-Path \"$PSScriptRoot\\..\\起動.cmd\").Path",
                    "$lnk.IconLocation = (Resolve-Path \"$PSScriptRoot\\..\\src\\MyApp.App\\app.ico\").Path",
                    "$lnk.WindowStyle = 7  # 最小化で開く (黒い窓を目立たせない)",
                    "$lnk.Save()");

                s.Op("スクリプトを実行し、デスクトップにアイコンができたことを確かめる");
                s.Side(60, 120, "デスクトップ", "", Tone.Gray);
                s.File(770, 110, "MyApp", FileKind.Exe);

                s.Op("アイコン（app.ico）は .csproj の ApplicationIcon でも EXE に埋め込める");
                s.Side(200, 90, "<ApplicationIcon>", "app.ico</ApplicationIcon> を .csproj に書く");
                s.Stamp(790, 400, "ダブルクリックで起動");
            })
        .Ok("デスクトップの MyApp から起動できる")
        .Pit(".cmd を UTF-8 で保存するときは chcp 65001 を先頭近くに書かないと、日本語のパスやメッセージが文字化けする")
        .Ref(@"source-tutorial-generator\build\create-shortcut.ps1 / entra-ad-spec-viewer\起動.cmd")

        .Step("画面のスクリーンショットを撮って残す",
            "完成した画面を画像で残し、README や手順書に貼る。手で撮らず、スクリプトで毎回同じ画面を撮る。",
            s =>
            {
                s.Op("build\\capture-screens.ps1 を用意する（アプリを起動し、タブを順に切り替えて撮る）");
                s.BigEditor(@"build\capture-screens.ps1");
                s.BigCode(1,
                    "# 各タブの画面を build\\screenshots に保存する",
                    "Add-Type -AssemblyName System.Windows.Forms, System.Drawing",
                    "$out = Join-Path $PSScriptRoot 'screenshots'",
                    "New-Item -ItemType Directory -Force $out | Out-Null",
                    "$p = Start-Process (Join-Path $PSScriptRoot '..\\publish\\MyApp.App.exe') -PassThru",
                    "Start-Sleep -Seconds 3",
                    "# … 窓の位置を取り、タブごとに CopyFromScreen で PNG に保存 …");

                s.Op("アプリ自身に「撮影モード」（--shots）を持たせる方法もある（画面を描いて直接 PNG にする）");
                s.Side(40, 110, "--shots モード", "expense-build-quest は BuildQuest.exe --shots で全 71 画面を自動撮影している");

                s.Op("実行すると build\\screenshots にタブごとの画像ができる");
                s.Explorer(30, 230, 600, 200, @"build\screenshots");
                s.File(60, 280, "01_① ソース登録.png", FileKind.Png);
                s.File(190, 280, "02_② ソース閲覧.png", FileKind.Png);
                s.Stamp(500, 470, "画面を記録");
            })
        .Ok(@"build\screenshots にタブの数だけ PNG がある")
        .Pit("画面の倍率（125% など）が違う PC では、撮る位置がずれる。窓の位置はスクリプトで取り直す")
        .Ref(@"source-tutorial-generator\build\capture-screens.ps1 / expense-build-quest（--shots）"));

    // 第 19 章 --------------------------------------------------------------------
    private static void Docs(TrackBuilder t) => t.Chapter("文書を書いて仕上げる", c => c
        .Step("README.md を書く",
            "初めて見た人が「何のアプリか・どう動かすか・どう作られているか」を 1 枚で分かるようにする。",
            s =>
            {
                s.Op("ソリューション直下に README.md を作り、1 行目に名前と一言の説明を書く");
                s.BigEditor("README.md");
                s.BigCode(1,
                    "# MyApp",
                    "",
                    "フォルダーのソースを読み込んで登録し、一覧を Markdown で書き出す Windows フォーム アプリです。",
                    "",
                    "- C# / .NET 10 / Windows フォーム",
                    "- SQL Server 2022 Express（MyAppDb）",
                    "- テスト 3 件（dotnet test）");

                s.Op("「はじめかた」に、データベースの準備と起動のコマンドを書く");
                s.BigCode(8,
                    "",
                    "## はじめかた",
                    "",
                    "    powershell -ExecutionPolicy Bypass -File build\\setup-database.ps1",
                    "    起動.cmd");

                s.Op("「画面」に、タブごとの役割の表とスクリーンショットを載せる");
                s.BigCode(13,
                    "",
                    "## 画面",
                    "",
                    "| タブ | 内容 |",
                    "| --- | --- |",
                    "| ① ソース登録 | フォルダーを読み込んで登録 |",
                    "| ② ソース閲覧 | 登録したファイルの一覧 |");

                s.Op("「構成」に、フォルダーの木と各プロジェクトの役割を書く");
                s.Side(40, 200, "README の章立て", "1. 概要（何のアプリか）\n2. はじめかた\n3. 画面\n4. 構成\n5. ビルドとテスト\n6. 制限事項");
                s.Stamp(790, 320, "README 完成");
            })
        .Ok("README だけを読んで、別の人が起動まで進められる")
        .Pit("README に書いたコマンドは、実際にコピーして動くかを必ず試す")
        .Ref(@"source-tutorial-generator\README.md / entra-ad-spec-viewer\README.md / expense-build-quest\README.md")

        .Step("利用手順書と設計書を書く（docs）",
            "使う人向けの「利用手順書」と、作り直す・直す人向けの「設計書」を分けて書く。",
            s =>
            {
                s.Op("docs\\利用手順書.md を書く：タブの順に、押すボタンと結果を画像付きで書く");
                s.Win(30, 30, 430, 470, @"docs\利用手順書.md", WinKind.Document);
                s.Bullets(46, 66, 400, 420,
                    "■ 利用手順書（使う人向け）",
                    "1. 起動のしかた",
                    "2. ① ソース登録",
                    "  フォルダーを選ぶ →［登録］",
                    "3. ② ソース閲覧",
                    "4. 書き出し",
                    "5. うまくいかないとき",
                    "  つながらない／見つからない",
                    "6. データの消し方");

                s.Op("docs\\設計書.md を書く：層の構成・テーブル定義・クラスの一覧・処理の流れ");
                s.Win(490, 30, 440, 470, @"docs\設計書.md", WinKind.Document);
                s.Bullets(506, 66, 410, 420,
                    "■ 設計書（作る・直す人向け）",
                    "1. 全体構成（App / Core / DB）",
                    "2. プロジェクトと参照",
                    "3. テーブル定義",
                    "  Project・SourceFile・Setting",
                    "4. クラスの一覧と役割",
                    "5. 処理の流れ（登録ボタン）",
                    "6. 設定ファイル",
                    "7. テストの方針");

                s.Op("2 つに同じことを書かない（使い方は利用手順書、作りは設計書）");
                s.Arrow(462, 260, 488, 260, null, Tone.Orange);
                s.Stamp(480, 470, "役割で分ける");
            })
        .Ok("docs に 利用手順書.md と 設計書.md がある")
        .Pit("設計書をコードの丸写しにすると、コードを直すたびにずれる。「なぜそうしたか」を中心に書く")
        .Ref(@"source-tutorial-generator\docs\利用手順書.md・設計書.md")

        .Step("最終確認をしてコミットする",
            "新しい PC で最初から動かすつもりで一通り確かめ、すべてを Git に記録して完成とする。",
            s =>
            {
                s.Op("チェック表を上から順に確かめる");
                s.Win(30, 30, 520, 470, "最終確認", WinKind.Dialog);
                s.CheckBox(60, 80, "ソリューションのクリーン → ビルドが成功する");
                s.CheckBox(60, 120, "dotnet test がすべて合格");
                s.CheckBox(60, 160, "setup-database.ps1 で DB ができる");
                s.CheckBox(60, 200, "起動.cmd で起動できる");
                s.CheckBox(60, 240, "README のコマンドがそのまま動く");
                s.CheckBox(60, 280, "スクリーンショットが最新");
                s.CheckBox(60, 320, "bin・obj・publish が Git に入っていない");

                s.Op("［Git の変更］でコミット メッセージを書き、［すべてコミット］を押す");
                s.Win(580, 30, 350, 300, "Git の変更 - MyApp", WinKind.Pane);
                s.Field(590, 80, 330, "メッセージ", "MyApp 1.0 を完成");
                s.Button(590, 120, 330, "すべてコミット", true);
                s.Click(755, 135);

                s.Op("コマンドなら git add → git commit。区切りとしてタグ v1.0.0 を付けておく");
                s.TermBlock(580, 350, 350, 160,
                    "> git add -A",
                    "> git commit -m \"MyApp 1.0 を完成\"",
                    "> git tag v1.0.0");
                s.Stamp(300, 420, "開発完了");
            })
        .Ok("git log に完成のコミットとタグがある")
        .Pit("コミットの前に git status を見て、思わぬファイル（パスワード入りの設定など）が入っていないか確かめる")
        .Ref("参考 3 本とも、README・docs・screenshots・テストまでそろえて完成としている"));
}
