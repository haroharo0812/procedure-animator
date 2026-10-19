using StepAnimator.Core.Model;

namespace StepAnimator.Core.Content;

// 開発手順 第 4 章〜第 10 章 (フォルダー・データベース・設定・モデル・接続・リポジトリ・サービス)
public static partial class DevTrack
{
    /// <summary>Core にフォルダーを作ったあとのツリー。</summary>
    private static readonly string[] CoreTree =
    [
        "ソリューション 'MyApp' (3 プロジェクト)",
        "  src/",
        "    MyApp.App",
        "    MyApp.Core",
        "      依存関係",
        "      Data/",
        "      Export/",
        "      Models/",
        "      Repositories/",
        "      Services/",
        "  tests/",
        "    MyApp.Tests",
    ];

    private const int DataLine = 5, ExportLine = 6, ModelsLine = 7, RepoLine = 8, ServicesLine = 9;

    // 第 4 章 ---------------------------------------------------------------------
    private static void Folders(TrackBuilder t) => t.Chapter("フォルダーを作る", c => c
        .Step("MyApp.Core にフォルダーを作る",
            "役割ごとの置き場所（フォルダー）を先に作っておく。フォルダー名はそのまま名前空間（MyApp.Core.Models など）になる。",
            s =>
            {
                s.Op("MyApp.Core を右クリック →［追加］→［新しいフォルダー］を選ぶ");
                s.Vs();
                s.SolutionPane();
                var t0 = s.SolutionTree(
                    "ソリューション 'MyApp' (3 プロジェクト)",
                    "  src/",
                    "    MyApp.App",
                    "    MyApp.Core",
                    "      依存関係",
                    "  tests/",
                    "    MyApp.Tests");
                var m1 = s.RightClickTree(3, 2, 0, "追加  ▶", "-", "ビルド", "NuGet パッケージの管理...", "プロパティ");
                var m2 = s.SubMenu(m1, 2, "新しい項目...", "既存の項目...", "新しいフォルダー", "クラス...");

                s.Op("新しくできたフォルダーの名前を Models と入力して Enter を押す");
                s.Close(m1, m2, t0);
                var t1 = s.SolutionTree(
                    "ソリューション 'MyApp' (3 プロジェクト)",
                    "  src/",
                    "    MyApp.App",
                    "    MyApp.Core",
                    "      依存関係",
                    "*      Models/",
                    "  tests/",
                    "    MyApp.Tests");
                s.Field(Scenes.PaneX - 260, 180, 220, "フォルダー名", "Models");

                s.Op("同じ操作をくり返して Data・Repositories・Services・Export を作る（名前順に並ぶ）");
                s.Close(t1);
                s.SolutionTree(
                    "ソリューション 'MyApp' (3 プロジェクト)",
                    "  src/",
                    "    MyApp.App",
                    "    MyApp.Core",
                    "      依存関係",
                    "*      Data/",
                    "*      Export/",
                    "      Models/",
                    "*      Repositories/",
                    "*      Services/",
                    "  tests/",
                    "    MyApp.Tests");

                s.Op("フォルダーごとの役割を確かめる（どこに何を書くかを先に決めておく）");
                s.Table(40, 240, 580, [1.3f, 1.6f, 2.6f], ["フォルダー", "役割", "作るもの（例）"],
                    ["Models", "データの形", "Project.cs・Enums.cs"],
                    ["Data", "データベースへの接続", "AppConfig.cs・SqlDatabase.cs"],
                    ["Repositories", "データの出し入れ", "ProjectRepository.cs"],
                    ["Services", "処理の流れ", "ScanService.cs・AppServices.cs"],
                    ["Export", "ファイルへの書き出し", "MarkdownExporter.cs"]);
            })
        .Ok("MyApp.Core の下に Data・Export・Models・Repositories・Services の 5 つがある")
        .Ok("エクスプローラーで src\\MyApp.Core を開くと、同じ名前の実フォルダーがある")
        .Pit("空のフォルダーは Git に残らない。中にファイルを作るまでは消えても気にしなくてよい")
        .Ref(@"source-tutorial-generator 手順 21「SourceTutor.Core の中にフォルダーを作る（9 件）」")

        .Step("MyApp.App とソリューション直下にフォルダーを作る",
            "画面側のフォルダーと、データベースのスクリプト・補助スクリプト・文書を置くフォルダーを作る。",
            s =>
            {
                s.Op("MyApp.App にも同じ操作で Views・Controls・Forms を作る");
                s.Vs();
                s.SolutionPane();
                s.SolutionTree(
                    "ソリューション 'MyApp' (3 プロジェクト)",
                    "  src/",
                    "    MyApp.App",
                    "*      Controls/",
                    "*      Forms/",
                    "*      Views/",
                    "      Form1.cs",
                    "      Program.cs",
                    "    MyApp.Core",
                    "  tests/",
                    "    MyApp.Tests");

                s.Op("ソリューションを右クリック →［エクスプローラーでフォルダーを開く］を選ぶ");
                var (x, y) = Scenes.TreePoint(0);
                s.Click(x, y, "右クリック");
                var m = s.Menu(Scenes.PaneX - 300, y - 4, 1, "ソリューションのビルド", "エクスプローラーでフォルダーを開く", "ターミナルで開く");

                s.Op("エクスプローラーで［新規作成］→［フォルダー］を 3 回行い、db・build・docs を作る");
                s.Close(m);
                s.Explorer(40, 90, 580, 300, @"Desktop\Calude\MyApp");
                s.File(70, 140, "src", FileKind.Folder);
                s.File(160, 140, "tests", FileKind.Folder);
                s.File(250, 140, "MyApp.slnx", FileKind.Sln);
                s.File(70, 250, "db", FileKind.Folder);
                s.File(160, 250, "build", FileKind.Folder);
                s.File(250, 250, "docs", FileKind.Folder);
                s.Mark(60, 240, 250, 84, "新しく作った 3 つ", below: true);

                s.Op("それぞれに置くものを確かめる");
                s.Table(40, 400, 580, [1f, 3.6f], ["フォルダー", "置くもの"],
                    ["db", "01_schema.sql・02_seed_master.sql（第 5 章）"],
                    ["build", "setup-database.ps1・create-shortcut.ps1 など（第 18 章）"],
                    ["docs", "利用手順書.md・設計書.md（第 19 章）"]);
            })
        .Ok("ソリューションのフォルダーに src・tests・db・build・docs がそろっている")
        .Pit("ソリューション エクスプローラーの［追加］→［新しいソリューション フォルダー］は見た目だけの仮のフォルダーで、ディスクには作られない。db・build・docs はエクスプローラーで作る")
        .Ref(@"source-tutorial-generator\db・build・docs"));

