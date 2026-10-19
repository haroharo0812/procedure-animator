using StepAnimator.Core.Model;

namespace StepAnimator.Core.Content;

/// <summary>
/// 開発手順。参考の 3 本 (source-tutorial-generator・expense-build-quest・entra-ad-spec-viewer) に共通する
/// 「C# / .NET 10 の Windows フォーム アプリを、App・Core・Tests の 3 プロジェクトで作る」流れを、
/// 要件の整理から配布・文書化まで省かずに並べる。題材の名前は MyApp。
/// </summary>
public static partial class DevTrack
{
    public static Track Build()
    {
        var t = new TrackBuilder("dev", "開発手順",
            "C# / .NET 10 の Windows フォーム アプリ（App・Core・Tests の 3 プロジェクト＋SQL Server）を、要件の整理から配布・文書化まで作る流れ");
        Plan(t);
        Environment(t);
        Solution(t);
        Folders(t);
        Database(t);
        Settings(t);
        Models(t);
        DataAccess(t);
        Repositories(t);
        Services(t);
        UiParts(t);
        Forms(t);
        Startup(t);
        Tests(t);
        BuildChapter(t);
        Run(t);
        RunTests(t);
        Scripts(t);
        Docs(t);
        return t.Build();
    }

    // 第 1 章 ---------------------------------------------------------------------
    private static void Plan(TrackBuilder t) => t.Chapter("作るものを決める", c => c
        .Step("目的と機能を書き出す",
            "何のためのプログラムで、誰が、何を入れて何を得るのかを 1 枚のメモにまとめる。以降の判断はすべてこのメモに戻って決める。",
            s =>
            {
                s.Op("メモ帳（または VS Code）で「要件メモ.md」を新しく作る");
                s.Win(30, 24, 570, 492, "要件メモ.md - メモ帳", WinKind.Document);
                s.File(700, 60, "要件メモ.md", FileKind.Md);
                s.Text(650, 128, "まず 1 枚のメモに書く", 14, Tone.Gray);

                s.Op("目的を 1〜2 文で書く");
                s.Text(50, 58, "■ 目的", 16, Tone.Blue, true);
                s.Lines(50, 84, 540, 50, LinesStyle.Plain, 14,
                    "フォルダーのソースコードを読み込み、",
                    "そのプログラムを作り直すための手順書を自動で出す");

                s.Op("使う人と、使う場面を書く");
                s.Text(50, 136, "■ 使う人と場面", 16, Tone.Blue, true);
                s.Bullets(50, 160, 540, 52,
                    "C# を学び始めた人が、実物のアプリを手で作り直すとき",
                    "既存ツールの作り方を、後任へ引き継ぐとき");

                s.Op("入力（何を読むか）と出力（何を出すか）を書く");
                s.Text(50, 214, "■ 入力と出力", 16, Tone.Blue, true);
                s.Bullets(50, 238, 540, 52,
                    "入力：ソースのフォルダー（.cs / .csproj / .sql など）",
                    "出力：手順書（Markdown / HTML / テキスト）");
                s.Box(640, 200, 160, 60, "入力", Tone.Orange, "ソースのフォルダー");
                s.Arrow(720, 262, 720, 298);
                s.Box(640, 300, 160, 60, "MyApp", Tone.Purple, "読んで組み立てる");
                s.Arrow(720, 362, 720, 398);
                s.Box(640, 400, 160, 60, "出力", Tone.Green, "手順書（3 形式）");

                s.Op("機能を箇条書きにし、［必須］と［あれば良い］の印を付ける");
                s.Text(50, 292, "■ 機能（優先度つき）", 16, Tone.Blue, true);
                s.Bullets(50, 316, 540, 100,
                    "［必須］フォルダーを読み込んでデータベースへ登録する",
                    "［必須］作る順番を決めて手順書を組み立てる",
                    "［必須］Markdown / HTML / テキストで書き出す",
                    "［あれば良い］親フォルダーの下をまとめて登録する");

                s.Op("やらないこと（範囲外）も書いておく");
                s.Text(50, 418, "■ やらないこと", 16, Tone.Blue, true);
                s.Bullets(50, 442, 540, 52,
                    "ソースの自動修正・ビルドの代行はしない",
                    "インターネットへは、明示したとき以外つながない");
                s.Stamp(840, 130, "6 項目そろった");
            })
        .Ok("目的・使う人・入力・出力・機能・やらないことの 6 項目がメモにそろっている")
        .Ok("機能に［必須］［あれば良い］の印が付いている")
        .Pit("機能から書き始めると目的がぶれ、あとで「これは要るのか」が判断できなくなる。必ず目的から書く")
        .Pit("「やらないこと」を書かないと、作業の途中で範囲がどんどん広がる")
        .Ref(@"source-tutorial-generator\README.md（「何が出てくるか」「読み込めるソース」）")
        .Ref(@"entra-ad-spec-viewer\README.md の 7. 制限事項（やらないことの書き方）")

        .Step("画面の並びと、保存するデータを決める",
            "作業の流れの順にタブ（①②③…）を並べ、保存するデータをテーブルの形で洗い出す。流れの順に並べると、使う人が迷わない。",
            s =>
            {
                s.Op("利用者の作業の流れを、左から順に書き出す");
                s.Box(40, 40, 160, 50, "取り込む", Tone.Blue);
                s.Arrow(202, 65, 238, 65);
                s.Box(240, 40, 160, 50, "確かめる", Tone.Blue);
                s.Arrow(402, 65, 438, 65);
                s.Box(440, 40, 160, 50, "作る", Tone.Blue);
                s.Arrow(602, 65, 638, 65);
                s.Box(640, 40, 160, 50, "書き出す", Tone.Blue);

                s.Op("流れの 1 段階を 1 タブにし、①②③④ と番号を付ける");
                s.Win(40, 110, 760, 200, "MyApp", WinKind.Viewer);
                s.Box(50, 142, 150, 30, "① ソース登録", Tone.Purple);
                s.Box(204, 142, 150, 30, "② ソース閲覧", Tone.Gray);
                s.Box(358, 142, 150, 30, "③ 手順書を作る", Tone.Gray);
                s.Box(512, 142, 150, 30, "④ 書き出し", Tone.Gray);
                s.Arrow(125, 92, 125, 140, null, Tone.Blue);
                s.Arrow(320, 92, 280, 140, null, Tone.Blue);
                s.Arrow(520, 92, 433, 140, null, Tone.Blue);
                s.Arrow(720, 92, 587, 140, null, Tone.Blue);

                s.Op("各タブの一番下に「次にやること」の帯を置くと決める");
                s.Box(50, 262, 740, 38, "次にやること：［② ソース閲覧へ進む］", Tone.Orange);
                s.Mark(46, 258, 748, 46, "迷ったら帯の青いボタン");

                s.Op("保存するデータを洗い出し、テーブルの形にする（1 行 = 1 件）");
                s.Table(40, 330, 560, [1.2f, 1.6f, 2.6f], ["テーブル", "1 行の意味", "主な列"],
                    ["Project", "登録したソース 1 件", "Id, Name, RootPath, RegisteredAt"],
                    ["SourceFile", "その中のファイル 1 つ", "Id, ProjectId, Path, Lines"],
                    ["Tutorial", "作った手順書 1 冊", "Id, ProjectId, CreatedAt, Body"]);

                s.Op("データベースを使うかを決める（ファイルを読むだけで済むなら使わない）");
                s.Box(630, 330, 300, 60, "SQL Server を使う", Tone.Blue, "登録・履歴が要る（source-tutorial-generator）");
                s.Box(630, 410, 300, 60, "HTML を直接読む", Tone.Green, "読むだけ（entra-ad-spec-viewer）");
            })
        .Ok("タブが作業の順に ①②③④ と並んでいる")
        .Ok("保存するデータが「1 行 = 何か」の言葉で説明できる")
        .Pit("タブを機能の種類で分けると、どの順に押せばよいかが分からなくなる")
        .Pit("あとからテーブルを増やすと、既存のデータの移し替えが要る。最初に洗い出しておく")
        .Ref(@"source-tutorial-generator の ①〜⑦ タブと「次にやること」の帯")
        .Ref(@"entra-ad-spec-viewer はデータベースを使わず HTML を直接読む例")

        .Step("層の分け方と、作る順番を決める",
            "画面（App）・処理（Core）・データ（SQL Server）の 3 層に分け、使われる側から使う側へ向かって作る順番を決める。",
            s =>
            {
                s.Op("画面を受け持つ MyApp.App（Windows フォーム）を一番上に置く");
                s.Box(60, 50, 300, 64, "MyApp.App", Tone.Purple, "画面・操作（WinForms）");

                s.Op("処理を受け持つ MyApp.Core（クラス ライブラリ）を置く。Core は画面を知らない");
                s.Box(60, 200, 300, 64, "MyApp.Core", Tone.Blue, "読み込み・計算・書き出し");
                s.Arrow(210, 116, 210, 198, "参照する");

                s.Op("データを保存する SQL Server Express を一番下に置く");
                s.Box(60, 350, 300, 64, "SQL Server Express", Tone.Orange, "テーブル・マスタ");
                s.Arrow(210, 266, 210, 348, "接続する");

                s.Op("テスト用の MyApp.Tests は、画面を通さず Core を直接たたく");
                s.Box(400, 200, 180, 64, "MyApp.Tests", Tone.Green, "xUnit");
                s.Arrow(398, 232, 362, 232, "参照");

                s.Op("作る順番を決める：使われる側（下）から、使う側（上）へ");
                s.Text(620, 40, "作る順番", 16, Tone.Blue, true);
                s.Bullets(620, 68, 320, 260,
                    "1. 設定ファイル",
                    "2. データベース",
                    "3. データの形（モデル）",
                    "4. データベース接続",
                    "5. データの出し入れ（リポジトリ）",
                    "6. 処理の流れ（サービス）",
                    "7. 画面の部品・土台",
                    "8. 画面（フォーム）",
                    "9. 起動処理",
                    "10. 単体テスト");

                s.Op("この順なら、書いた時点で呼び出す相手がもうあるので、ビルドが通り続けることを確かめる");
                s.Arrow(600, 320, 600, 80, "下から上へ", Tone.Green);
                s.Stamp(780, 400, "毎回ビルドが通る");
            })
        .Ok("App → Core → SQL Server と、Tests → Core の矢印が描ける")
        .Ok("作る順番 10 段階が決まっている")
        .Pit("画面のコードに SQL を直接書くと、テストができず、画面を作り直すときに全部書き直しになる")
        .Pit("Core から App を参照すると循環参照になり、ビルドできない")
        .Ref(@"source-tutorial-generator\samples\サンプル_SourceTutorialGenerator.md 手順 1「作る順番の考え方」")
        .Ref(@"expense-build-quest（Core は UI に依存しない、App は WinForms）"));