    // 第 5 章 ---------------------------------------------------------------------
    private static void Database(TrackBuilder t) => t.Chapter("データベースを作る", c => c
        .Step("テーブルを作るスクリプト（01_schema.sql）を書く",
            "データベースとテーブルを作る SQL を、何度流しても壊れない形で書く。手で SSMS を操作して作らず、必ずスクリプトに残す。",
            s =>
            {
                s.Op(@"db フォルダーで右クリック →［新規作成］→［テキスト ドキュメント］、名前を 01_schema.sql に変える");
                var ex = s.Explorer(40, 60, 560, 200, @"Desktop\Calude\MyApp\db");
                var f = s.File(80, 120, "01_schema.sql", FileKind.Sql);
                var tx = s.Text(200, 130, "拡張子 .txt を消して .sql にする\n（表示 → ファイル名拡張子 にチェック）", 13, Tone.Gray);

                s.Op("Visual Studio の［ファイル］→［開く］で 01_schema.sql を開き、データベースを作る文を書く");
                s.Close(ex, f, tx);
                s.BigEditor(@"db\01_schema.sql");
                s.BigCode(1,
                    "-- MyApp のデータベースとテーブルを作る (何度流してもよい)",
                    "IF DB_ID(N'MyAppDb') IS NULL",
                    "    CREATE DATABASE MyAppDb;",
                    "GO",
                    "USE MyAppDb;",
                    "GO");
                s.Side(40, 90, "CREATE DATABASE", "MyAppDb が無いときだけ作る。GO は「ここまでを 1 回で実行」の区切り");

                s.Op("親のテーブル Project を作る文を書く（主キー・NOT NULL・既定値）");
                s.BigCode(7,
                    "IF OBJECT_ID(N'dbo.Project') IS NULL",
                    "CREATE TABLE dbo.Project (",
                    "    Id           INT IDENTITY(1,1) PRIMARY KEY,",
                    "    Name         NVARCHAR(200) NOT NULL,",
                    "    RootPath     NVARCHAR(400) NOT NULL,",
                    "    RegisteredAt DATETIME2 NOT NULL DEFAULT SYSDATETIME()",
                    ");",
                    "GO");
                s.Side(150, 110, "Project（親）", "IDENTITY は番号を自動で振る。NVARCHAR は日本語を入れられる文字列。DEFAULT は省いたときの値");

                s.Op("子のテーブル SourceFile を作り、外部キー（REFERENCES）で Project につなぐ");
                s.BigCode(15,
                    "IF OBJECT_ID(N'dbo.SourceFile') IS NULL",
                    "CREATE TABLE dbo.SourceFile (",
                    "    Id        INT IDENTITY(1,1) PRIMARY KEY,",
                    "    ProjectId INT NOT NULL REFERENCES dbo.Project(Id),",
                    "    Path      NVARCHAR(400) NOT NULL,",
                    "    Kind      TINYINT NOT NULL,",
                    "    Lines     INT NOT NULL",
                    ");",
                    "GO");
                s.Side(270, 100, "SourceFile（子）", "REFERENCES で、存在しない Project の番号を入れられなくなる");

                s.Op("IF ... IS NULL で囲んであるので、2 回目以降に流しても「すでにあります」のエラーにならないことを確かめる");
                s.MarkBig(2, 1, "無いときだけ作る");
                s.MarkBig(7, 1, "無いときだけ作る");
                s.MarkBig(15, 1, "無いときだけ作る");
                s.Side(380, 90, "何度流しても同じ結果", "他の PC でも、やり直しでも、そのまま流せる", Tone.Green);
            })
        .Ok("01_schema.sql に CREATE DATABASE と 2 つの CREATE TABLE がある")
        .Ok("どの CREATE も IF ... IS NULL で囲んである")
        .Pit("ファイル名が 01_schema.sql.txt のままになりやすい。エクスプローラーの［表示］→［ファイル名拡張子］をオンにして確かめる")
        .Pit("子のテーブルを先に作ると、REFERENCES の相手がまだ無くてエラーになる。親 → 子の順に書く")
        .Ref(@"source-tutorial-generator\db\01_schema.sql（16 テーブル）")

        .Step("SSMS でスクリプトを実行する",
            "書いた 01_schema.sql を SQL Server に流して、データベースとテーブルを実際に作る。",
            s =>
            {
                s.Op("SSMS を起動して .\\SQLEXPRESS に接続し、［ファイル］→［開く］→［ファイル］で 01_schema.sql を開く");
                s.Win(20, 14, 920, 512, "01_schema.sql - Microsoft SQL Server Management Studio", WinKind.Ssms);
                var x = 20 + Chrome.MenuItemX(Chrome.SsmsMenus, "ファイル");
                s.Click(x + 24, 52);
                var m = s.Menu(x, 64, 1, "新規作成  ▶", "開く  ▶", "閉じる", "-", "保存");

                s.Op("ツールバーの［実行］を押す（F5 キーでもよい）");
                s.Close(m);
                s.Code(28, 70, 900, 200,
                    "-- MyApp のデータベースとテーブルを作る (何度流してもよい)",
                    "IF DB_ID(N'MyAppDb') IS NULL",
                    "    CREATE DATABASE MyAppDb;",
                    "GO",
                    "USE MyAppDb;",
                    "GO",
                    "IF OBJECT_ID(N'dbo.Project') IS NULL",
                    "CREATE TABLE dbo.Project (");
                s.Button(800, 76, 110, "▶ 実行 (F5)", true);
                s.Click(855, 91);

                s.Op("下の［メッセージ］に「コマンドは正常に完了しました。」と出ることを確かめる");
                s.Win(28, 290, 900, 120, "メッセージ", WinKind.Pane);
                s.Lines(36, 316, 880, 90, LinesStyle.Plain, 13,
                    "コマンドは正常に完了しました。",
                    "",
                    "完了時刻: 2026-10-19T10:15:42.123+09:00");
                s.Stamp(700, 360, "実行成功");

                s.Op(@"同じことはコマンドでもできる：sqlcmd -S .\SQLEXPRESS -E -i db\01_schema.sql");
                s.TermBlock(28, 420, 900, 96,
                    @"> sqlcmd -S .\SQLEXPRESS -E -b -i db\01_schema.sql",
                    "+（何も出なければ成功。-b はエラーのときに止める指定）");
            })
        .Ok("メッセージに「コマンドは正常に完了しました。」と出る")
        .Pit("赤い文字のエラーが出たら、その行番号を見てスクリプトを直し、もう一度実行する（IF で囲んであるので途中まで作られていても大丈夫）")
        .Pit("［実行］の前に一部の行を選んでいると、選んだところだけが実行される")
        .Ref(@"source-tutorial-generator\build\setup-database.ps1（sqlcmd で 01・02 を順に流す）")

        .Step("初期データ（02_seed_master.sql）を入れる",
            "最初から入っていてほしいデータ（マスタ）を入れるスクリプトを書いて流す。重複して入らない書き方にする。",
            s =>
            {
                s.Op("01 と同じ要領で db\\02_seed_master.sql を作る（Settings テーブルとその初期値）");
                s.BigEditor(@"db\02_seed_master.sql");
                s.BigCode(1,
                    "USE MyAppDb;",
                    "GO",
                    "IF OBJECT_ID(N'dbo.Setting') IS NULL",
                    "CREATE TABLE dbo.Setting (",
                    "    [Key]   NVARCHAR(100) PRIMARY KEY,",
                    "    [Value] NVARCHAR(400) NOT NULL",
                    ");",
                    "GO");

                s.Op("MERGE 文で「無ければ入れる・あれば直す」を 1 文で書く");
                s.BigCode(9,
                    "MERGE dbo.Setting AS t",
                    "USING (VALUES",
                    "    (N'ExportFolder', N'%USERPROFILE%\\Documents\\MyApp'),",
                    "    (N'MaxFileSizeKb', N'512')",
                    ") AS s([Key], [Value])",
                    "ON t.[Key] = s.[Key]",
                    "WHEN MATCHED THEN UPDATE SET [Value] = s.[Value]",
                    "WHEN NOT MATCHED THEN INSERT ([Key], [Value]) VALUES (s.[Key], s.[Value]);");
                s.MarkBig(15, 2, "あれば直す・無ければ入れる", below: true);
                s.Side(60, 120, "MERGE", "同じスクリプトを何回流しても、同じ行が 2 つにならない");

                s.Op("SSMS で開いて［実行］し、「2 行処理されました」と出ることを確かめる");
                s.Side(200, 70, "(2 行処理されました)", "SSMS の［メッセージ］に出る", Tone.Green);
                s.Stamp(780, 320, "初期データ投入");
            })
        .Ok("Setting テーブルに 2 行入っている")
        .Pit("INSERT だけで書くと、2 回目の実行で主キーの重複エラーになる")
        .Pit("Key・Value は SQL の予約語なので [ ] で囲む")
        .Ref(@"source-tutorial-generator\db\02_seed_master.sql")

        .Step("テーブルができたことを確かめる",
            "SSMS の画面と SELECT 文で、データベース・テーブル・初期データを目で確かめる。",
            s =>
            {
                s.Op("オブジェクト エクスプローラーの［データベース］を右クリック →［最新の情報に更新］");
                s.Win(20, 14, 920, 512, "Microsoft SQL Server Management Studio", WinKind.Ssms);
                s.Win(28, 72, 300, 446, "オブジェクト エクスプローラー", WinKind.Pane);
                var tr = s.Tree(34, 98, 290, 200,
                    @"HOSTNAME\SQLEXPRESS",
                    "  データベース/");
                s.Click(110, 130, "右クリック →［最新の情報に更新］");

                s.Op("MyAppDb →［テーブル］を開き、dbo.Project・dbo.SourceFile・dbo.Setting があることを確かめる");
                s.Close(tr);
                s.Tree(34, 98, 290, 200,
                    @"HOSTNAME\SQLEXPRESS",
                    "  データベース/",
                    "*    MyAppDb/",
                    "      テーブル/",
                    "*        dbo.Project",
                    "*        dbo.Setting",
                    "*        dbo.SourceFile");

                s.Op("［新しいクエリ］で SELECT * FROM dbo.Setting; を実行し、初期データを見る");
                s.Code(340, 76, 590, 60,
                    "USE MyAppDb;",
                    "SELECT * FROM dbo.Setting;");
                s.Table(340, 160, 590, [1.4f, 3f], ["Key", "Value"],
                    ["ExportFolder", @"%USERPROFILE%\Documents\MyApp"],
                    ["MaxFileSizeKb", "512"]);

                s.Op("この 2 本のスクリプトは、第 18 章で setup-database.ps1 にまとめて 1 回で流せるようにする");
                s.Box(340, 300, 590, 70, "build\\setup-database.ps1（第 18 章）", Tone.Purple, "01_schema.sql → 02_seed_master.sql の順に sqlcmd で流す");
                s.Stamp(640, 440, "データベース完成");
            })
        .Ok("3 つのテーブルが見え、Setting に 2 行ある")
        .Pit("テーブルが見えないときは［最新の情報に更新］を押していないことが多い")
        .Ref(@"source-tutorial-generator\build\screenshots（実行時の画面）"));