    // 第 2 章 ---------------------------------------------------------------------
    private static void Environment(TrackBuilder t) => t.Chapter("開発環境を用意する", c => c
        .Step("Visual Studio Community をインストールする",
            "C# のコードを書き、ビルドし、実行・デバッグする統合開発環境（IDE）を入れる。",
            s =>
            {
                s.Op("ブラウザーで visualstudio.microsoft.com のダウンロード ページを開き、Community の［無料ダウンロード］を押す");
                s.Browser(30, 24, 600, 260, "visualstudio.microsoft.com/ja/downloads/");
                s.Text(56, 96, "Visual Studio Community", 20, Tone.Purple, true);
                s.Text(56, 130, "学習・個人開発向けの無料版", 14, Tone.Gray);
                s.Button(56, 170, 160, "無料ダウンロード", true);
                s.Click(136, 185);
                s.File(680, 70, "VisualStudioSetup.exe", FileKind.Exe);

                s.Op("ダウンロードした VisualStudioSetup.exe をダブルクリックして起動する");
                s.Click(700, 90, "ダブルクリック");

                s.Op("［ワークロード］タブで［.NET デスクトップ開発］にチェックを入れる");
                s.Win(120, 150, 720, 370, "Visual Studio Installer - Community をインストールしています", WinKind.Installer);
                s.Text(140, 186, "ワークロード", 15, Tone.Purple, true);
                s.CheckBox(150, 226, "ASP.NET と Web 開発", false);
                s.CheckBox(150, 262, "Azure の開発", false);
                s.CheckBox(150, 298, ".NET デスクトップ開発", true);
                s.Mark(140, 290, 300, 32, "これに必ずチェック");
                s.Click(158, 306);
                s.CheckBox(150, 334, "データの保存と処理", false);
                s.Text(480, 226, "右側の［インストールの詳細］に\n.NET 10 SDK が含まれていることを確かめる", 13, Tone.Gray);

                s.Op("右下の［インストール］を押し、終わるまで待つ（回線により 10〜30 分）");
                s.Button(700, 470, 120, "インストール", true);
                s.Click(760, 485);
                s.Bar(150, 410, 520, "ダウンロードとインストール");

                s.Op("完了したら Visual Studio を起動し、サインイン（省略可）と配色を選ぶ");
                s.Stamp(480, 300, "インストール完了");
            })
        .Ok("スタート メニューに「Visual Studio」が出る")
        .Ok("Visual Studio Installer の［変更］で .NET デスクトップ開発にチェックが付いている")
        .Pit("ワークロードを選ばずに入れると、Windows フォーム アプリのテンプレートが出てこない。あとから Installer の［変更］で追加できる")
        .Pit("ディスクの空きが足りないと途中で止まる。20 GB 以上空けておく")
        .Ref(@"サンプル_SourceTutorialGenerator.md 第 2 章「開発環境を用意する」")

        .Step(".NET SDK が入っているかを確かめる",
            "Visual Studio と一緒に入った .NET 10 SDK を、ターミナルのコマンドで確認する。以降の dotnet コマンドはすべてこれを使う。",
            s =>
            {
                s.Op("スタート メニューから［ターミナル］（Windows PowerShell）を開く");
                s.Terminal(60, 40, 840, 300);

                s.Op("dotnet --list-sdks と入力して Enter を押す");
                s.Term(66, 70, 828, 260,
                    "> dotnet --list-sdks",
                    @"10.0.303 [C:\Program Files\dotnet\sdk]",
                    @"*10.0.402 [C:\Program Files\dotnet\sdk]");

                s.Op("10.0 で始まる行があることを確かめる");
                s.Mark(66, 92, 400, 50, "10.0.x があれば OK");
                s.Stamp(700, 120, "SDK あり");

                s.Op("念のため dotnet --info でランタイム（Microsoft.WindowsDesktop.App）も確かめる");
                s.Term(66, 160, 828, 170,
                    "> dotnet --info",
                    ".NET runtimes installed:",
                    "  Microsoft.NETCore.App 10.0.x",
                    "*  Microsoft.WindowsDesktop.App 10.0.x");

                s.Op("見つからないときは、dotnet.microsoft.com から .NET 10 SDK を入れてターミナルを開き直す");
                s.Box(60, 380, 840, 70, "「'dotnet' は認識されていません」と出たら", Tone.Orange, "SDK を入れたあと、ターミナルを閉じて開き直す（PATH が新しくなる）");
            })
        .Ok("dotnet --list-sdks に 10.0.x が出る")
        .Ok("Microsoft.WindowsDesktop.App 10.0.x がある（Windows フォームの実行に要る）")
        .Pit("Visual Studio を起動したままインストールすると PATH が反映されないことがある。ターミナルと Visual Studio を開き直す")
        .Ref(@"このアプリ自身も .NET 10 SDK でビルドしている")

        .Step("SQL Server Express と SSMS を入れる",
            "データを保存する SQL Server（無料の Express 版）と、中身を見たりスクリプトを実行したりする SSMS を入れる。",
            s =>
            {
                s.Op("SQL Server 2022 Express のインストーラーを起動し、インストールの種類で［基本］を選ぶ");
                var w1 = s.Win(40, 30, 600, 300, "SQL Server 2022 Express Edition", WinKind.Installer);
                var b1 = s.Box(60, 80, 170, 140, "基本", Tone.Purple, "既定の構成ですぐ入れる");
                var b2 = s.Box(245, 80, 170, 140, "カスタム", Tone.Gray, "機能を選んで入れる");
                var b3 = s.Box(430, 80, 190, 140, "メディアの\nダウンロード", Tone.Gray);
                s.Click(145, 150);

                s.Op("ライセンス条項に［同意する］、インストール先を確かめて［インストール］を押す");
                var bar = s.Bar(60, 260, 560, "SQL Server のインストール");

                s.Op("完了画面のインスタンス名（SQLEXPRESS）と接続文字列を控える");
                s.Close(b1, b2, b3, bar);
                var tb = s.Table(60, 80, 560, [1.2f, 3f], ["項目", "値"],
                    ["インスタンス名", "+SQLEXPRESS"],
                    ["接続文字列", @"Server=localhost\SQLEXPRESS;Database=master;"],
                    ["SQL 管理者", "（いまの Windows ユーザー）"]);
                s.Mark(56, 100, 568, 30, "メモしておく");

                s.Op("同じ画面の［SSMS のインストール］から SQL Server Management Studio を入れて起動する");
                s.Close(w1, tb);
                s.Win(40, 30, 880, 490, "Microsoft SQL Server Management Studio", WinKind.Ssms);

                s.Op(@"［サーバーへの接続］で サーバー名 .\SQLEXPRESS、認証は［Windows 認証］にして［接続］を押す");
                var d = s.Dialog("サーバーへの接続", 220, 120, 520, 330);
                var f1 = s.Field(240, 190, 480, "サーバー名", @".\SQLEXPRESS");
                var f2 = s.Field(240, 250, 480, "認証", "Windows 認証");
                var c1 = s.CheckBox(240, 300, "サーバー証明書を信頼する", true);
                var n = s.PressDialogButton("接続", 610, 400);

                s.Op("左のオブジェクト エクスプローラーにサーバーが出れば成功");
                s.Close(d, f1, f2, c1, n);
                s.Win(48, 92, 300, 420, "オブジェクト エクスプローラー", WinKind.Pane);
                s.Tree(54, 118, 290, 200,
                    @"*HOSTNAME\SQLEXPRESS",
                    "  データベース/",
                    "    システム データベース/",
                    "  セキュリティ/",
                    "  管理/");
                s.Stamp(620, 260, "接続できた");
            })
        .Ok(@"SSMS で .\SQLEXPRESS に接続できる")
        .Ok("インスタンス名と接続文字列を控えてある")
        .Pit("「証明書チェーンは信頼されていない機関から…」で接続できないときは［サーバー証明書を信頼する］にチェック（自分の PC で開発する場合）")
        .Pit("インスタンス名を変えて入れた場合は、以降の .\\SQLEXPRESS をすべてその名前に読み替える")
        .Ref(@"source-tutorial-generator\build\setup-database.ps1（SQL Server 2022 Express の SourceTutorDb を作る）"));