    // 第 6 章 ---------------------------------------------------------------------
    private static void Settings(TrackBuilder t) => t.Chapter("設定ファイルを作る", c => c
        .Step("接続文字列を書いた appsettings.json を作る",
            "どのデータベースにつなぐかをコードに直書きせず、設定ファイルに出す。PC ごとに書き換えられるようにするため。",
            s =>
            {
                string[] tree =
                [
                    "ソリューション 'MyApp' (3 プロジェクト)",
                    "  src/",
                    "    MyApp.App",
                    "      Controls/",
                    "      Forms/",
                    "      Views/",
                    "      Program.cs",
                ];
                s.Op("MyApp.App を右クリック →［追加］→［新しい項目］を選ぶ");
                s.Vs();
                s.SolutionPane();
                var tr = s.SolutionTree(tree);
                var m1 = s.RightClickTree(2, 2, 0, "追加  ▶", "-", "ビルド", "プロパティ");
                var m2 = s.SubMenu(m1, 0, "新しい項目...", "既存の項目...", "新しいフォルダー", "クラス...");

                s.Op("「JSON ファイル」を選び、名前を appsettings.json にして［追加］を押す");
                s.Close(m1, m2);
                var d = s.Dialog("新しい項目の追加 - MyApp.App", 120, 110, 520, 300);
                var b = s.Box(140, 160, 200, 44, "JSON ファイル", Tone.Blue);
                var f = s.Field(140, 300, 480, "名前", "appsettings.json");
                var n = s.PressDialogButton("追加", 510, 360);

                s.Op("接続文字列を書く（サーバー名は第 2 章で控えたインスタンス名）");
                s.Close(d, b, f, n, tr);
                s.SolutionTree([.. tree, "*      appsettings.json"]);
                s.Editor("appsettings.json");
                s.EditorCode(
                    "{",
                    "  \"ConnectionStrings\": {",
                    "    \"MyAppDb\":",
                    "      \"Server=.\\\\SQLEXPRESS;Database=MyAppDb;Trusted_Connection=True;Encrypt=False\"",
                    "  }",
                    "}");
                s.MarkEditor(4, 1, "\\ は JSON では \\\\ と 2 つ重ねる", below: true);

                s.Op("appsettings.json を選び、プロパティの［出力ディレクトリにコピー］を［新しい場合はコピーする］にする");
                s.Win(Scenes.PaneX, 300, Scenes.PaneW, 210, "プロパティ", WinKind.Pane);
                s.Field(Scenes.PaneX + 10, 350, Scenes.PaneW - 20, "ビルド アクション", "なし");
                s.Field(Scenes.PaneX + 10, 410, Scenes.PaneW - 20, "出力ディレクトリにコピー", "新しい場合はコピーする");
                s.Mark(Scenes.PaneX + 6, 406, Scenes.PaneW - 12, 36, "ここを変える", below: true);

                s.Op(@"ビルド後、bin\Debug\net10.0-windows に appsettings.json がコピーされることを確かめる");
                s.Explorer(60, 250, 500, 160, @"src\MyApp.App\bin\Debug\net10.0-windows");
                s.File(90, 300, "MyApp.App.exe", FileKind.Exe);
                s.File(200, 300, "MyApp.Core.dll", FileKind.Dll);
                s.File(310, 300, "appsettings.json", FileKind.Json);
                s.Stamp(450, 330, "コピーされた");
            })
        .Ok(@"bin\Debug\net10.0-windows\appsettings.json がある")
        .Pit("［出力ディレクトリにコピー］を忘れると、実行時に「appsettings.json が見つからない」で止まる")
        .Pit("接続文字列の \\ を 1 つで書くと JSON の書式エラーになる")
        .Pit("Encrypt=False は自分の PC で試すときの書き方。社内のサーバーにつなぐときは証明書を正しく設定して暗号化を有効にする")
        .Ref(@"source-tutorial-generator\src\SourceTutor.App\appsettings.json"));

    // 第 7 章 ---------------------------------------------------------------------
    private static void Models(TrackBuilder t) => t.Chapter("データの形（モデル）を作る", c => c
        .Step("選択肢を表す列挙型（Enums.cs）を作る",
            "「ファイルの種類」のように決まった選択肢を、数字ではなく名前で扱えるようにする。",
            s =>
            {
                s.AddClass(CoreTree, ModelsLine, 3, "Enums.cs");
                s.Editor("Enums.cs");
                s.EditorCode(
                    "namespace MyApp.Core.Models;",
                    "",
                    "/// <summary>ファイルの種類。</summary>",
                    "public enum FileKind",
                    "{",
                    "    CSharp,",
                    "    Sql,",
                    "    Json,",
                    "    Other,",
                    "}");

                s.Op("1 行目の namespace は「フォルダー名と同じ住所」。ほかのファイルから using MyApp.Core.Models; で使う");
                s.MarkEditor(1, 1, "名前空間 = プロジェクト名.フォルダー名", below: true);

                s.Op("enum は決まった選択肢の型。FileKind.Sql のように名前で書けるので、数字の 0・1 より読み間違いが無い");
                s.MarkEditor(4, 7, "選択肢は 4 つ");
                s.Note(300, 100, "データベースには数字で入る", "CSharp=0、Sql=1、Json=2、Other=3（TINYINT の列）");

                s.SaveAndBuild();
            })
        .Ok("ビルドが成功する")
        .Pit("namespace をフォルダーと違う名前にすると、using で見つからなくなる")
        .Ref(@"source-tutorial-generator\src\SourceTutor.Core\Models\Enums.cs")

        .Step("テーブルの 1 行を表すクラス（Project.cs）を作る",
            "データベースの 1 行を、C# の中で 1 つのオブジェクトとして扱うための「形」を作る。",
            s =>
            {
                s.AddClass(CoreTree, ModelsLine, 3, "Project.cs");
                s.Editor("Project.cs");
                s.EditorCode(
                    "namespace MyApp.Core.Models;",
                    "",
                    "/// <summary>登録したソース 1 件 (Project テーブルの 1 行)。</summary>",
                    "public sealed record Project",
                    "{",
                    "    public int Id { get; init; }",
                    "    public required string Name { get; init; }",
                    "    public required string RootPath { get; init; }",
                    "    public DateTime RegisteredAt { get; init; }",
                    "}",
                    "",
                    "/// <summary>ソースの中のファイル 1 つ (SourceFile テーブルの 1 行)。</summary>",
                    "public sealed record SourceFile(int Id, int ProjectId, string Path, FileKind Kind, int Lines);");

                s.Op("テーブルの列とプロパティを 1 対 1 で対応させる（名前も型もそろえる）");
                s.Win(Scenes.PaneX, 300, Scenes.PaneW, 210, "列 ↔ プロパティ", WinKind.Pane);
                s.Table(Scenes.PaneX + 6, 328, Scenes.PaneW - 12, [1.3f, 1.4f], ["列（SQL）", "プロパティ（C#）"],
                    ["INT", "int Id"],
                    ["NVARCHAR(200)", "string Name"],
                    ["NVARCHAR(400)", "string RootPath"],
                    ["DATETIME2", "DateTime"]);

                s.Op("required は「作るときに必ず値を入れる」印。init は「作ったあとは書き換えない」印");
                s.MarkEditor(7, 2, "required = 入れ忘れるとビルドエラー");

                s.Op("短いデータは 1 行の record（SourceFile）で書ける。with で一部だけ変えた写しが作れる");
                s.MarkEditor(13, 1, "位置指定の record", below: true);

                s.SaveAndBuild();
            })
        .Ok("Project と SourceFile の 2 つの型ができ、ビルドが成功する")
        .Pit("SQL の NOT NULL の列は C# でも null にならない型（string・int）にする。NULL を許す列は string? のように ? を付ける")
        .Ref(@"source-tutorial-generator\src\SourceTutor.Core\Models\SourceModels.cs"));