    // 第 3 章 ---------------------------------------------------------------------
    private static readonly string[] Tree0 = ["ソリューション 'MyApp' (0 プロジェクト)"];

    private static readonly string[] Tree1 =
    [
        "ソリューション 'MyApp' (1 プロジェクト)",
        "  src/",
        "*    MyApp.Core",
        "      依存関係",
        "      Class1.cs",
    ];

    private static readonly string[] Tree2 =
    [
        "ソリューション 'MyApp' (2 プロジェクト)",
        "  src/",
        "*    MyApp.App",
        "      依存関係",
        "      Form1.cs",
        "      Program.cs",
        "    MyApp.Core",
        "      依存関係",
        "      Class1.cs",
    ];

    private static readonly string[] Tree3 =
    [
        "ソリューション 'MyApp' (3 プロジェクト)",
        "  src/",
        "    MyApp.App",
        "    MyApp.Core",
        "  tests/",
        "*    MyApp.Tests",
        "      依存関係",
        "      UnitTest1.cs",
    ];

    private static void Solution(TrackBuilder t) => t.Chapter("ソリューションとプロジェクトを作る", c => c
        .Step("空のソリューションを作る",
            "3 つのプロジェクトをまとめて入れる「ソリューション」（MyApp.slnx）を先に作る。",
            s =>
            {
                s.Op("Visual Studio を起動し、スタート画面で［新しいプロジェクトの作成］を押す");
                var start = s.Win(60, 40, 840, 460, "Visual Studio 2026", WinKind.Dialog);
                var t1 = s.Text(90, 90, "最近開いた項目", 16, Tone.Neutral, true);
                var t2 = s.Text(560, 90, "開始する", 16, Tone.Neutral, true);
                var b1 = s.Box(560, 130, 300, 52, "リポジトリのクローン", Tone.Gray);
                var b2 = s.Box(560, 192, 300, 52, "プロジェクトまたはソリューションを開く", Tone.Gray);
                var b3 = s.Box(560, 254, 300, 52, "ローカル フォルダーを開く", Tone.Gray);
                var b4 = s.Box(560, 316, 300, 52, "新しいプロジェクトの作成", Tone.Purple);
                s.Click(710, 342);

                s.Op("検索欄に「空のソリューション」と入力し、［空のソリューション］を選んで［次へ］を押す");
                s.Close(start, t1, t2, b1, b2, b3, b4);
                var d1 = s.Dialog("新しいプロジェクトの作成");
                var f1 = s.Field(Scenes.DlgX + 20, Scenes.DlgY + 60, 340, "テンプレートの検索", "空のソリューション");
                var l1 = s.Box(Scenes.DlgX + 20, Scenes.DlgY + 110, 520, 64, "空のソリューション", Tone.Blue, "プロジェクトを含まない空のソリューションを作成します");
                s.Click(Scenes.DlgX + 200, Scenes.DlgY + 140);
                var n1 = s.PressDialogButton("次へ");

                s.Op(@"ソリューション名に MyApp、場所に C:\Users\…\Desktop\Calude を入力する");
                s.Close(d1, f1, l1, n1);
                var d2 = s.Dialog("新しいプロジェクトを構成します");
                var f2 = s.Field(Scenes.DlgX + 20, Scenes.DlgY + 100, 520, "ソリューション名", "MyApp");
                var f3 = s.Field(Scenes.DlgX + 20, Scenes.DlgY + 160, 520, "場所", @"C:\Users\…\Desktop\Calude\");
                var t3 = s.Text(Scenes.DlgX + 20, Scenes.DlgY + 210, @"→ C:\Users\…\Desktop\Calude\MyApp\ に作られる", 13, Tone.Gray);

                s.Op("［作成］を押す");
                var n2 = s.PressDialogButton("作成");

                s.Op("ソリューション エクスプローラーに「ソリューション 'MyApp' (0 プロジェクト)」が出たことを確かめる");
                s.Close(d2, f2, f3, t3, n2);
                s.Vs();
                s.SolutionPane();
                s.SolutionTree(Tree0);
                s.Explorer(60, 120, 420, 200, @"Desktop\Calude\MyApp");
                s.File(90, 170, "MyApp.slnx", FileKind.Sln);
                s.Stamp(560, 400, "ソリューション完成");
            })
        .Ok(@"Desktop\Calude\MyApp\MyApp.slnx ができている")
        .Ok("ソリューション エクスプローラーに「ソリューション 'MyApp' (0 プロジェクト)」と出ている")
        .Pit("［場所］を確かめずに作ると、思わぬフォルダーに作られて見失う。作成前に必ず［場所］を読む")
        .Pit(".slnx は新しい形式のソリューション ファイル。古い Visual Studio では .sln になるが、手順は同じ")
        .Ref(@"entra-ad-spec-viewer\SpecViewer.slnx / expense-build-quest\BuildQuest.slnx")

        .Step("MyApp.Core（クラス ライブラリ）を追加する",
            "画面を持たない処理の本体を入れるプロジェクトを作る。先に Core を作ると、App と Tests から参照できる。",
            s => s.AddProject("クラス ライブラリ", ".NET または .NET Standard を対象とするクラス ライブラリを作成します",
                "MyApp.Core", "src", Tree0, Tree1))
        .Ok("ソリューション エクスプローラーに MyApp.Core が出ている")
        .Ok(@"src\MyApp.Core\MyApp.Core.csproj ができている")
        .Pit("「クラス ライブラリ (.NET Framework)」を選ぶと古い .NET Framework になる。説明に「.NET または .NET Standard」とあるほうを選ぶ")
        .Pit("場所を src にし忘れると、ソリューション直下にプロジェクトのフォルダーができる（動くが、参考の構成とずれる）")
        .Ref(@"source-tutorial-generator\src\SourceTutor.Core / entra-ad-spec-viewer\src\SpecViewer.Core")

        .Step("MyApp.App（Windows フォーム アプリ）を追加する",
            "画面を受け持つ、実行できるプロジェクトを作る。",
            s => s.AddProject("Windows フォーム アプリ", "Windows フォーム (WinForms) アプリケーションを作成するためのプロジェクト テンプレート",
                "MyApp.App", "src", Tree1, Tree2, "Form1.cs と Program.cs が自動で入る"))
        .Ok("MyApp.App の下に Form1.cs と Program.cs がある")
        .Ok("MyApp.App が太字（スタートアップ プロジェクト）になっていなければ、右クリック →［スタートアップ プロジェクトに設定］")
        .Pit("「Windows フォーム アプリ (.NET Framework)」と間違えやすい。.NET Framework と書いていないほうを選ぶ")
        .Ref(@"source-tutorial-generator\src\SourceTutor.App（net10.0-windows）")

        .Step("MyApp.Tests（xUnit テスト プロジェクト）を追加する",
            "Core の動きを自動で確かめるテスト用のプロジェクトを、tests フォルダーに作る。",
            s => s.AddProject("xUnit テスト プロジェクト", "Windows、Linux、macOS 上の .NET で実行できる xUnit テストを含むプロジェクト",
                "MyApp.Tests", "tests", Tree2, Tree3, "UnitTest1.cs が自動で入る"))
        .Ok(@"tests\MyApp.Tests\MyApp.Tests.csproj ができている")
        .Pit("場所を tests にする。src に入れると、配布物とテストが混ざる")
        .Ref(@"entra-ad-spec-viewer\tests\SpecViewer.Tests（xUnit 177 件）")

        .Step("プロジェクト参照を追加する（App → Core、Tests → Core）",
            "App と Tests から Core のクラスを使えるようにする。参照の向きは上から下の一方向だけ。",
            s =>
            {
                string[] tree =
                [
                    "ソリューション 'MyApp' (3 プロジェクト)",
                    "  src/",
                    "    MyApp.App",
                    "      依存関係",
                    "    MyApp.Core",
                    "  tests/",
                    "    MyApp.Tests",
                    "      依存関係",
                ];
                s.Op("MyApp.App の［依存関係］を右クリック →［プロジェクト参照の追加］を選ぶ");
                s.Vs();
                s.SolutionPane();
                var tr = s.SolutionTree(tree);
                var m = s.RightClickTree(3, 3, 0, "プロジェクト参照の追加...", "共有プロジェクト参照の追加...", "COM 参照の追加...", "NuGet パッケージの管理...");

                s.Op("参照マネージャーの［プロジェクト］で MyApp.Core にチェックを入れて［OK］を押す");
                s.Close(m);
                var d = s.Dialog("参照マネージャー - MyApp.App");
                var b = s.Box(Scenes.DlgX + 20, Scenes.DlgY + 50, 120, 36, "プロジェクト", Tone.Purple);
                var c1 = s.CheckBox(Scenes.DlgX + 170, Scenes.DlgY + 60, "MyApp.Core", true);
                var c2 = s.CheckBox(Scenes.DlgX + 170, Scenes.DlgY + 92, "MyApp.Tests", false);
                var ok = s.PressDialogButton("OK");

                s.Op("MyApp.Tests の［依存関係］でも同じ操作をして、MyApp.Core を参照する");
                s.Close(d, b, c1, c2, ok, tr);
                s.SolutionTree(
                    "ソリューション 'MyApp' (3 プロジェクト)",
                    "  src/",
                    "    MyApp.App",
                    "      依存関係",
                    "*        プロジェクト / MyApp.Core",
                    "    MyApp.Core",
                    "  tests/",
                    "    MyApp.Tests",
                    "      依存関係",
                    "*        プロジェクト / MyApp.Core");

                s.Op("参照の向きを確かめる（App → Core ← Tests。Core からは何も参照しない）");
                s.Box(140, 120, 200, 56, "MyApp.App", Tone.Purple);
                s.Box(140, 300, 200, 56, "MyApp.Core", Tone.Blue);
                s.Box(420, 300, 200, 56, "MyApp.Tests", Tone.Green);
                s.Arrow(240, 178, 240, 298, "参照");
                s.Arrow(418, 328, 342, 328, "参照");

                s.Op(@"同じことはコマンドでもできる：dotnet add src\MyApp.App reference src\MyApp.Core");
                s.TermBlock(40, 390, 640, 120,
                    @"> dotnet add src\MyApp.App reference src\MyApp.Core",
                    @"+参照 '..\MyApp.Core\MyApp.Core.csproj' がプロジェクトに追加されました。");
            })
        .Ok("App と Tests の［依存関係］→［プロジェクト］に MyApp.Core が出ている")
        .Pit("Core から App を参照してはいけない（循環参照になりビルドできない）")
        .Pit("参照を忘れると、using MyApp.Core; の行で「型または名前空間の名前が見つかりません（CS0246）」が出る")
        .Ref(@"BuildQuest.App.csproj の <ProjectReference Include=""..\BuildQuest.Core\BuildQuest.Core.csproj"" />")

        .Step("NuGet パッケージを入れる",
            "SQL Server につなぐための部品（Microsoft.Data.SqlClient）を、使う側の Core に入れる。",
            s =>
            {
                s.Op("MyApp.Core を右クリック →［NuGet パッケージの管理］を選ぶ");
                s.Vs();
                s.SolutionPane();
                s.SolutionTree(
                    "ソリューション 'MyApp' (3 プロジェクト)",
                    "  src/",
                    "    MyApp.App",
                    "    MyApp.Core",
                    "      依存関係",
                    "  tests/",
                    "    MyApp.Tests");
                var m = s.RightClickTree(3, 2, 2, "ビルド", "リビルド", "NuGet パッケージの管理...", "-", "プロパティ");

                s.Op("［参照］タブの検索欄に Microsoft.Data.SqlClient と入力する");
                s.Close(m);
                s.Editor("NuGet パッケージ マネージャー: MyApp.Core");
                s.Box(40, 100, 80, 30, "参照", Tone.Purple);
                s.Box(124, 100, 140, 30, "インストール済み", Tone.Gray);
                s.Field(280, 104, 300, "", "Microsoft.Data.SqlClient");
                s.Box(40, 150, 620, 60, "Microsoft.Data.SqlClient", Tone.Blue, "SQL Server と Azure SQL 用の .NET データ プロバイダー");

                s.Op("一覧から選び、右側で最新の安定版を選んで［インストール］を押す");
                s.Click(300, 180);
                s.Button(520, 230, 130, "インストール", true);
                s.Click(585, 245);

                s.Op("「変更のプレビュー」で［適用］を押し、終わるのを待つ");
                s.Bar(40, 290, 620, "パッケージの復元");
                s.Stamp(350, 360, "インストール完了");

                s.Op("同じことはコマンドでもできる：dotnet add src\\MyApp.Core package Microsoft.Data.SqlClient");
                s.TermBlock(40, 400, 640, 110,
                    @"> dotnet add src\MyApp.Core package Microsoft.Data.SqlClient",
                    "+info : PackageReference が追加されました。");

                s.Op("Tests には xUnit の 3 つ（xunit・xunit.runner.visualstudio・Microsoft.NET.Test.Sdk）が最初から入っていることを確かめる");
                s.Table(700, 300, 230, [1f], ["MyApp.Tests のパッケージ"],
                    ["xunit"], ["xunit.runner.visualstudio"], ["Microsoft.NET.Test.Sdk"]);
            })
        .Ok("MyApp.Core の［依存関係］→［パッケージ］に Microsoft.Data.SqlClient が出ている")
        .Pit("App に入れてしまうと Core から使えない。パッケージは「使うコードがあるプロジェクト」に入れる")
        .Pit("会社のネットワークでは nuget.org につながらないことがある。プロキシの設定を確かめる")
        .Ref(@"source-tutorial-generator（SourceTutor.Core に NuGet 1 件、Tests に 3 件）")

        .Step("自動で作られたファイルを確かめ、要らないものを消す",
            "テンプレートが作ったファイルのうち、手で書かないもの（.slnx・.csproj・obj・bin）と、使わない見本（Class1.cs など）を区別する。",
            s =>
            {
                s.Op("ソリューション エクスプローラーで MyApp.Core をダブルクリックし、MyApp.Core.csproj を開く");
                s.Vs();
                s.SolutionPane();
                s.SolutionTree(
                    "ソリューション 'MyApp' (3 プロジェクト)",
                    "  src/",
                    "    MyApp.App",
                    "      Form1.cs",
                    "      Program.cs",
                    "    MyApp.Core",
                    "      Class1.cs",
                    "  tests/",
                    "    MyApp.Tests",
                    "      UnitTest1.cs");
                var (x, y) = Scenes.TreePoint(5, 2);
                s.Click(x, y, "ダブルクリック");
                s.Editor("MyApp.Core.csproj");
                s.EditorCode(
                    "<Project Sdk=\"Microsoft.NET.Sdk\">",
                    "",
                    "  <PropertyGroup>",
                    "*    <TargetFramework>net10.0</TargetFramework>",
                    "*    <ImplicitUsings>enable</ImplicitUsings>",
                    "*    <Nullable>enable</Nullable>",
                    "  </PropertyGroup>",
                    "",
                    "  <ItemGroup>",
                    "    <PackageReference Include=\"Microsoft.Data.SqlClient\" Version=\"…\" />",
                    "  </ItemGroup>",
                    "",
                    "</Project>");
                s.Stamp(560, 120, "自動生成");

                s.Op("3 つの設定の意味を確かめる（対象の .NET・よく使う using の省略・null の警告）");
                s.Box(330, 330, 340, 100, "net10.0 = .NET 10 用", Tone.Blue, "ImplicitUsings = System などの using を自動で入れる\nNullable = null になりうる変数を警告する");

                s.Op("MyApp.App.csproj は OutputType が WinExe、UseWindowsForms が true になっていることを確かめる");
                s.Box(330, 440, 340, 60, "MyApp.App.csproj", Tone.Purple, "WinExe ／ net10.0-windows ／ UseWindowsForms");

                s.Op("見本の Class1.cs と UnitTest1.cs を右クリック →［削除］で消す（Form1.cs は第 12 章で MainForm に名前を変える）");
                s.Click(Scenes.TreePoint(6, 3).X, Scenes.TreePoint(6, 3).Y, "右クリック →［削除］");
                s.Stamp(840, 230, "削除", Tone.Red);

                s.Op(".slnx・.csproj・obj・bin は手で作らない・手で直さない（Visual Studio とビルドが作る）");
                s.Mark(Scenes.PaneX + 4, Scenes.TreeTop, Scenes.PaneW - 8, Scenes.TreeLine * 10 + 6, "手で作らない");
            })
        .Ok("Class1.cs と UnitTest1.cs が消えている")
        .Ok(".csproj の TargetFramework が net10.0（App は net10.0-windows）")
        .Pit(".csproj を手で書き換えて壊すと、プロジェクトが読み込めなくなる。直すときは Visual Studio のプロパティ画面を使う")
        .Ref(@"サンプル_SourceTutorialGenerator.md 手順 15〜18「自動生成ファイル／手で作らない」")

        .Step("Git で履歴を残せるようにする",
            "変更の履歴を残し、壊したときに戻れるようにする。ビルドの出力（bin・obj）は履歴に入れない。",
            s =>
            {
                s.Op("［Git］メニュー →［Git リポジトリの作成］を選ぶ");
                s.Vs();
                s.VsMenu("Git", 0, "Git リポジトリの作成...", "リポジトリのクローン...", "ローカル リポジトリ", "-", "設定");

                s.Op("［ローカルのみ］を選び、.gitignore のテンプレートが「既定 (VisualStudio)」になっていることを確かめて［作成］を押す");
                var d = s.Dialog("Git リポジトリの作成", 200, 90, 560, 380);
                var b = s.Box(220, 140, 160, 40, "ローカルのみ", Tone.Purple);
                var f1 = s.Field(400, 160, 340, "ローカル パス", @"C:\Users\…\Desktop\Calude\MyApp");
                var f2 = s.Field(400, 230, 340, ".gitignore テンプレート", "既定 (VisualStudio)");
                var f3 = s.Field(400, 300, 340, "ライセンス テンプレート", "なし");
                var ok = s.PressDialogButton("作成", 630, 420);

                s.Op(".gitignore に bin/ obj/ .vs/ が入っていることを確かめる");
                s.Close(d, b, f1, f2, f3, ok);
                s.Editor(".gitignore");
                s.EditorCode(
                    "## Visual Studio の一時ファイル・ビルド結果",
                    "\\*.user",
                    "\\*.suo",
                    "*.vs/",
                    "*[Bb]in/",
                    "*[Oo]bj/",
                    "## 発行物",
                    "publish/",
                    "dist/");

                s.Op(".gitattributes で改行コードをそろえる（Windows 同士でも差分が乱れないように）");
                s.CodeWindow(330, 300, 340, 120, ".gitattributes",
                    "\\* text=auto",
                    "\\*.cs text eol=crlf",
                    "\\*.png binary");

                s.Op("最初のコミットができていることを［Git の変更］で確かめる");
                s.Stamp(820, 440, "最初のコミット");
            })
        .Ok("ソリューションのフォルダーに .git・.gitignore・.gitattributes がある")
        .Ok("［Git の変更］に bin・obj が出てこない")
        .Pit("bin・obj をコミットすると、ほかの PC でビルドが壊れる原因になる")
        .Ref("参考の 3 本とも .gitignore と .gitattributes を持つ"));
}