    // 第 8 章 ---------------------------------------------------------------------
    private static void DataAccess(TrackBuilder t) => t.Chapter("データベースに接続する部分を作る", c => c
        .Step("設定を読む AppConfig.cs を作る",
            "appsettings.json から接続文字列を読み出すクラスを作る。読み方を 1 か所にまとめておく。",
            s =>
            {
                s.AddClass(CoreTree, DataLine, 3, "AppConfig.cs");
                s.Editor("AppConfig.cs");
                s.EditorCode(
                    "using System.Text.Json;",
                    "",
                    "namespace MyApp.Core.Data;",
                    "",
                    "/// <summary>appsettings.json から読んだ設定。</summary>",
                    "public sealed class AppConfig",
                    "{",
                    "    public required string ConnectionString { get; init; }",
                    "",
                    "    public static AppConfig Load(string path)",
                    "    {",
                    "        using var doc = JsonDocument.Parse(File.ReadAllText(path));",
                    "        var cs = doc.RootElement.GetProperty(\"ConnectionStrings\")",
                    "                                .GetProperty(\"MyAppDb\").GetString();",
                    "        return new AppConfig",
                    "        {",
                    "            ConnectionString = cs ?? throw new InvalidOperationException(\"接続文字列なし\"),",
                    "        };",
                    "    }",
                    "}");

                s.Op("JsonDocument で JSON を読み、ConnectionStrings → MyAppDb の順にたどる");
                s.MarkEditor(12, 3, "JSON の入れ子をたどる");

                s.Op("値が無いときは、その場で分かる例外にする（null のまま先へ進めない）");
                s.MarkEditor(17, 1, "?? throw = 無ければ例外", below: true);
                s.Note(300, 90, "System.Text.Json", ".NET に最初から入っているので NuGet は要らない");

                s.SaveAndBuild();
            })
        .Ok("ビルドが成功する")
        .Pit("JSON のキー名（MyAppDb）を appsettings.json と 1 文字でも違えると、実行時に KeyNotFoundException になる")
        .Ref(@"source-tutorial-generator\src\SourceTutor.Core\Data\AppConfig.cs")

        .Step("接続をまとめる SqlDatabase.cs を作る",
            "SQL Server への接続の開き方を 1 か所にまとめ、リポジトリから使えるようにする。",
            s =>
            {
                s.AddClass(CoreTree, DataLine, 3, "SqlDatabase.cs");
                s.Editor("SqlDatabase.cs");
                s.EditorCode(
                    "using Microsoft.Data.SqlClient;",
                    "",
                    "namespace MyApp.Core.Data;",
                    "",
                    "/// <summary>SQL Server への接続をまとめる。</summary>",
                    "public sealed class SqlDatabase(AppConfig config)",
                    "{",
                    "    /// <summary>開いた接続を返す。使い終わったら using で閉じる。</summary>",
                    "    public SqlConnection Open()",
                    "    {",
                    "        var conn = new SqlConnection(config.ConnectionString);",
                    "        conn.Open();",
                    "        return conn;",
                    "    }",
                    "",
                    "    public bool CanConnect()",
                    "    {",
                    "        try { using var c = Open(); return true; }",
                    "        catch (SqlException) { return false; }",
                    "    }",
                    "}");

                s.Op("using Microsoft.Data.SqlClient; は第 3 章で入れた NuGet パッケージを使う宣言");
                s.MarkEditor(1, 1, "NuGet で入れた部品", below: true);

                s.Op("(AppConfig config) は「作るときに設定を受け取る」書き方（プライマリ コンストラクター）");
                s.MarkEditor(6, 1, "受け取った config をクラスの中で使える", below: true);

                s.Op("CanConnect は起動時に「データベースにつながるか」を先に確かめるために使う");
                s.MarkEditor(16, 4, "失敗しても例外にせず false を返す");
                s.Note(300, 90, "接続は短く開いて、すぐ閉じる", "1 回の処理ごとに Open → using で自動的に閉じる");
            })
        .Ok("SqlDatabase に Open と CanConnect がある")
        .Pit("using Microsoft.Data.SqlClient; に赤い波線が出たら、NuGet パッケージを Core に入れていない（第 3 章）")
        .Pit("古い System.Data.SqlClient と混ぜない。新しい Microsoft.Data.SqlClient を使う")
        .Ref(@"source-tutorial-generator\src\SourceTutor.Core\Data\SqlDatabase.cs"));

    // 第 9 章 ---------------------------------------------------------------------
    private static void Repositories(TrackBuilder t) => t.Chapter("データの出し入れ（リポジトリ）を作る", c => c
        .Step("データを登録する ProjectRepository.cs を作る",
            "テーブルへ行を入れる SQL を、パラメーター付きで安全に実行するクラスを作る。SQL を書くのはリポジトリだけにする。",
            s =>
            {
                s.AddClass(CoreTree, RepoLine, 3, "ProjectRepository.cs");
                s.Editor("ProjectRepository.cs");
                s.EditorCode(
                    "using Microsoft.Data.SqlClient;",
                    "using MyApp.Core.Data;",
                    "using MyApp.Core.Models;",
                    "",
                    "namespace MyApp.Core.Repositories;",
                    "",
                    "public sealed class ProjectRepository(SqlDatabase db)",
                    "{",
                    "    public int Insert(Project p)",
                    "    {",
                    "        const string sql = \"INSERT INTO dbo.Project (Name, RootPath) \" +",
                    "                           \"OUTPUT INSERTED.Id VALUES (@Name, @RootPath)\";",
                    "        using var conn = db.Open();",
                    "        using var cmd = new SqlCommand(sql, conn);",
                    "        cmd.Parameters.AddWithValue(\"@Name\", p.Name);",
                    "        cmd.Parameters.AddWithValue(\"@RootPath\", p.RootPath);",
                    "        return (int)cmd.ExecuteScalar();",
                    "    }");

                s.Op("値は文字列をつなげて SQL に埋め込まず、必ずパラメーター（@Name）で渡す");
                s.MarkEditor(15, 2, "パラメーター = SQL インジェクション対策");
                s.Note(300, 110, "やってはいけない書き方", "\"... VALUES ('\" + name + \"')\" のように値を文字列でつなぐ", Tone.Red);

                s.Op("OUTPUT INSERTED.Id で、振られた番号を受け取って返す");
                s.MarkEditor(12, 1, "自動で振られた Id を返す", below: true);

                s.Op("同じ形で、子のファイルを入れる InsertFile(SourceFile f) も書き足す");
                s.EditorPart(19,
                    "",
                    "    public void InsertFile(SourceFile f) { /* 同じ形で dbo.SourceFile へ */ }");

                s.SaveAndBuild();
            })
        .Ok("Insert と InsertFile があり、ビルドが成功する")
        .Pit("using を付け忘れると接続が閉じられず、しばらくすると「接続プールの上限」エラーになる")
        .Ref(@"source-tutorial-generator\src\SourceTutor.Core\Repositories\ProjectRepository.cs")

        .Step("データを読み出すメソッド（一覧の取得）を書き足す",
            "SELECT の結果を 1 行ずつ読み、Project の一覧にして返す。",
            s =>
            {
                s.Op("ProjectRepository.cs の続きに ListAll メソッドを書き足す");
                s.Vs();
                s.SolutionPane();
                s.SolutionTree(CoreTree);
                s.Editor("ProjectRepository.cs");
                s.EditorCode(
                    "    public IReadOnlyList<Project> ListAll()",
                    "    {",
                    "        const string sql = \"SELECT Id, Name, RootPath, RegisteredAt \" +",
                    "                           \"FROM dbo.Project ORDER BY Id\";",
                    "        using var conn = db.Open();",
                    "        using var cmd = new SqlCommand(sql, conn);",
                    "        using var reader = cmd.ExecuteReader();",
                    "        var list = new List<Project>();",
                    "        while (reader.Read())",
                    "        {",
                    "            list.Add(new Project",
                    "            {",
                    "                Id = reader.GetInt32(0),",
                    "                Name = reader.GetString(1),",
                    "                RootPath = reader.GetString(2),",
                    "                RegisteredAt = reader.GetDateTime(3),",
                    "            });",
                    "        }",
                    "        return list;",
                    "    }");

                s.Op("ExecuteReader で結果を受け取り、while (reader.Read()) で 1 行ずつ進める");
                s.MarkEditor(7, 3, "1 行ずつ読む");

                s.Op("GetInt32(0) の数字は SELECT に書いた列の順番（0 始まり）");
                s.MarkEditor(13, 4, "0=Id, 1=Name, 2=RootPath, 3=RegisteredAt");
                s.Note(300, 100, "列の順番をそろえる", "SELECT の列を増やしたら Get○○(番号) も合わせて直す");
            })
        .Ok("ListAll が Project の一覧を返す")
        .Pit("列の順番を変えると、GetString(1) が別の列を読んで型の違いの例外（InvalidCastException）になる")
        .Ref(@"source-tutorial-generator\src\SourceTutor.Core\Repositories"));

    // 第 10 章 --------------------------------------------------------------------
    private static void Services(TrackBuilder t) => t.Chapter("処理の流れ（サービス）を作る", c => c
        .Step("処理の本体（ScanService.cs）を作る",
            "フォルダーを読んでファイルの一覧と行数を集める、このアプリの中心の処理を作る。画面にもデータベースにも依存させない。",
            s =>
            {
                s.AddClass(CoreTree, ServicesLine, 3, "ScanService.cs");
                s.Editor("ScanService.cs");
                s.EditorCode(
                    "using MyApp.Core.Models;",
                    "",
                    "namespace MyApp.Core.Services;",
                    "",
                    "/// <summary>フォルダーを読み、ファイルの一覧と行数を集める。</summary>",
                    "public sealed class ScanService",
                    "{",
                    "    public IReadOnlyList<SourceFile> Scan(string root) =>",
                    "        Directory.EnumerateFiles(root, \"*.*\", SearchOption.AllDirectories)",
                    "            .Where(f => !IsBuildOutput(root, f))",
                    "            .Select(f => new SourceFile(0, 0, Path.GetRelativePath(root, f),",
                    "                KindOf(f), File.ReadLines(f).Count())).ToList();",
                    "",
                    "    private static bool IsBuildOutput(string root, string f) =>",
                    "        Path.GetRelativePath(root, f).Split('\\\\').Any(p => p is \"bin\" or \"obj\");",
                    "",
                    "    private static FileKind KindOf(string f) => Path.GetExtension(f) switch",
                    "    {",
                    "        \".cs\" => FileKind.CSharp, \".sql\" => FileKind.Sql, \".json\" => FileKind.Json,",
                    "        _ => FileKind.Other,",
                    "    };",
                    "}");

                s.Op("サブフォルダーまで全部のファイルを列挙し、bin・obj（ビルドの出力）は数えない");
                s.MarkEditor(9, 2, "全部のファイル → bin・obj を除く");

                s.Op("1 ファイルごとに「相対パス・種類・行数」を SourceFile にする");
                s.MarkEditor(11, 2, "LINQ の Select で形を変える");

                s.Op("データベースを使わないので、第 14 章のテストで一時フォルダーを読ませて確かめられる");
                s.Note(300, 100, "Core の中で完結", "画面・データベースに触れない処理は、テストがいちばん書きやすい", Tone.Green);
            })
        .Ok("Scan(フォルダー) でファイルの一覧が返る形になっている")
        .Pit("大きなファイルを File.ReadAllText で丸ごと読むとメモリを使う。行数だけなら File.ReadLines で 1 行ずつ数える")
        .Ref(@"source-tutorial-generator\src\SourceTutor.Core\Analysis\SourceScanner.cs")

        .Step("書き出し（MarkdownExporter.cs）を作る",
            "集めた結果を Markdown の表にしてファイルへ書き出す。出力の形式ごとに 1 クラスにする。",
            s =>
            {
                s.AddClass(CoreTree, ExportLine, 3, "MarkdownExporter.cs");
                s.Editor("MarkdownExporter.cs");
                s.EditorCode(
                    "using System.Text;",
                    "using MyApp.Core.Models;",
                    "",
                    "namespace MyApp.Core.Export;",
                    "",
                    "/// <summary>一覧を Markdown の表にして書き出す。</summary>",
                    "public static class MarkdownExporter",
                    "{",
                    "    public static void Write(string path, Project p, IEnumerable<SourceFile> files)",
                    "    {",
                    "        var sb = new StringBuilder();",
                    "        sb.AppendLine($\"# {p.Name}\");",
                    "        sb.AppendLine();",
                    "        sb.AppendLine(\"| ファイル | 行数 |\");",
                    "        sb.AppendLine(\"| --- | ---: |\");",
                    "        foreach (var f in files) sb.AppendLine($\"| {f.Path} | {f.Lines:N0} |\");",
                    "        File.WriteAllText(path, sb.ToString(), new UTF8Encoding(true));",
                    "    }",
                    "}");

                s.Op("StringBuilder で 1 行ずつ組み立ててから、最後に 1 回でファイルへ書く");
                s.MarkEditor(11, 6, "組み立て");

                s.Op("文字コードは BOM 付き UTF-8 にする（メモ帳や Excel でも文字化けしない）");
                s.MarkEditor(17, 1, "new UTF8Encoding(true) = BOM 付き", below: true);
                s.Note(300, 100, "HTML・テキストも同じ形", "HtmlExporter・TextExporter を必要なら同じ形で足す");

                s.SaveAndBuild();
            })
        .Ok("ビルドが成功する")
        .Pit("$\"...\" の中で { } そのものを書きたいときは {{ }} と 2 つ重ねる")
        .Ref(@"source-tutorial-generator\src\SourceTutor.Core\Export（Markdown / HTML / Text）")

        .Step("処理の流れをつなぐ RegistrationService.cs を作る",
            "「読む → 登録する」という画面の 1 ボタン分の流れを、サービス 1 つにまとめる。",
            s =>
            {
                s.AddClass(CoreTree, ServicesLine, 3, "RegistrationService.cs");
                s.Editor("RegistrationService.cs");
                s.EditorCode(
                    "using MyApp.Core.Models;",
                    "using MyApp.Core.Repositories;",
                    "",
                    "namespace MyApp.Core.Services;",
                    "",
                    "/// <summary>① の［登録］の中身：読む → 登録する。</summary>",
                    "public sealed class RegistrationService(ScanService scan, ProjectRepository repo)",
                    "{",
                    "    public Project Register(string root)",
                    "    {",
                    "        var files = scan.Scan(root);",
                    "        var project = new Project { Name = Path.GetFileName(root), RootPath = root };",
                    "        var id = repo.Insert(project);",
                    "        foreach (var f in files) repo.InsertFile(f with { ProjectId = id });",
                    "        return project with { Id = id };",
                    "    }",
                    "}");

                s.Op("流れを図で確かめる（読む → 親を登録 → 子を登録）");
                s.Box(Scenes.PaneX, 300, Scenes.PaneW, 40, "1. ScanService.Scan", Tone.Blue);
                s.Arrow(Scenes.PaneX + 140, 342, Scenes.PaneX + 140, 356);
                s.Box(Scenes.PaneX, 358, Scenes.PaneW, 40, "2. repo.Insert（Project）", Tone.Orange);
                s.Arrow(Scenes.PaneX + 140, 400, Scenes.PaneX + 140, 414);
                s.Box(Scenes.PaneX, 416, Scenes.PaneW, 40, "3. repo.InsertFile × ファイル数", Tone.Orange);

                s.Op("with { ProjectId = id } で、登録した親の番号を子に入れた写しを作る");
                s.MarkEditor(14, 1, "record の with 式", below: true);

                s.SaveAndBuild();
            })
        .Ok("Register(フォルダー) で登録までが 1 回で行える形になっている")
        .Pit("途中で失敗すると親だけ登録された状態が残る。本格的にはトランザクション（SqlTransaction）でまとめる")
        .Ref(@"source-tutorial-generator\src\SourceTutor.Core\Services\RegistrationService.cs")

        .Step("部品を組み立てる AppServices.cs を作る",
            "設定 → 接続 → リポジトリ → サービスの順に部品を作ってつなぐ場所を 1 つにする。画面はこれ 1 つだけを受け取る。",
            s =>
            {
                s.AddClass(CoreTree, ServicesLine, 3, "AppServices.cs");
                s.Editor("AppServices.cs");
                s.EditorCode(
                    "using MyApp.Core.Data;",
                    "using MyApp.Core.Repositories;",
                    "",
                    "namespace MyApp.Core.Services;",
                    "",
                    "/// <summary>部品をまとめて組み立てる。画面はこれ 1 つを受け取る。</summary>",
                    "public sealed class AppServices",
                    "{",
                    "    public AppServices(AppConfig config)",
                    "    {",
                    "        Database = new SqlDatabase(config);",
                    "        Projects = new ProjectRepository(Database);",
                    "        Scan = new ScanService();",
                    "        Registration = new RegistrationService(Scan, Projects);",
                    "    }",
                    "    public SqlDatabase Database { get; }",
                    "    public ProjectRepository Projects { get; }",
                    "    public ScanService Scan { get; }",
                    "    public RegistrationService Registration { get; }",
                    "}");

                s.Op("作る順番は「使われる側が先」：接続 → リポジトリ → サービス");
                s.MarkEditor(11, 4, "下の層から順に new する");
                s.Note(300, 110, "組み立ては 1 か所だけ", "画面のあちこちで new しないので、差し替えやテストがしやすい");

                s.SaveAndBuild();
            })
        .Ok("Core のビルドが成功し、Core の部品がすべてそろった")
        .Ref(@"source-tutorial-generator\src\SourceTutor.Core\Services\AppServices.cs"));
}
