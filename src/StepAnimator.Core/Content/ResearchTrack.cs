using StepAnimator.Core.Model;

namespace StepAnimator.Core.Content;

/// <summary>
/// 調査結果の構築手順。entra-ad-spec-sheets（技術仕様書・パラメータシート・出典一覧表の 3 点セット）を
/// 範囲決め → 出典集め → 3 文書の作成 → 整合の確認 → 仕上げ → ビューアーでの確認 → 最新化 の順に組み立てる流れ。
/// 数値は実物（Microsoft Entra ID / Active Directory 版）のもの。
/// </summary>
public static class ResearchTrack
{
    private const string Folder = "entra-ad-spec-sheets";

    public static Track Build()
    {
        var t = new TrackBuilder("research", "調査結果の構築手順",
            "Microsoft の一次情報だけを根拠に、技術仕様書・パラメータシート・出典一覧表の 3 点セットを作り、ビューアーで確かめて最新に保つ流れ");
        Scope(t);
        Skeleton(t);
        Sources(t);
        SourceList(t);
        Parameters(t);
        Spec(t);
        Consistency(t);
        Package(t);
        Viewer(t);
        Update(t);
        return t.Build();
    }

    // 第 1 章 ---------------------------------------------------------------------
    private static void Scope(TrackBuilder t) => t.Chapter("調査の範囲と方針を決める", c => c
        .Step("対象・目的・読み手を決める",
            "何について、誰が、何のために使う資料かを最初に決める。ここがぶれると、集める情報の深さが決まらない。",
            s =>
            {
                s.Op("調査メモを作り、対象の製品を書く");
                s.Win(30, 24, 560, 492, "調査メモ.md", WinKind.Document);
                s.Text(50, 60, "■ 対象", 16, Tone.Blue, true);
                s.Bullets(50, 86, 520, 50,
                    "Microsoft Entra ID（クラウドのディレクトリ）",
                    "Active Directory Domain Services（オンプレミス）");

                s.Op("目的を書く（設計値を決めるときの根拠にする）");
                s.Text(50, 146, "■ 目的", 16, Tone.Blue, true);
                s.Bullets(50, 172, 520, 50,
                    "設計書に書く値（上限・既定値・期限）の根拠をそろえる",
                    "値ごとに、どの公式文書に書いてあるかをたどれるようにする");

                s.Op("読み手を書く（設計者・運用者。製品の基礎は分かっている前提）");
                s.Text(50, 232, "■ 読み手", 16, Tone.Blue, true);
                s.Bullets(50, 258, 520, 30, "ID 基盤の設計者・運用担当（基礎用語は説明しない）");

                s.Op("成果物の形を決める：技術仕様書・パラメータシート・出典一覧表の 3 点セット");
                s.Text(50, 300, "■ 成果物", 16, Tone.Blue, true);
                s.Box(620, 60, 310, 70, "第I編　技術仕様書", Tone.Blue, "仕組み・構成・制約を文章と表で説明");
                s.Box(620, 150, 310, 70, "第II編　パラメータシート", Tone.Green, "値を 1 行 1 項目で一覧にする");
                s.Box(620, 240, 310, 70, "別冊　出典一覧表", Tone.Orange, "根拠にした公式文書と、その更新日");
                s.Arrow(775, 132, 775, 148, null, Tone.Gray);
                s.Arrow(775, 222, 775, 238, null, Tone.Gray);
                s.Bullets(50, 326, 520, 80,
                    "3 つは ID でつながる",
                    "  本文 → パラメータ ID（例 ECA-015）",
                    "  パラメータ → 出典 ID（例 S-01）");
                s.Stamp(780, 400, "3 点セット");
            })
        .Ok("対象・目的・読み手・成果物の 4 つが調査メモにある")
        .Pit("「全部調べる」は終わらない。目的（設計値の根拠）に関係しない話題は最初から外す")
        .Ref(@"entra-ad-spec-sheets\README.md（3 部構成・Word と Excel でも提供）")

        .Step("文書番号・版・参照日を決める",
            "あとで「いつ時点の情報か」「どの版か」を必ず言えるように、番号と日付を先に決める。",
            s =>
            {
                s.Op("文書ごとに番号を決める（製品の略号 + 種類 + 年 + 通し番号）");
                s.Table(40, 50, 560, [2f, 2.6f], ["文書", "文書番号"],
                    ["技術仕様書", "EAD-SPEC-2026-01"],
                    ["パラメータシート", "EAD-PARAM-2026-01"]);

                s.Op("版を v1.0 から始め、直すたびに上げると決める");
                s.Box(640, 50, 280, 60, "v1.0", Tone.Blue, "改訂のたびに v1.1、v1.2 …");

                s.Op("参照日（情報を確かめた日）を 1 つに決め、すべての出典に同じ日を書く");
                s.Box(40, 170, 560, 70, "参照日 2026-09-19", Tone.Orange, "すべての出典をこの日に確かめた、と言い切れる日");
                s.Mark(36, 166, 568, 78, "表紙と各文書の冒頭に書く", below: true);

                s.Op("作成日・版・参照日を、各文書の冒頭の「文書情報」の表に入れる形にする");
                s.Table(40, 290, 560, [1.4f, 3f], ["項目", "記載"],
                    ["文書番号", "EAD-PARAM-2026-01 v1.0"],
                    ["作成日・参照日", "2026-09-19（すべての出典の参照日）"],
                    ["収録件数", "17 区分・355 パラメータ"]);
                s.Stamp(780, 330, "時点が言える");
            })
        .Ok("文書番号・版・参照日が決まっている")
        .Pit("参照日を書かないと、値が古くなったときに「いつの情報か」が分からず、全部を調べ直すことになる")
        .Ref(@"entra-ad-spec-sheets\02_parameter_sheet.html の文書情報（作成日・参照日 2026-09-19）")

        .Step("出典の採用方針を決める（一次情報のみ）",
            "値の根拠にしてよい情報源を決める。Microsoft Learn と Microsoft 公式サイトの記載だけを使う。",
            s =>
            {
                s.Op("根拠にしてよいもの：Microsoft Learn・Microsoft 公式サイト（価格ページなど）");
                s.Box(40, 50, 420, 90, "採用する（一次情報）", Tone.Green, "Microsoft Learn の記事\nMicrosoft 公式の価格・ライセンス ページ");

                s.Op("根拠にしないもの：ベンダーのブログ・コミュニティ記事・ニュース");
                s.Box(500, 50, 420, 90, "採用しない", Tone.Red, "ブログ・Q&A サイト・報道・まとめ記事");

                s.Op("一次情報で確かめられない値は「未確認」として載せる（消さずに印を付ける）");
                s.Box(40, 180, 880, 110, "第三者情報しか無い値 → 未確認", Tone.Orange,
                    "例：条件付きアクセスの上限「244」（報道）、ms-DS-MachineAccountQuota の既定値 10、\ngMSA のパスワード更新 30 日、パスキー 1 ユーザー 10 件 など");

                s.Op("方針は出典一覧表の第 1 節「出典の採用方針」にそのまま書く");
                s.Arrow(480, 292, 480, 340, null, Tone.Blue);
                s.Box(300, 342, 360, 60, "03_source_list.html", Tone.Blue, "1. 出典の採用方針");
                s.Stamp(780, 440, "一次情報のみ");
            })
        .Ok("採用する／しない情報源と、未確認の扱いが決まっている")
        .Pit("検索で上位に出るブログの数値は、古い・誤記のことがある。必ず Learn の本文で確かめる")
        .Ref(@"entra-ad-spec-sheets\03_source_list.html「1. 出典の採用方針」")

        .Step("扱わない領域を決める",
            "似た話題でも今回は扱わないものを書き出す。読み手が「載っていない＝存在しない」と誤解しないようにする。",
            s =>
            {
                s.Op("対象の周辺にある製品・機能を書き出す");
                s.Box(330, 200, 300, 70, "今回の対象", Tone.Blue, "Entra ID ／ AD DS");
                s.Box(40, 50, 250, 60, "AD CS（証明書）", Tone.Gray);
                s.Box(355, 50, 250, 60, "AD FS の詳細構成", Tone.Gray);
                s.Box(670, 50, 250, 60, "Global Secure Access", Tone.Gray);
                s.Box(40, 360, 250, 60, "Intune・WHfB の展開", Tone.Gray);
                s.Box(355, 360, 250, 60, "Azure RBAC", Tone.Gray);
                s.Box(670, 360, 250, 60, "External ID の詳細", Tone.Gray);

                s.Op("それぞれ「なぜ扱わないか」を一言で添える（別の体系・別の資料で扱う など）");
                s.Text(355, 116, "別の体系（Entra ロールとは別）", 12, Tone.Gray);
                s.Text(40, 426, "デバイス管理は別の調査結果で扱う", 12, Tone.Gray);

                s.Op("出典一覧表の第 4 節「本書で扱わなかった領域」に書く");
                s.Stamp(780, 270, "範囲を明記");
            })
        .Ok("扱わない領域の一覧がある")
        .Pit("扱わない領域を書かないと、読み手は「調べたが無かった」のか「調べていない」のか区別できない")
        .Ref(@"entra-ad-spec-sheets\03_source_list.html「4. 本書で扱わなかった領域」"));

    // 第 2 章 ---------------------------------------------------------------------
    private static void Skeleton(TrackBuilder t) => t.Chapter("フォルダーとひな形を用意する", c => c
        .Step("調査結果のフォルダーを作る",
            "Desktop\\Calude の下に、名前が「-spec-sheets」で終わるフォルダーを作る。ビューアーはこの名前で自動的に見つける。",
            s =>
            {
                s.Op(@"エクスプローラーで Desktop\Calude を開く");
                s.Explorer(40, 40, 880, 300, @"Desktop\Calude");
                s.File(80, 100, "configmgr-spec-sheets", FileKind.Folder);
                s.File(220, 100, "intune-spec-sheets", FileKind.Folder);
                s.File(360, 100, "fabric-spec-sheets", FileKind.Folder);
                s.File(500, 100, "mde-spec-sheets", FileKind.Folder);

                s.Op("［新規作成］→［フォルダー］で entra-ad-spec-sheets を作る（英小文字とハイフン）");
                s.File(640, 100, Folder, FileKind.Folder);
                s.Mark(620, 92, 120, 92, "新しく作る", below: true);

                s.Op("名前の決まり：<対象>-spec-sheets。同じ形にそろえると、ビューアーで切り替えられる");
                s.Box(80, 380, 800, 70, "*-spec-sheets", Tone.Blue, "entra-ad-spec-viewer は Desktop\\Calude の下のこの名前のフォルダーを自動で探す（12 フォルダー・14 セット）");
            })
        .Ok(@"Desktop\Calude\entra-ad-spec-sheets がある")
        .Pit("日本語や空白の入ったフォルダー名にすると、URL やコマンドで扱いにくい")
        .Ref(@"entra-ad-spec-viewer\README.md「4. 読み込めるデータ」")

        .Step("3 つの HTML と共通の CSS のひな形を作る",
            "ファイル名の決まりに沿って 3 文書のひな形を作り、見た目は 1 つの CSS で共通にする。",
            s =>
            {
                s.Op("ファイル名の決まりに沿って 3 つの HTML を作る（番号で並び順を固定する）");
                s.Explorer(30, 30, 580, 230, $@"Desktop\Calude\{Folder}");
                s.File(60, 80, "01_technical_spec.html", FileKind.Html);
                s.File(200, 80, "02_parameter_sheet.html", FileKind.Html);
                s.File(340, 80, "03_source_list.html", FileKind.Html);

                s.Op("assets フォルダーに共通の style.css を置き、3 つから読み込む");
                s.File(480, 80, "assets", FileKind.Folder);
                s.File(480, 170, "style.css", FileKind.Css);
                s.Arrow(500, 160, 500, 132, null, Tone.Gray);

                s.Op("HTML の骨組みを書く（文書情報の表・目次・本文・脚注）");
                s.CodeWindow(30, 280, 580, 240, "01_technical_spec.html",
                    "<!DOCTYPE html>",
                    "<html lang=\"ja\"><head><meta charset=\"utf-8\">",
                    "<link rel=\"stylesheet\" href=\"assets/style.css\"></head>",
                    "<body><div class=\"doc\">",
                    "  <h1>Microsoft Entra ID / Active Directory 技術仕様書</h1>",
                    "  <table class=\"info\">…文書番号・版・参照日…</table>",
                    "  <h2>目次</h2> …",
                    "  <h2 id=\"c1\">第1章　本書の位置づけと読み方</h2> …",
                    "</div></body></html>");

                s.Op("ビューアーが読めるよう、章は h2、表は見出し行（th）付きにする決まりを守る");
                s.Box(640, 280, 290, 110, "ビューアーが読む決まり", Tone.Orange, "章 = div.doc > h2\n表 = 1 行目が見出し（th）\n出典 ID = S-01 形式");
                s.Table(640, 40, 290, [2.2f, 1f], ["ファイル名", "読まれ方"],
                    ["01_*technical_spec*", "仕様書"],
                    ["02_*parameter_sheet*", "パラメータ"],
                    ["03_*source_list*", "出典"]);
            })
        .Ok("3 つの HTML と assets\\style.css がある")
        .Pit("ファイル名の決まりから外れると、ビューアーで「見つからない」になる")
        .Pit("CSS を HTML ごとに書くと、直すときに 3 か所を直すことになる")
        .Ref(@"entra-ad-spec-viewer\README.md「4. 読み込めるデータ」（ファイル名の判別・版ごとの作りの違い）"));

    // 第 3 章 ---------------------------------------------------------------------
    private static void Sources(TrackBuilder t) => t.Chapter("出典を集める", c => c
        .Step("Microsoft Learn で一次情報を探す",
            "調べたい値（上限・既定値・期限）が書いてある Learn の記事を探す。",
            s =>
            {
                s.Op("learn.microsoft.com を開き、英語版（en-us）で検索する（日本語版は更新が遅れることがある）");
                s.Browser(30, 24, 900, 490, "learn.microsoft.com/en-us/search/?terms=entra service limits");
                s.Field(60, 90, 500, "検索", "Microsoft Entra service limits and restrictions");

                s.Op("検索結果から、製品のドキュメント（/entra/ など）の記事を選ぶ");
                s.Box(60, 140, 840, 64, "Service limits and restrictions - Microsoft Entra ID", Tone.Blue, "learn.microsoft.com/en-us/entra/identity/users/directory-service-limits-restrictions");
                s.Box(60, 214, 840, 50, "（ブログ）Entra ID の上限まとめ 2026", Tone.Gray);
                s.Stamp(820, 240, "使わない", Tone.Red);
                s.Click(400, 172);

                s.Op("記事のタイトル（原題）と URL を、調査メモの出典候補に控える");
                s.Table(60, 300, 840, [3f, 4f], ["原題", "URL"],
                    ["Service limits and restrictions - Microsoft Entra ID", "learn.microsoft.com/en-us/entra/identity/users/directory-service-…"]);

                s.Op("値の種類ごとに探す（上限 → Service limits、トークン → Configurable token lifetimes、同期 → Entra Connect …）");
                s.Bullets(60, 380, 840, 120,
                    "上限値 → Service limits and restrictions",
                    "トークン → Configurable Token Lifetimes",
                    "ロックアウト → Prevent Attacks Using Smart Lockout",
                    "同期 → Entra Connect: Prerequisites / Scheduler / Version release history");
            })
        .Ok("値の種類ごとに、根拠になる Learn の記事が見つかっている")
        .Pit("検索結果の上位がブログのことはよくある。URL が learn.microsoft.com で始まるかを見る")
        .Ref(@"entra-ad-spec-sheets\03_source_list.html（S-01〜S-47）")

        .Step("ページの本文を読み、値を抜き書きする",
            "記事の本文から、表や文章に書かれた値をそのまま抜き書きする。自分の言葉に言い換えない。",
            s =>
            {
                s.Op("記事を開き、値が書かれている表や段落を探す");
                s.Browser(30, 24, 560, 490, "learn.microsoft.com/en-us/entra/identity/users/directory-service-…");
                s.Text(50, 70, "Service limits and restrictions", 18, Tone.Neutral, true);
                s.Table(50, 110, 520, [2.2f, 2f], ["Category", "Limit"],
                    ["Tenants", "maximum of 500 tenants"],
                    ["Resources", "50,000（verified なら 300,000）"],
                    ["Conditional Access", "240 policies per tenant"]);

                s.Op("値・単位・条件（どこに適用されるか）をセットで抜き書きする");
                s.Mark(50, 136, 520, 26, "500（メンバー・ゲスト合計）", below: true);
                s.Win(610, 24, 320, 300, "抜き書きメモ", WinKind.Document);
                s.Bullets(620, 60, 300, 260,
                    "所属できるテナント数",
                    "  500 個（ユーザー単位）",
                    "オブジェクト クォータ",
                    "  50,000（検証済みドメインなし）",
                    "  300,000（あり）",
                    "条件付きアクセス",
                    "  240 ポリシー（テナント）");

                s.Op("英語の原文の言い回しも控えておく（あとで値を照合するときの手がかりになる）");
                s.Box(610, 350, 320, 80, "原文の語を残す", Tone.Orange, "\"maximum of 500\" のような語が、\n更新確認の値の照合で使われる");

                s.Op("どの出典から取った値かを、抜き書きの行ごとに必ず書く");
                s.Stamp(780, 470, "根拠つき");
            })
        .Ok("抜き書きの全行に、値・単位・適用範囲・出典がある")
        .Pit("「約」「最大」「推奨」の違いを落とさない。推奨 300／最大 2,500 のように両方書いてある値は両方とも抜き書きする")
        .Ref(@"02_parameter_sheet.html の ETN-001〜ETN-008（S-01 から抜き書き）")

        .Step("文書の更新日（ms.date）を記録する",
            "その記事がいつ書き換えられたかを記録する。あとで最新かどうかを判定する基準になる。",
            s =>
            {
                s.Op("記事の冒頭（タイトルの下）に出ている日付を見る");
                s.Browser(30, 24, 560, 300, "learn.microsoft.com/en-us/entra/identity/users/directory-service-…");
                s.Text(50, 70, "Service limits and restrictions", 18, Tone.Neutral, true);
                s.Text(50, 104, "07/29/2025 ・ 寄稿者 12 人", 13, Tone.Gray);
                s.Mark(46, 100, 200, 26, "記事の日付");

                s.Op("ページのソースで <meta name=\"ms.date\"> の値も確かめる（表示と同じ日付）");
                s.CodeWindow(30, 340, 560, 170, "view-source",
                    "<meta name=\"ms.date\" content=\"07/29/2026\" />",
                    "<meta name=\"updated_at\" content=\"2026-08-04 …\" />",
                    "<meta name=\"ms.service\" content=\"entra-id\" />");

                s.Op("ms.date（記事の日付）と updated_at（ページ再発行日）の 2 つを記録する");
                s.Table(610, 40, 320, [1.2f, 1.6f], ["項目", "値"],
                    ["ms.date", "+2026-07-29"],
                    ["updated_at", "2026-08-04"]);

                s.Op("出典一覧表には「2026-07-29（更新 2026-08-04）」のように 2 つとも書く");
                s.Box(610, 160, 320, 110, "2026-07-29\n（更新 2026-08-04）", Tone.Blue, "記事の日付（更新 再発行日）");
                s.Box(610, 300, 320, 120, "判定の基準は ms.date", Tone.Orange, "updated_at はテンプレートの変更などでも動くので、内容が変わったかの判断には使わない");
            })
        .Ok("採用した出典すべてに、記事の日付が控えてある")
        .Pit("updated_at だけを見て「更新された」と判断すると、内容が変わっていないページまで調べ直すことになる")
        .Ref(@"entra-ad-spec-viewer\README.md「3. 更新確認」（ms.date と updated_at の使い分け）")

        .Step("本文を取得できないときは「検索スニペット」扱いにする",
            "ページ本文を直接読めず、検索結果の抜粋でしか値を確かめられなかった出典は、そうと分かる印を付ける。",
            s =>
            {
                s.Op("本文が読めない例：ページが大きすぎる・表示に失敗する・PDF だけ");
                s.Browser(30, 24, 560, 200, "learn.microsoft.com/…/archive/…");
                s.Box(60, 90, 500, 90, "ページを表示できません", Tone.Red, "本文を直接は確かめられなかった");

                s.Op("検索結果の抜粋（スニペット）に値が出ていれば、それで値を確かめる");
                s.Box(30, 250, 560, 90, "検索結果のスニペット", Tone.Gray, "… The maximum number of … is 1,200 …");

                s.Op("出典一覧表の「取得方法」の列を「検索スニペット」にして区別する");
                s.Table(30, 370, 900, [0.6f, 3.6f, 1.2f, 1.2f], ["ID", "原題", "文書更新日", "取得方法"],
                    ["S-35", "（アーカイブ文書）…", "—", "?検索スニペット"],
                    ["S-36", "（アーカイブ文書）…", "—", "?検索スニペット"],
                    ["S-01", "Service limits and restrictions", "2026-07-29", "+本文取得"]);

                s.Op("採用方針に「設計に使う前に本文を直接確かめることを推奨」と書き添える");
                s.Box(620, 60, 310, 160, "スニペット由来は 4 件", Tone.Orange, "S-35・S-36・S-38・S-44\n表の「取得方法」で区別し、\n方針に注意書きを残す");
            })
        .Ok("取得方法の列が「本文取得」か「検索スニペット」のどちらかで埋まっている")
        .Pit("スニペットは前後の文脈が切れていて、条件を読み落としやすい。本文で確かめられるようになったら差し替える")
        .Ref(@"entra-ad-spec-sheets\03_source_list.html（検索スニペット由来の 4 件を明示）")

        .Step("出典に ID を振る（S-01・S-02 …）",
            "出典ごとに短い ID を振る。パラメータや本文からは、この ID で出典を指す。",
            s =>
            {
                s.Op("対象ごとにまとめて並べ、上から S-01、S-02 … と振る");
                s.Box(40, 50, 420, 80, "S-01 〜 S-26", Tone.Blue, "Microsoft Entra ID の出典");
                s.Box(500, 50, 420, 80, "S-27 〜 S-47", Tone.Purple, "Active Directory（Windows Server）の出典");

                s.Op("ID は 2 桁でそろえ、一度振った番号は変えない（ほかの文書から参照されるため）");
                s.Table(40, 170, 880, [0.6f, 4f], ["ID", "原題"],
                    ["S-01", "Service limits and restrictions - Microsoft Entra ID"],
                    ["S-02", "Configurable Token Lifetimes - Microsoft identity platform"],
                    ["S-04", "Prevent Attacks Using Smart Lockout"],
                    ["S-10", "Microsoft Entra Connect: Version release history"]);

                s.Op("出典を消すときも番号は詰めない（欠番にする）");
                s.Box(40, 380, 880, 70, "番号を詰めると、パラメータの出典 ID が全部ずれる", Tone.Red, "欠番は欠番のまま残す");
                s.Stamp(780, 480, "47 件");
            })
        .Ok("採用した出典すべてに S-xx の ID が付いている（全 47 件）")
        .Pit("ID を途中で振り直すと、パラメータシートと本文の参照が全部ずれる")
        .Ref(@"entra-ad-spec-sheets\03_source_list.html「2.1 Microsoft Entra ID（S-01 〜 S-26）」"));

    // 第 4 章 ---------------------------------------------------------------------
    private static void SourceList(TrackBuilder t) => t.Chapter("出典一覧表を作る", c => c
        .Step("「出典の採用方針」の節を書く",
            "第 1 章で決めた方針を、03_source_list.html の最初の節に書く。",
            s =>
            {
                s.Op("03_source_list.html を開き、文書情報の表の下に「1. 出典の採用方針」を書く");
                s.Browser(30, 24, 900, 490, $@"file:///C:/Users/…/Desktop/Calude/{Folder}/03_source_list.html");
                s.Text(60, 70, "1. 出典の採用方針", 18, Tone.Blue, true);

                s.Op("一次情報のみであること");
                s.Bullets(60, 106, 840, 30,
                    "一次情報のみ：Microsoft Learn および Microsoft 公式サイトの記載だけを採用した");

                s.Op("検索スニペット由来の出典があること（件数と ID）");
                s.Bullets(60, 136, 840, 30,
                    "検索スニペット由来の 4 件を明示：S-35・S-36・S-38・S-44。設計に使う前に本文の確認を推奨");

                s.Op("アーカイブ文書を使った理由");
                s.Bullets(60, 166, 840, 30,
                    "アーカイブ文書の扱い：S-31・S-36 は旧文書だが、現行の文書から参照されている");

                s.Op("採用しなかった第三者情報の例（→ パラメータシートでは未確認）");
                s.Bullets(60, 196, 840, 30,
                    "第三者情報を採用しなかった例：上限「244」（報道）、MachineAccountQuota の既定値 10 など");
                s.Stamp(780, 400, "第 1 節 完成");
            })
        .Ok("採用方針の節に 4 つの項目がある")
        .Ref(@"entra-ad-spec-sheets\03_source_list.html「1. 出典の採用方針」")

        .Step("出典一覧の表を作る",
            "出典 1 件を 1 行にし、ID・原題・文書更新日・取得方法・URL と主な参照箇所を並べる。",
            s =>
            {
                s.Op("「2. 出典一覧」の見出しと、対象ごとの小見出し（2.1 Entra ID、2.2 AD）を書く");
                s.Browser(30, 24, 900, 490, $@"file:///C:/Users/…/Desktop/Calude/{Folder}/03_source_list.html");
                s.Text(60, 66, "2. 出典一覧　　2.1 Microsoft Entra ID（S-01 〜 S-26）", 16, Tone.Blue, true);

                s.Op("表の列を ID・原題・文書更新日・取得方法・URL／主な参照箇所 にする");
                s.Table(50, 100, 860, [0.5f, 2.4f, 1.8f, 0.8f, 2.7f], ["ID", "原題", "文書更新日", "取得方法", "URL／主な参照箇所"]);

                s.Op("第 3 章で控えた内容を 1 行ずつ入れる");
                s.Table(50, 100, 860, [0.5f, 2.4f, 1.8f, 0.8f, 2.7f], ["ID", "原題", "文書更新日", "取得方法", "URL／主な参照箇所"],
                    ["S-01", "Service limits and restrictions", "2026-07-29（更新 08-04）", "本文取得", "…/directory-service-limits-restrictions"],
                    ["S-02", "Configurable Token Lifetimes", "2026-04-08", "本文取得", "…/configurable-token-lifetimes"],
                    ["S-03", "Self-service password reset policies", "2026-05-26", "本文取得", "…/concept-sspr-policy"],
                    ["S-04", "Prevent Attacks Using Smart Lockout", "2026-06-03", "本文取得", "…/howto-password-smart-lockout"]);

                s.Op("「主な参照箇所」に、その出典から取った値の要点を書く（どの値の根拠かが分かるように）");
                s.Box(50, 330, 860, 80, "S-04 の主な参照箇所", Tone.Blue, "しきい値 10（US Gov 3）、ロックアウト 60 秒、直近 3 ハッシュ追跡、オンプレ AD との設計指針");

                s.Op("URL の列は必ず埋める（ビューアーは URL 列の無い表を出典表として扱わない）");
                s.Mark(560, 100, 350, 120, "URL 列は必須");
            })
        .Ok("47 行すべてに URL がある")
        .Pit("URL 列を最後に置かなくてもよいが、見出しを「URL」を含む名前にする（ビューアーは見出しで列を探す）")
        .Ref(@"entra-ad-spec-viewer のテスト「出典の URL が 1 件も欠けていないこと」")

        .Step("「更新時の確認手順」を書く",
            "資料を最新に保つための手順を、資料自身の中に書いておく。",
            s =>
            {
                s.Op("「3. 更新時の確認手順」の見出しを書く");
                s.Browser(30, 24, 900, 490, $@"file:///C:/Users/…/Desktop/Calude/{Folder}/03_source_list.html");
                s.Text(60, 66, "3. 更新時の確認手順", 18, Tone.Blue, true);

                s.Op("手順を番号付きで書く");
                s.Bullets(60, 104, 840, 140,
                    "1. 本表の URL を開き、ページ冒頭の ms.date を確認する",
                    "2. 参照日 2026-09-19 より新しければ、数値・表現の差分を確認する",
                    "3. 差分があれば第II編の該当行を改訂し、第I編の本文と第19章にも反映する",
                    "4. 改訂履歴に出典 ID と変更前後の値を残す");

                s.Op("四半期ごとに必ず確認する出典を、理由とともに挙げる");
                s.Table(60, 270, 840, [1.4f, 4f], ["出典", "理由"],
                    ["S-01", "上限値の改定が頻繁"],
                    ["S-10", "12 か月ローリングでサポート期限が動く"],
                    ["S-27／S-29", "既定動作の変更が入る"],
                    ["S-22／S-23", "ライセンスと価格"],
                    ["S-17", "MFA 必須化の適用日と延期期限"]);
            })
        .Ok("確認手順と、四半期ごとに見る 5 件が書いてある")
        .Ref(@"entra-ad-spec-sheets\03_source_list.html「3. 更新時の確認手順」")

        .Step("「扱わなかった領域」と「表記・用語」を書く",
            "第 1 章で決めた範囲外の一覧と、製品名・価格・用語の書き方の決まりを書いて、出典一覧表を仕上げる。",
            s =>
            {
                s.Op("「4. 本書で扱わなかった領域」に、第 1 章の一覧を書く");
                s.Browser(30, 24, 900, 490, $@"file:///C:/Users/…/Desktop/Calude/{Folder}/03_source_list.html");
                s.Text(60, 66, "4. 本書で扱わなかった領域", 18, Tone.Blue, true);
                s.Bullets(60, 100, 840, 100,
                    "AD CS、AD FS の詳細構成、AD LDS、AD RMS",
                    "Global Secure Access、Verified ID、Permissions Management",
                    "Azure RBAC（Entra ロールとは別体系）");

                s.Op("「5. 表記・用語について」に、製品名の新旧の対応を書く");
                s.Text(60, 220, "5. 表記・用語について", 18, Tone.Blue, true);
                s.Table(60, 256, 840, [2f, 2f], ["本書の表記", "旧称"],
                    ["Microsoft Entra ID", "Azure Active Directory"],
                    ["Microsoft Entra Connect Sync", "Azure AD Connect"],
                    ["Microsoft Entra Domain Services", "Azure AD DS"]);

                s.Op("価格の通貨・地域や、「既定値」「設定可能範囲」の意味を定義する");
                s.Bullets(60, 400, 840, 80,
                    "価格は米国・USD 表示（日本円・EA／CSP の実売条件は含まない）",
                    "「既定値」は Microsoft が既定と明記した値。運用上の推奨値とは区別する");
                s.Stamp(800, 470, "出典一覧表 完成");
            })
        .Ok("03_source_list.html に 1〜5 節がそろっている")
        .Pit("製品名は改称が多い。旧称との対応を書かないと、古い資料と突き合わせたときに混乱する")
        .Ref(@"entra-ad-spec-sheets\03_source_list.html「4.」「5.」"));

    // 第 5 章 ---------------------------------------------------------------------
    private static void Parameters(TrackBuilder t) => t.Chapter("パラメータシートを作る", c => c
        .Step("区分と ID の付け方を決める",
            "値を区分（分野）に分け、区分ごとに 3 文字の略号を決める。パラメータ ID は「略号-通し番号」にする。",
            s =>
            {
                s.Op("Entra ID 側の区分を決める（9 区分）");
                s.Table(30, 40, 440, [0.6f, 3f, 0.6f], ["略号", "区分", "件数"],
                    ["ETN", "テナント・ディレクトリ基盤", "26"],
                    ["EID", "ユーザー・グループ・ロール", "25"],
                    ["EAU", "認証・パスワード・MFA", "32"],
                    ["ECA", "条件付きアクセス・トークン", "20"],
                    ["EAP", "アプリ・Microsoft Graph", "18"],
                    ["EGV", "ガバナンス・PIM・ログ", "24"],
                    ["EHY", "ハイブリッド同期", "37"],
                    ["EDS", "Entra Domain Services", "12"],
                    ["ELC", "ライセンス・価格", "17"]);

                s.Op("Active Directory 側の区分を決める（8 区分）");
                s.Table(490, 40, 440, [0.6f, 3f, 0.6f], ["略号", "区分", "件数"],
                    ["ADF", "フォレスト・機能レベル", "20"],
                    ["ADO", "オブジェクト・命名・上限", "22"],
                    ["ADR", "レプリケーション・サイト", "16"],
                    ["ADA", "認証・Kerberos・暗号", "22"],
                    ["ADL", "LDAP ポリシー・ポート", "22"],
                    ["ADP", "GPO・パスワード・LAPS", "16"],
                    ["ADS", "サービスアカウント", "12"],
                    ["ADM", "運用・復旧", "14"]);

                s.Op("パラメータ ID は「略号-3 桁の通し番号」にする（例 ETN-001、ECA-015）");
                s.Box(30, 420, 900, 80, "ETN-001", Tone.Blue, "略号で分野が分かり、番号は区分の中で 001 から振る（一度振ったら変えない）");
                s.Stamp(800, 380, "17 区分");
            })
        .Ok("17 区分と、それぞれの略号が決まっている")
        .Pit("区分が多すぎると探しにくく、少なすぎると 1 区分が長くなる。1 区分 10〜40 件を目安にする")
        .Ref(@"entra-ad-spec-sheets\02_parameter_sheet.html の区分フィルタ（17 区分）")

        .Step("表の列を決める",
            "すべての行で同じ列を持つ表にする。列の意味は表の上の「凡例」に書く。",
            s =>
            {
                s.Op("列を ID・パラメータ・既定値・設定可能範囲・上限・単位・適用スコープ・出典 の 7 つにする");
                s.Browser(30, 24, 900, 490, $@"file:///C:/Users/…/Desktop/Calude/{Folder}/02_parameter_sheet.html");
                s.Table(40, 70, 880, [0.8f, 2.6f, 1.2f, 2f, 0.6f, 1f, 0.6f],
                    ["ID", "パラメータ", "既定値", "設定可能範囲・上限", "単位", "適用スコープ", "出典"]);

                s.Op("「既定値」と「設定可能範囲」を分ける（変えられない上限は既定値を — にする）");
                s.Box(40, 160, 420, 90, "既定値", Tone.Blue, "何もしないときの値。\n明記が無ければ —");
                s.Box(500, 160, 420, 90, "設定可能範囲・上限", Tone.Green, "変えられる幅、または超えられない上限");

                s.Op("「適用スコープ」で、その値がどこに効くかを書く（ユーザー・テナント・フォレスト…）");
                s.Box(40, 280, 880, 60, "適用スコープ", Tone.Purple, "同じ「上限」でも、1 ユーザーごとか、テナント全体かで意味が変わる");

                s.Op("表の上に「凡例」として列の意味を書く");
                s.Table(40, 370, 880, [1f, 4f], ["凡例", "意味"],
                    ["列の意味", "ID／パラメータ／既定値／設定可能範囲・上限／単位／適用スコープ／出典（別冊の出典 ID）"]);
            })
        .Ok("7 列の見出しと凡例がある")
        .Pit("列の見出しの言葉を途中で変えない。ビューアーは見出し行から列の構成を読み取る")
        .Ref(@"entra-ad-spec-sheets\02_parameter_sheet.html「列の意味」")

        .Step("1 行ずつ値を記入し、出典 ID を付ける",
            "第 3 章の抜き書きを、区分ごとに 1 行 1 項目で入れていく。すべての行に出典 ID を付ける。",
            s =>
            {
                s.Op("区分の見出し行（ETN｜Microsoft Entra テナント・ディレクトリ基盤）を入れる");
                s.Browser(30, 24, 900, 490, $@"file:///C:/Users/…/Desktop/Calude/{Folder}/02_parameter_sheet.html");
                s.Box(40, 66, 880, 30, "ETN｜Microsoft Entra テナント・ディレクトリ基盤（26 件）", Tone.Blue);

                s.Op("抜き書きから 1 行ずつ入れる（値は原文のとおり、単位と範囲を分けて書く）");
                s.Table(40, 100, 880, [0.8f, 2.8f, 0.8f, 2.2f, 0.5f, 0.9f, 0.6f],
                    ["ID", "パラメータ", "既定値", "設定可能範囲・上限", "単位", "スコープ", "出典"],
                    ["ETN-001", "1 ユーザーが所属できるテナント数", "—", "500（メンバー・ゲスト合計）", "個", "ユーザー", "S-01"],
                    ["ETN-002", "1 ユーザーが作成できるテナント数", "—", "200", "個", "ユーザー", "S-01"],
                    ["ETN-003", "ライセンスベースのサブスクリプション数", "—", "300", "個", "テナント", "S-01"],
                    ["ETN-004", "管理ドメイン名の数", "—", "5,000", "個", "テナント", "S-01"],
                    ["ETN-005", "フェデレーションドメイン名の数", "—", "推奨 300／最大 2,500", "個", "テナント", "S-01"]);

                s.Op("出典の列には、別冊の出典 ID（S-01 など）を入れる。複数あれば S-01／S-05 のように並べる");
                s.Mark(840, 100, 80, 230, "必ず埋める");

                s.Op("区分の終わりまで入れたら、次の区分の見出し行へ進む（全 17 区分・355 行）");
                s.Box(40, 380, 880, 60, "355 パラメータ", Tone.Green, "17 区分をすべて埋めたら、件数を区分の見出しに書く");
            })
        .Ok("すべての行の出典の列が埋まっている")
        .Pit("「推奨」と「最大」を 1 つの数字にまとめない。両方書いてあるなら両方書く")
        .Pit("値を丸めない（50,000 を 5 万と書くと、あとの照合で原文と一致しなくなる）")
        .Ref(@"entra-ad-spec-sheets\02_parameter_sheet.html ETN-001〜005")

        .Step("「未確認」「変更不可」の印を付ける",
            "一次情報で確かめられなかった値と、利用者が変えられない値に、目で分かる印（バッジ）を付ける。",
            s =>
            {
                s.Op("一次情報で確かめられなかった値に「未確認」のバッジを付ける");
                s.Browser(30, 24, 900, 490, $@"file:///C:/Users/…/Desktop/Calude/{Folder}/02_parameter_sheet.html");
                s.Table(40, 70, 880, [0.8f, 3f, 2.4f, 1f, 0.6f],
                    ["ID", "パラメータ", "既定値", "印", "出典"],
                    ["ADO-022", "ms-DS-MachineAccountQuota", "10（実環境で実値を確認）", "!未確認", "—"],
                    ["ETN-006", "新規テナントの一時オブジェクト上限", "600（自動適用・自動解除）", "?変更不可", "S-01"],
                    ["ETN-007", "オブジェクト クォータ（ドメインなし）", "50,000（サポート依頼で拡張）", "", "S-01"]);

                s.Op("利用者の操作では変えられない値に「変更不可」のバッジを付ける");
                s.Mark(712, 120, 120, 30, "変更不可", below: true);

                s.Op("件数を数えて、文書情報に書く（未確認 5 件・変更不可 13 件）");
                s.Box(40, 260, 420, 80, "未確認　5 件", Tone.Red, "採用前に実測または公式で再確認");
                s.Box(500, 260, 420, 80, "変更不可　13 件", Tone.Orange, "設計で回避するしかない値");

                s.Op("バッジは HTML の class（badge）で付け、CSS で色を付ける");
                s.CodeWindow(40, 370, 880, 110, "02_parameter_sheet.html",
                    "<td><span class=\"badge warn\">未確認</span></td>",
                    "<td><span class=\"badge fixed\">変更不可</span></td>");
            })
        .Ok("未確認 5 件・変更不可 13 件に印がある")
        .Pit("未確認の値を消してしまうと、「調べていない」のと区別できなくなる。印を付けて残す")
        .Ref(@"entra-ad-spec-viewer のテスト（未確認 5 件・変更不可 13 件を確認）")

        .Step("「この表の使い方」と絞り込み機能を付ける",
            "355 行から目的の値をすぐ探せるよう、使い方の説明と、区分・キーワードの絞り込みを付ける。",
            s =>
            {
                s.Op("表の上に「この表の使い方」を書く");
                s.Browser(30, 24, 900, 490, $@"file:///C:/Users/…/Desktop/Calude/{Folder}/02_parameter_sheet.html");
                s.Text(50, 66, "この表の使い方", 16, Tone.Blue, true);
                s.Bullets(50, 94, 860, 100,
                    "区分フィルタで対象を絞り、キーワード検索で行を特定する",
                    "設計書にはパラメータ ID を根拠として書く（例：ECA-015 の 5 分スキューを考慮）",
                    "未確認の行は、実測または公式での再確認のあとで採用する");

                s.Op("区分の選択とキーワード欄を置く（JavaScript で行を絞る）");
                s.Field(50, 220, 300, "区分", "ECA｜条件付きアクセス・トークン");
                s.Field(380, 220, 300, "キーワード", "スキュー");
                s.Text(710, 224, "1 / 355 件", 15, Tone.Green, true);

                s.Op("試しに絞り込み、該当行だけが残ることを確かめる");
                s.Table(50, 270, 860, [0.8f, 3f, 0.6f, 2.6f, 0.5f, 0.6f],
                    ["ID", "パラメータ", "既定値", "設定可能範囲・上限", "単位", "出典"],
                    ["ECA-015", "サインイン頻度「毎回」のクロックスキュー", "5", "5 分以内に MFA 済みなら再要求しない", "分", "S-18"]);
                s.Stamp(780, 420, "すぐ探せる");
            })
        .Ok("区分とキーワードで行が絞り込める")
        .Pit("スクリプトが外部のファイルに頼ると、ファイル 1 つで開いたときに動かない。HTML の中に書く")
        .Ref(@"entra-ad-spec-sheets\02_parameter_sheet.html（区分フィルタとキーワード検索）"));

    // 第 6 章 ---------------------------------------------------------------------
    private static void Spec(TrackBuilder t) => t.Chapter("技術仕様書を書く", c => c
        .Step("章立てを決める",
            "仕組みの説明を、全体 → 部分 → 時間軸 → 制約の順に並べる。最初と最後の章は決まった役割にする。",
            s =>
            {
                s.Op("第 1 章を「本書の位置づけと読み方」、第 2 章を「全体アーキテクチャ」にする");
                s.Bullets(40, 40, 440, 460,
                    "第1章　本書の位置づけと読み方",
                    "第2章　全体アーキテクチャ（2 つのディレクトリ）",
                    "第3章　AD DS 論理構造",
                    "第4章　AD DS 物理構造",
                    "第5章　AD DS データストア",
                    "第6章　AD DS 認証と通信",
                    "第7章　AD DS ポリシー",
                    "第8章　AD DS アカウント",
                    "第9章　AD DS 運用",
                    "第10章　Windows Server 2025 の変更点");

                s.Op("各論の章を、オンプレミス（AD DS）→ クラウド（Entra ID）→ ハイブリッドの順に並べる");
                s.Bullets(490, 40, 440, 300,
                    "第11章　Entra ID のアーキテクチャ",
                    "第12章　Entra ID の認証",
                    "第13章　条件付きアクセス・トークン",
                    "第14章　ロール・ID ガバナンス",
                    "第15章　監視・ログ・ID Protection",
                    "第16章　ハイブリッド ID",
                    "第17章　Domain Services と AD 最小化",
                    "第18章　ライセンスとコスト構造");

                s.Op("後ろの 2 章を「時間軸で管理すべき確定事項」と「制約事項・未確認事項」にする");
                s.Bullets(490, 340, 440, 60,
                    "*第19章　時間軸で管理すべき確定事項",
                    "*第20章　制約事項・未確認事項");
                s.Stamp(700, 460, "全 20 章");
            })
        .Ok("20 章の章立てが決まり、目次に並んでいる")
        .Pit("製品の機能一覧の順に章を並べると、設計の順番と合わず読みにくい。全体 → 部分の順にする")
        .Ref(@"entra-ad-spec-sheets\01_technical_spec.html の目次（第1章〜第20章）")

        .Step("本文を書く（段落・表・注意ボックス・根拠の ID）",
            "各章を段落と表で書き、大事な注意は注意ボックスで目立たせる。値を書くときは必ずパラメータ ID か出典 ID を添える。",
            s =>
            {
                s.Op("章の見出し（h2）と節の見出し（h3）を書く");
                s.Browser(30, 24, 900, 490, $@"file:///C:/Users/…/Desktop/Calude/{Folder}/01_technical_spec.html");
                s.Text(50, 64, "第2章　全体アーキテクチャ ― 2 つのディレクトリの関係", 18, Tone.Blue, true);

                s.Op("段落で考え方を説明する");
                s.Lines(50, 100, 860, 50, LinesStyle.Plain, 14,
                    "AD DS と Entra ID は「同じ製品の新旧」ではなく、別のプロトコル体系・別の管理モデルを持つ",
                    "2 つのディレクトリである。両者の差を曖昧にしたまま設計すると、ハイブリッド構成で破綻する。");

                s.Op("比べる内容は表にする");
                s.Table(50, 160, 860, [1f, 3f, 3f], ["観点", "AD DS（オンプレミス）", "Microsoft Entra ID（クラウド）"],
                    ["構造", "フォレスト＞ドメイン＞OU の階層", "フラット。グループと管理単位でスコープ"],
                    ["主プロトコル", "Kerberos・NTLM・LDAP（389/636）", "OAuth 2.0・OIDC・SAML・Graph（REST）"]);

                s.Op("見落とすと困る点は注意ボックスにする");
                s.Box(50, 290, 860, 70, "⚠ 注意", Tone.Orange, "Entra ロールと Azure RBAC は別体系。本書は Entra ロールのみを扱う");

                s.Op("値を書くときは根拠の ID を添える（本文 → パラメータ ID → 出典 ID とたどれる）");
                s.Lines(50, 380, 860, 30, LinesStyle.Plain, 14,
                    "*条件付きアクセスのポリシーはテナントあたり 240 まで（ETN-0xx ／ S-01）。");
                s.Arrow(200, 420, 200, 450, null, Tone.Blue);
                s.Box(120, 452, 200, 40, "パラメータ ID", Tone.Green);
                s.Arrow(322, 472, 378, 472, null, Tone.Blue);
                s.Box(380, 452, 200, 40, "出典 ID", Tone.Orange);
            })
        .Ok("値を書いた箇所すべてに、パラメータ ID か出典 ID がある")
        .Pit("本文とパラメータシートに同じ値を別々に書くと、片方だけ直して食い違う。本文はパラメータ ID を指す書き方を基本にする")
        .Ref(@"entra-ad-spec-sheets\01_technical_spec.html 第2章（観点の比較表）")

        .Step("時間軸で管理すべき期日の章を書く",
            "サポート終了日・必須化の日付など、期日のある事項を 1 つの章に年表としてまとめる。",
            s =>
            {
                s.Op("第 19 章に、期日のある事項を日付の順に表にする");
                s.Browser(30, 24, 900, 490, $@"file:///C:/Users/…/Desktop/Calude/{Folder}/01_technical_spec.html");
                s.Text(50, 64, "第19章　時間軸で管理すべき確定事項（2025〜2027）", 18, Tone.Blue, true);
                s.Table(50, 100, 860, [1.2f, 4f, 0.8f], ["期日", "事項", "出典"],
                    ["2026-09-30", "Entra Connect の必須アップグレード（2.5.79.0 以降）", "S-05"],
                    ["（12 か月）", "Entra Connect 2.x の各版はリリースから 12 か月でサポート終了", "S-10"],
                    ["…", "MFA 必須化の適用日と延期期限", "S-17"]);

                s.Op("日付は YYYY-MM-DD の形でそろえる（ビューアーが期日として拾える形）");
                s.Mark(50, 125, 160, 26, "YYYY-MM-DD", below: true);

                s.Op("「12 か月ローリング」のような相対的な期限は、計算のしかたを書き添える");
                s.Box(50, 260, 860, 70, "相対的な期限はビューアーが拾えない", Tone.Orange, "「リリース日 + 12 か月」のように基準日と計算を本文に書く");

                s.Op("ビューアーの ① 概要では、本日から 30 日以内は赤、120 日以内は黄で表示される");
                s.Box(50, 360, 420, 60, "30 日以内", Tone.Red, "すぐ対応が要る");
                s.Box(490, 360, 420, 60, "120 日以内", Tone.Orange, "計画に入れる");
            })
        .Ok("期日のある事項が第 19 章に日付順で並んでいる")
        .Pit("期日を本文のあちこちに散らすと、見落とす。必ず第 19 章にも集める")
        .Ref(@"entra-ad-spec-viewer ① 概要「期日のある記述の一覧」")

        .Step("制約事項・未確認事項の章をまとめる",
            "第 20 章に、設計上の制約と、確かめられなかった事項を一覧にする。読み手が採用前に何を確かめるべきかを示す。",
            s =>
            {
                s.Op("製品の制約（変更不可の値・非対応の構成）を表にする");
                s.Browser(30, 24, 900, 490, $@"file:///C:/Users/…/Desktop/Calude/{Folder}/01_technical_spec.html");
                s.Text(50, 64, "第20章　制約事項・未確認事項", 18, Tone.Blue, true);
                s.Table(50, 100, 860, [3f, 3f], ["制約", "影響と対応"],
                    ["Entra Connect は RODC・Server Core 非対応", "書き込み可能 DC のある完全な Windows Server に置く"],
                    ["1 テナントに同期サーバーは 1 台（＋ステージング）", "冗長化はステージング サーバーで行う"]);

                s.Op("未確認事項を一覧にする（パラメータシートの「未確認」と同じ 5 件）");
                s.Table(50, 230, 860, [1f, 3.4f, 1.6f], ["ID", "未確認の事項", "確かめ方"],
                    ["!ADO-022", "ms-DS-MachineAccountQuota の既定値 10", "実環境で実値を確認"],
                    ["!ADS-003", "gMSA のパスワード更新間隔 30 日", "msDS-ManagedPasswordInterval"],
                    ["!ADR-010", "KCC のトポロジ生成間隔 15 分", "公式ページで数値を確認"]);

                s.Op("表の最後に「確かめ方」を書き、読み手が次に何をすればよいかを示す");
                s.Mark(616, 230, 294, 110, "次の行動を書く", below: true);
            })
        .Ok("第 20 章の未確認事項の数が、パラメータシートの未確認の数と同じ")
        .Ref(@"entra-ad-spec-sheets\01_technical_spec.html 第20章"));

    // 第 7 章 ---------------------------------------------------------------------
    private static void Consistency(TrackBuilder t) => t.Chapter("3 点の整合を確かめる", c => c
        .Step("パラメータの出典 ID がすべて出典一覧にあるかを確かめる",
            "パラメータシートの出典の列に書いた ID が、出典一覧表に必ずあることを確かめる。",
            s =>
            {
                s.Op("パラメータシートの出典の列に出てくる ID を、重なりなく書き出す");
                s.Box(40, 50, 260, 300, "パラメータの出典 ID", Tone.Green, "S-01　S-02　S-03\nS-04　S-05　S-06\n…\nS-46　S-47");

                s.Op("出典一覧表の ID を書き出す");
                s.Box(660, 50, 260, 300, "出典一覧表の ID", Tone.Orange, "S-01 〜 S-47\n（47 件）");

                s.Op("左にあって右に無い ID が 0 件であることを確かめる");
                s.Arrow(302, 200, 658, 200, "すべて見つかるか", Tone.Blue);
                s.Box(340, 240, 280, 70, "見つからない ID", Tone.Green, "0 件");

                s.Op("ビューアーのテストでも同じことを自動で確かめている");
                s.TermBlock(40, 380, 880, 120,
                    @"> dotnet test tests\SpecViewer.Tests --filter EntraAd",
                    "+合格: パラメータの出典 ID がすべて出典一覧に存在する",
                    "+成功!   -失敗: 0、合格: …");
            })
        .Ok("見つからない出典 ID が 0 件")
        .Pit("出典を欠番にしたのにパラメータ側が古い ID のままだと、根拠がたどれない行が生まれる")
        .Ref(@"entra-ad-spec-viewer のテスト（パラメータの出典 ID がすべて出典一覧に存在すること）")

        .Step("本文とパラメータの値が食い違っていないかを確かめる",
            "技術仕様書の本文に書いた値と、パラメータシートの値を突き合わせる。",
            s =>
            {
                s.Op("本文の中の数字を含む文を拾い出す");
                s.Box(40, 50, 420, 120, "技術仕様書（第13章）", Tone.Blue, "「条件付きアクセスのポリシーは\nテナントあたり 240 まで」");

                s.Op("同じ事項のパラメータ行を探す");
                s.Box(500, 50, 420, 120, "パラメータシート", Tone.Green, "条件付きアクセス ポリシー数\n上限 240／テナント／S-01");

                s.Op("値・単位・適用範囲が一致することを確かめる");
                s.Arrow(462, 110, 498, 110, "一致", Tone.Green);
                s.Stamp(480, 220, "一致");

                s.Op("食い違っていたら、出典の本文を読み直して正しいほうに両方をそろえる");
                s.Box(40, 280, 880, 80, "食い違いの例", Tone.Red, "本文は旧い上限、パラメータは新しい上限 → 出典（S-01）を読み直し、両方を新しい値に");
                s.Box(40, 380, 880, 60, "そろえたら改訂履歴に残す", Tone.Gray, "出典 ID・変更前・変更後・日付");
            })
        .Ok("本文に出てくる値が、すべてパラメータシートと一致する")
        .Pit("報道で見た新しい値（例：244）に本文だけを書き換えない。一次情報で確かめるまでは未確認のまま")
        .Ref(@"entra-ad-spec-sheets\03_source_list.html（「244」を採用しなかった例）")

        .Step("件数をそろえて記載する",
            "章・表・パラメータ・区分・出典・未確認・変更不可の件数を数え、各文書と README に同じ数を書く。",
            s =>
            {
                s.Op("7 つの件数を数える");
                s.Table(40, 50, 440, [2f, 1f], ["項目", "件数"],
                    ["章", "20"],
                    ["表", "22"],
                    ["パラメータ", "355"],
                    ["区分", "17"],
                    ["出典", "47"],
                    ["未確認", "5"],
                    ["変更不可", "13"]);

                s.Op("パラメータシートの文書情報（収録件数）に書く");
                s.Box(520, 50, 400, 70, "02 の文書情報", Tone.Green, "17 区分・355 パラメータ");

                s.Op("出典一覧表の文書情報（収録件数）に書く");
                s.Box(520, 140, 400, 70, "03 の文書情報", Tone.Orange, "47 件（Learn 46 件、公式価格ページ 1 件）");

                s.Op("README の補足にも同じ件数を書く");
                s.Box(520, 230, 400, 70, "README.md", Tone.Gray, "技術仕様書 20 章／パラメータ 355 行（17 区分）／出典 47 件");

                s.Op("数え直しはビューアーの ① 概要の件数カードでもできる（第 9 章）");
                s.Stamp(760, 400, "件数一致");
            })
        .Ok("各文書・README の件数がすべて同じ")
        .Pit("行を足したのに件数を直し忘れることが多い。仕上げの最後に必ず数え直す")
        .Ref(@"entra-ad-spec-sheets\README.md「補足」"));

    // 第 8 章 ---------------------------------------------------------------------
    private static void Package(TrackBuilder t) => t.Chapter("一式として仕上げる", c => c
        .Step("入口の index.html を作る",
            "3 文書への入口になるページを作る。ここを開けば、どれから読めばよいかが分かるようにする。",
            s =>
            {
                s.Op("index.html を作り、資料のタイトルと一言の説明を書く");
                s.Browser(30, 24, 900, 490, $@"file:///C:/Users/…/Desktop/Calude/{Folder}/index.html");
                s.Text(60, 70, "Microsoft Entra ID / Active Directory 技術仕様書・パラメータシート 一式", 18, Tone.Neutral, true);
                s.Text(60, 104, "Microsoft の一次情報だけを根拠に整理した成果物です。", 14, Tone.Gray);

                s.Op("3 文書へのリンクを、読む順番に並べる");
                s.Box(60, 150, 260, 110, "第I編", Tone.Blue, "技術仕様書\n01_technical_spec.html");
                s.Box(340, 150, 260, 110, "第II編", Tone.Green, "パラメータシート\n02_parameter_sheet.html");
                s.Box(620, 150, 260, 110, "別冊", Tone.Orange, "出典一覧表\n03_source_list.html");
                s.Arrow(322, 205, 338, 205);
                s.Arrow(602, 205, 618, 205);

                s.Op("Word・Excel 版へのリンクと、参照日・注意書きを添える");
                s.Lines(60, 290, 820, 80, LinesStyle.Plain, 14,
                    "Word 版：EAD-SPEC-2026-01_技術仕様書.docx　Excel 版：EAD-PARAM-2026-01_パラメータシート.xlsx",
                    "参照日 2026-09-19。利用時は最新の公式ドキュメントで確認してください。");
                s.Stamp(780, 440, "入口ができた");
            })
        .Ok("index.html から 3 文書と Word・Excel 版が開ける")
        .Ref(@"entra-ad-spec-sheets\index.html")

        .Step("Word・Excel 版を作る",
            "HTML を開けない人や、印刷・回覧したい人のために、技術仕様書を Word、パラメータシートを Excel にする。",
            s =>
            {
                s.Op("技術仕様書を Word（.docx）にする（見出しのスタイルを章・節に合わせる）");
                s.File(80, 80, "EAD-SPEC-2026-01_技術仕様書.docx", FileKind.Docx);
                s.Arrow(180, 100, 300, 100, "見出し 1 = 章", Tone.Blue);
                s.Win(320, 40, 600, 160, "EAD-SPEC-2026-01_技術仕様書.docx - Word", WinKind.Document);
                s.Bullets(336, 76, 570, 120, "第1章　本書の位置づけと読み方", "第2章　全体アーキテクチャ", "…（20 章）");

                s.Op("パラメータシートを Excel（.xlsx）にする（1 行 = 1 パラメータ、見出し行を固定、フィルター付き）");
                s.File(80, 280, "EAD-PARAM-2026-01_パラメータシート.xlsx", FileKind.Xlsx);
                s.Arrow(180, 300, 300, 300, "フィルター", Tone.Green);
                s.Win(320, 240, 600, 200, "EAD-PARAM-2026-01_パラメータシート.xlsx - Excel", WinKind.Document);
                s.Table(330, 276, 580, [0.9f, 2.6f, 1.4f, 0.6f], ["ID ▼", "パラメータ ▼", "上限 ▼", "出典 ▼"],
                    ["ETN-001", "所属できるテナント数", "500", "S-01"],
                    ["ETN-002", "作成できるテナント数", "200", "S-01"]);

                s.Op("ファイル名は文書番号から始める（どの版かがファイル名で分かる）");
                s.Stamp(780, 480, "配布用ができた");
            })
        .Ok("docx と xlsx の中身が HTML と同じ件数")
        .Pit("Word・Excel を直接直すと、HTML と食い違う。直すのは HTML（正本）で、Word・Excel は作り直す")
        .Ref(@"entra-ad-spec-sheets（EAD-SPEC-2026-01_技術仕様書.docx・EAD-PARAM-2026-01_パラメータシート.xlsx）")

        .Step("README.md を書く",
            "フォルダーを開いた人が、何が入っていて、どれを開けばよいかを 1 枚で分かるようにする。",
            s =>
            {
                s.Op("1 行目にタイトル、続けて何の資料かを書く");
                s.BigEditor($@"{Folder}\README.md");
                s.BigCode(1,
                    "# Microsoft Entra ID / Active Directory 技術仕様書・パラメータシート",
                    "",
                    "Entra ID と Active Directory の仕様を、Microsoft の一次情報だけを根拠に",
                    "整理した成果物です。");

                s.Op("「収録ファイル」の表を書く（ファイル・形式・内容）");
                s.BigCode(5,
                    "",
                    "## 収録ファイル",
                    "",
                    "| ファイル | 形式 | 内容 |",
                    "| --- | --- | --- |",
                    "| `01_technical_spec.html` | HTML | 第I編 技術仕様書 |",
                    "| `02_parameter_sheet.html` | HTML | 第II編 パラメータシート |",
                    "| `03_source_list.html` | HTML | 別冊 出典一覧表 |");

                s.Op("「補足」に件数と、読むためのビューアーがあることを書く");
                s.BigCode(13,
                    "",
                    "## 補足",
                    "",
                    "- 技術仕様書 20 章／パラメータ 355 行（17 区分）／出典 47 件。",
                    "- この成果物を読むためのビューアーが別リポジトリ `entra-ad-spec-viewer` にあります。");

                s.Op("最後に「作成時点の内容である」注意書きを入れる");
                s.Side(60, 120, "注意書き", "記載は作成時点の内容のため、利用時は最新の公式ドキュメントで確認してください");
                s.Stamp(790, 300, "一式完成");
            })
        .Ok("README の件数が各文書と同じ")
        .Ref(@"entra-ad-spec-sheets\README.md"));

    // 第 9 章 ---------------------------------------------------------------------
    private static void Viewer(TrackBuilder t) => t.Chapter("ビューアーで読み込んで確かめる", c => c
        .Step("ビューアーを起動してフォルダーを開く",
            "調査結果ビューアー（SpecViewer）で、作った 3 点セットが正しく読めるかを確かめる。",
            s =>
            {
                s.Op("デスクトップの「調査結果ビューアー」をダブルクリックする（または entra-ad-spec-viewer\\起動.cmd）");
                s.File(60, 60, "調査結果ビューアー", FileKind.Exe);
                s.Click(80, 80, "ダブルクリック");
                s.Text(140, 70, "初回は自動でビルドしてから起動する", 13, Tone.Gray);

                s.Op("［ファイル］→［フォルダーを開く］で entra-ad-spec-sheets を選ぶ（既定でこのフォルダーが開く）");
                s.Win(30, 130, 900, 390, "調査結果ビューアー - entra-ad-spec-sheets", WinKind.Viewer);
                s.Box(40, 162, 110, 30, "① 概要", Tone.Purple);
                s.Box(154, 162, 120, 30, "② 技術仕様書", Tone.Gray);
                s.Box(278, 162, 110, 30, "③ パラメータ", Tone.Gray);
                s.Box(392, 162, 90, 30, "④ 出典", Tone.Gray);
                s.Box(486, 162, 110, 30, "⑤ 横断検索", Tone.Gray);
                s.Box(600, 162, 130, 30, "⑥ 更新確認", Tone.Gray);

                s.Op("フォルダーの切り替え欄に、ほかの *-spec-sheets も並ぶことを確かめる");
                s.Field(740, 166, 180, "", "entra-ad-spec-sheets ▼");
                s.Menu(740, 196, 2, "configmgr-spec-sheets", "dynamics365-spec-sheets", "entra-ad-spec-sheets", "fabric-spec-sheets", "intune-spec-sheets");

                s.Op("読み込みでエラーが出なければ、ファイル名と HTML の決まりが守れている");
                s.Stamp(400, 360, "読み込めた");
            })
        .Ok("タブ ①〜⑥ が開き、エラーが出ない")
        .Pit("「技術仕様書が見つかりません」と出たら、ファイル名が 01_*technical_spec*.html の形かを確かめる")
        .Ref(@"entra-ad-spec-viewer\README.md「1. 動かし方」")

        .Step("① 概要で件数と期日を確かめる",
            "件数カードが第 7 章で数えた数と同じか、期日の一覧に第 19 章の日付が並んでいるかを見る。",
            s =>
            {
                s.Op("① 概要の件数カードを見る");
                s.Win(30, 24, 900, 492, "調査結果ビューアー - entra-ad-spec-sheets", WinKind.Viewer);
                s.Box(50, 64, 130, 70, "20", Tone.Blue, "章");
                s.Box(190, 64, 130, 70, "22", Tone.Blue, "表");
                s.Box(330, 64, 130, 70, "355", Tone.Green, "パラメータ");
                s.Box(470, 64, 130, 70, "5", Tone.Red, "未確認");
                s.Box(610, 64, 130, 70, "13", Tone.Orange, "変更不可");
                s.Box(750, 64, 160, 70, "47", Tone.Purple, "出典");

                s.Op("第 7 章で数えた件数と同じであることを確かめる");
                s.Stamp(480, 170, "件数一致");

                s.Op("「期日のある記述の一覧」に、本日からの残り日数が出ることを確かめる（30 日以内は赤、120 日以内は黄）");
                s.Table(50, 210, 860, [1.1f, 0.9f, 4f, 1f], ["期日", "残り", "記述", "章"],
                    ["!2026-10-31", "!12 日", "（期日のある記述の例）", "第19章"],
                    ["?2027-01-15", "?88 日", "（期日のある記述の例）", "第19章"],
                    ["2027-06-30", "254 日", "（期日のある記述の例）", "第19章"]);

                s.Op("赤・黄の行は、資料の更新か利用者への周知が要る");
                s.Box(50, 380, 860, 70, "期日は資料の鮮度の目安", Tone.Orange, "期日を過ぎた記述が残っていたら、第 10 章の手順で最新化する");
            })
        .Ok("件数カードの数が文書の記載と同じ")
        .Pit("期日の一覧に出ないときは、日付の書き方（YYYY-MM-DD か YYYY 年 M 月 D 日）を確かめる")
        .Ref(@"entra-ad-spec-viewer\build\screenshots\10_概要_これからの期日.png")

        .Step("② 技術仕様書・③ パラメータ・④ 出典を確かめる",
            "3 文書が崩れずに表示されるか、未確認の絞り込みと出典の逆引きができるかを確かめる。",
            s =>
            {
                s.Op("② 技術仕様書で、目次から章を選び、表と注意ボックスが崩れていないかを見る");
                s.Win(30, 24, 900, 492, "調査結果ビューアー - ② 技術仕様書", WinKind.Viewer);
                var tree = s.Tree(40, 60, 240, 440,
                    "第1章　本書の位置づけ",
                    "第2章　全体アーキテクチャ",
                    "*第5章　AD DS データストア",
                    "第13章　条件付きアクセス",
                    "第19章　時間軸",
                    "第20章　制約・未確認");
                var b1 = s.Box(300, 60, 610, 120, "第5章　AD DS データストア", Tone.Blue, "段落・表・注意ボックスを再現して表示");

                s.Op("③ パラメータで［未確認のみ］にチェックし、5 件だけになることを確かめる");
                s.Close(tree, b1);
                s.CheckBox(50, 70, "未確認のみ", true);
                s.Text(200, 68, "5 / 355 件", 16, Tone.Red, true);
                s.Table(50, 100, 860, [0.9f, 3f, 2f, 0.7f], ["ID", "パラメータ", "設定可能範囲・上限", "出典"],
                    ["!ADO-022", "ms-DS-MachineAccountQuota", "10", "—"],
                    ["!ADR-010", "KCC のトポロジ生成間隔", "15 分", "—"],
                    ["!ADP-009", "パスワード履歴／最短使用期間／複雑さ", "24 個／1 日／有効", "—"],
                    ["!ADS-003", "gMSA のパスワード更新間隔", "30 日", "—"]);

                s.Op("④ 出典で 1 件選び、「この出典を根拠にしているパラメータ」の逆引きが出ることを確かめる");
                s.Box(50, 240, 860, 90, "S-01　Service limits and restrictions", Tone.Orange, "根拠にしているパラメータ：ETN-001・ETN-002・ETN-003・ETN-004・ETN-005 …");

                s.Op("出典をダブルクリックすると既定のブラウザーで原典が開く");
                s.Click(400, 285, "ダブルクリック");
                s.Stamp(780, 440, "表示 OK");
            })
        .Ok("未確認のみで 5 件、出典の逆引きが出る")
        .Pit("表が崩れて見えるときは、HTML の表の見出し行（th）が抜けていることが多い")
        .Ref(@"entra-ad-spec-viewer\build\screenshots（06_技術仕様書_第5章・08_パラメータ_未確認のみ）")

        .Step("⑤ 横断検索で表記の揺れを探す",
            "3 文書をまとめて検索し、同じものの書き方がそろっているか（表記の揺れ）を確かめる。",
            s =>
            {
                s.Op("⑤ 横断検索で「Connect」と検索する（空白で区切ると AND 検索）");
                s.Win(30, 24, 900, 492, "調査結果ビューアー - ⑤ 横断検索", WinKind.Viewer);
                s.Field(50, 74, 500, "検索", "Connect Sync");

                s.Op("結果に 3 文書の該当箇所が並ぶ");
                s.Table(50, 120, 860, [1.2f, 1.2f, 4f], ["文書", "場所", "該当箇所"],
                    ["技術仕様書", "第16章", "Microsoft Entra Connect Sync の同期サイクルは 30 分"],
                    ["パラメータ", "EHY-0xx", "Entra Connect Sync の同期間隔"],
                    ["?出典", "S-06", "Microsoft Entra Connect Sync: Scheduler"],
                    ["?技術仕様書", "第2章", "Azure AD Connect（旧称）…"]);

                s.Op("旧称（Azure AD Connect など）が残っていたら、第 4 章の表記の決まりに合わせて直す");
                s.Mark(50, 216, 860, 26, "旧称が残っている", below: true);

                s.Op("結果をダブルクリックすると、その章・パラメータ・出典へジャンプする");
                s.Click(500, 229, "ダブルクリック");
            })
        .Ok("製品名・用語の表記が 3 文書でそろっている")
        .Ref(@"entra-ad-spec-viewer\build\screenshots\09_横断検索_結果.png"));

    // 第 10 章 --------------------------------------------------------------------
    private static void Update(TrackBuilder t) => t.Chapter("最新情報に合わせて更新する", c => c
        .Step("⑥ 更新確認で、出典の最新の日付を取得する",
            "出典の URL を Microsoft Learn から取り直し、資料に書いた更新日と今の記事の日付を突き合わせる。",
            s =>
            {
                s.Op("⑥ 更新確認（MS Learn）タブを開き、待ち時間（既定 400 ms）を確かめる");
                s.Win(30, 24, 900, 492, "調査結果ビューアー - ⑥ 更新確認（MS Learn）", WinKind.Viewer);
                s.Field(50, 74, 160, "1 件ごとの待ち時間", "400 ms");

                s.Op("［最新情報を取得］を押す（このときだけ通信する。1 出典 1 リクエスト）");
                s.Button(240, 74, 160, "最新情報を取得", true);
                s.Click(320, 89);
                s.Bar(420, 76, 490, "取得中 47 件");

                s.Op("出典ごとに「記事の日付（ms.date）」「再発行日（updated_at）」が取得される");
                s.Table(50, 120, 860, [0.6f, 2.4f, 1.8f, 1f, 1f, 1f], ["ID", "原題", "資料の記載", "ms.date", "updated_at", "状態"],
                    ["S-01", "Service limits and restrictions", "2026-07-29（更新 08-04）", "2026-07-29", "2026-08-04", "+最新"],
                    ["S-10", "Entra Connect: Version release history", "2026-09-23（更新 09-24）", "2026-09-23", "2026-09-24", "+最新"],
                    ["S-23", "（Microsoft 公式価格ページ）", "参照日 2026-09-19", "", "", "?日付不明"],
                    ["S-35", "（検索スニペット由来）", "—", "2026-02-12", "2026-02-18", "?日付不明"]);

                s.Op("取得した本文は %LOCALAPPDATA%\\SpecViewer\\snapshots に、出典ごとに直近 5 世代まで保存される");
                s.Box(50, 300, 860, 70, @"%LOCALAPPDATA%\SpecViewer\snapshots\entra-ad-spec-sheets_1\S-01.json", Tone.Gray, "次回の取得で、本文の差分を出すために使う");

                s.Op("コマンドなら SpecViewer.Cli の check で全フォルダーをまとめて確かめられる");
                s.TermBlock(50, 390, 860, 110,
                    @"> SpecViewer.Cli.exe check --folder entra-ad-spec-sheets --delay 400 --csv build\update-check.csv",
                    "+47 件を確認しました。");
            })
        .Ok("47 件すべてに状態が付いている")
        .Pit("会社のプロキシで認証が要る環境では取得に失敗する。その場合は取得できる場所で実行する")
        .Pit("待ち時間を 0 にしない。短時間に大量に取りに行くと相手の負担になる")
        .Ref(@"entra-ad-spec-viewer\README.md「3. 更新確認」")

        .Step("判定を読み分ける（更新あり・本文変更・最新・取得失敗）",
            "状態ごとに、何をすればよいかを決める。",
            s =>
            {
                s.Op("「更新あり」：記事の日付（ms.date）が資料の記載より新しい → 内容を見直す");
                s.Box(40, 40, 880, 70, "更新あり", Tone.Red, "ms.date が資料の記載より新しい → 本文を読み、値が変わっていないかを見直す");

                s.Op("「本文変更」：日付は同じだが、前回取得時から本文が変わった → 差分の行を読む");
                s.Box(40, 124, 880, 70, "本文変更", Tone.Orange, "記事の日付は同じでも本文が変わっている → 表示された差分の行を確かめる");

                s.Op("「最新」：日付が一致。updated_at だけ動いていれば備考に「ページ再発行あり」と出る（対応不要）");
                s.Box(40, 208, 880, 70, "最新", Tone.Green, "ms.date が一致 → 対応不要（updated_at だけの変化はテンプレート更新など）");

                s.Op("「取得失敗／日付不明」：HTTP エラーか比較できる日付が無い → URL を開いて人が確かめる");
                s.Box(40, 292, 880, 70, "取得失敗／日付不明", Tone.Gray, "URL が移動・削除されていないかをブラウザーで確かめる");

                s.Op("各行の「影響パラメータ」に、その出典を根拠にしているパラメータ ID が並ぶ（更新ありならこれを見直す）");
                s.Table(40, 390, 880, [0.6f, 1f, 4f], ["出典", "状態", "影響パラメータ"],
                    ["S-10", "+最新", "EHY-029・EHY-034・EHY-035・EHY-036・EHY-037"]);
                s.Text(40, 450, "※ entra-ad-spec-sheets は 2026-09 の確認時点で、日付の比較できる出典はすべて「最新」", 13, Tone.Gray);
            })
        .Ok("「更新あり」「本文変更」の出典と、見直すパラメータの一覧が分かっている")
        .Pit("updated_at だけを基準にすると、内容が変わっていないページまで更新扱いになる")
        .Ref(@"entra-ad-spec-viewer\README.md「判定のしかた」")

        .Step("記録した値が本文に残っているかを照合する（値の照合）",
            "日付が同じでも本文の値が変わっていることがある。資料の値が、取り直した本文にまだ書いてあるかを機械で照合する。",
            s =>
            {
                s.Op("SpecViewer.Cli の verify を実行する（通信しない。保存した本文と照合する）");
                s.TermBlock(30, 24, 900, 130,
                    @"> SpecViewer.Cli.exe verify --folder entra-ad-spec-sheets --all-sources --csv build\値の照合.csv",
                    "対象 369 行",
                    "+一致 241　照合語なし 107　本文なし 0",
                    "!要確認 21");

                s.Op("値から数字と英字の語を取り出し、本文の中を探す（日付・2 桁以下の数字・ドメインは使わない）");
                s.Box(30, 180, 430, 110, "照合に使う語", Tone.Blue, "500、2,500、50,000、PBKDF2 など\n（2026-07-25・07・aka.ms は使わない）");
                s.Box(490, 180, 440, 110, "略記は正式名でも探す", Tone.Purple, "M365 → Microsoft 365\nHKLM → HKEY_LOCAL_MACHINE");

                s.Op("1 行が複数の出典を挙げていれば、そのすべての本文を見る");
                s.Box(30, 310, 900, 60, "S-01／S-05 のように 2 つ挙げた行は、どちらかにあれば裏付けあり", Tone.Green);

                s.Op("判定を読む：一致／照合語なし／本文なし／要確認");
                s.Table(30, 390, 900, [1f, 0.6f, 4f], ["判定", "件数", "意味"],
                    ["+一致", "241", "記録した値の語が本文に残っている"],
                    ["照合語なし", "107", "値が日本語の説明だけ等で、機械では照合できない"],
                    ["!要確認", "21", "記録した語が本文に見当たらない → 人が原典を読む"]);
            })
        .Ok("要確認の行の一覧（値の照合.csv）ができている")
        .Pit("要確認は「値が誤り」とは限らない。出典が目次ページで、値の根拠が子ページにあるだけのこともある")
        .Ref(@"entra-ad-spec-viewer\build\値の照合_報告.md（entra-ad：一致 241・照合語なし 107・要確認 21）")

        .Step("要確認の行を原典で読み直し、人が直す",
            "要確認になった行は、原典の本文を開いて読み、値が変わっていれば資料を直す。新しい値を機械では決めない。",
            s =>
            {
                s.Op("値の照合.csv の要確認の行を 1 件ずつ開く（URL 付き）");
                s.Table(30, 24, 900, [0.6f, 0.9f, 2.4f, 1.6f, 1.2f], ["出典", "ID", "パラメータ", "記録した値", "本文に無い語"],
                    ["S-xx", "EHY-0xx", "（要確認になった行の例）", "（旧い値）", "!（その語）"]);

                s.Op("原典を開き、該当する段落を読む");
                s.Browser(30, 110, 560, 260, "learn.microsoft.com/en-us/entra/identity/hybrid/connect/…");
                s.Lines(50, 170, 520, 120, LinesStyle.Plain, 13,
                    "*…（値が書き換わった段落）…",
                    "（前後の文脈も読み、条件が変わっていないかを確かめる）");

                s.Op("値が変わっていたら、パラメータシート（第II編）の行を直す");
                s.Box(620, 110, 310, 70, "第II編を直す", Tone.Green, "値・範囲・単位");
                s.Arrow(775, 182, 775, 196);

                s.Op("同じ値を書いている技術仕様書（第I編）の本文と、第 19 章（期日）も直す");
                s.Box(620, 198, 310, 70, "第I編と第19章も直す", Tone.Blue, "本文・期日の表");
                s.Arrow(775, 270, 775, 284);

                s.Op("改訂履歴に、出典 ID・変更前・変更後・日付を残し、版を上げる（v1.0 → v1.1）");
                s.Box(620, 286, 310, 84, "改訂履歴", Tone.Orange, "S-xx　旧 → 新　2026-10-19\nv1.0 → v1.1");
                s.Box(30, 400, 900, 70, "新しい値を決めるのは人", Tone.Red, "ツールは「本文に見当たらない」ことまでを示す。どう直すかは原典を読んで判断する");
            })
        .Ok("要確認の行がすべて「直した」か「直す必要なし（理由つき）」になっている")
        .Pit("第II編だけを直して第I編の本文を直し忘れると、3 点の整合が崩れる。第 7 章の確認をもう一度行う")
        .Ref(@"entra-ad-spec-viewer\build\要見直しパラメータ.md")

        .Step("文書更新日を出典一覧表に書き戻す",
            "見直しが終わった出典について、出典一覧表の「文書更新日」のセルだけを新しい日付に書き換える。",
            s =>
            {
                s.Op("まず --dry-run で、どのセルがどう変わるかだけを確かめる");
                s.TermBlock(30, 24, 900, 150,
                    @"> SpecViewer.Cli.exe apply-date --folder entra-ad-spec-sheets --source S-10 --dry-run",
                    "S-10: 2026-09-23（更新 2026-09-24） → （Learn の新しい ms.date）",
                    "（dry-run：ファイルは書き換えていません）");

                s.Op("問題が無ければ --dry-run を外して実行する");
                s.Term(36, 120, 888, 50,
                    @"> SpecViewer.Cli.exe apply-date --folder entra-ad-spec-sheets --source S-10",
                    "+03_source_list.html を更新しました。");

                s.Op("書き換える前に、自動でバックアップ（.bak_日時）が作られる");
                s.Explorer(30, 200, 560, 160, $@"Desktop\Calude\{Folder}");
                s.File(70, 250, "03_source_list.html", FileKind.Html);
                s.File(220, 250, "03_source_list.html.bak_20261019101500", FileKind.Bak);

                s.Op("書き換わるのは「文書更新日」のセルだけ。元のセルの書き方（括弧・改行）を引き継ぐ");
                s.Box(620, 200, 310, 160, "本文・値は書き換えない", Tone.Orange, "どの記述をどう直すかは人の判断が要るため、日付のセル以外は触らない");
                s.Table(30, 390, 900, [0.6f, 2f, 2f], ["ID", "変更前", "変更後（書き方を引き継ぐ）"],
                    ["S-10", "2026-09-23（更新 2026-09-24）", "+（新しい ms.date）（更新 新しい updated_at）"]);
            })
        .Ok(".bak が作られ、文書更新日のセルだけが新しくなっている")
        .Pit("見直しの前に日付だけを新しくすると、「最新」と表示されるのに中身が古いままになる。必ず値の見直しのあとで書き戻す")
        .Ref(@"entra-ad-spec-viewer\README.md「書き戻し」・build\screenshots\17_更新確認_S-10反映後.png")

        .Step("再読み込みして確かめ、定期的にくり返す",
            "直した資料をビューアーで読み直して確かめ、四半期ごとに同じ流れをくり返す。",
            s =>
            {
                s.Op("ビューアーで［再読み込み］（F5）を押し、直した値と日付が反映されたことを確かめる");
                s.Win(30, 24, 560, 300, "調査結果ビューアー - entra-ad-spec-sheets", WinKind.Viewer);
                s.Click(300, 150, "F5");
                s.Table(40, 70, 540, [0.6f, 1.6f, 0.9f], ["ID", "資料の記載", "状態"],
                    ["S-10", "（書き戻した日付）", "+最新"]);

                s.Op("① 概要の件数と、第 7 章の整合（出典 ID・件数）をもう一度確かめる");
                s.Box(40, 160, 540, 60, "件数・出典 ID の整合", Tone.Green, "直したあとも 3 点がそろっているか");

                s.Op("四半期ごとに、第 10 章の流れ（取得 → 判定 → 照合 → 直す → 書き戻す）をくり返す");
                s.Box(640, 40, 280, 50, "1. 最新情報を取得", Tone.Blue);
                s.Arrow(780, 92, 780, 106);
                s.Box(640, 108, 280, 50, "2. 判定を読み分ける", Tone.Blue);
                s.Arrow(780, 160, 780, 174);
                s.Box(640, 176, 280, 50, "3. 値の照合", Tone.Blue);
                s.Arrow(780, 228, 780, 242);
                s.Box(640, 244, 280, 50, "4. 人が原典を読んで直す", Tone.Orange);
                s.Arrow(780, 296, 780, 310);
                s.Box(640, 312, 280, 50, "5. 日付を書き戻す", Tone.Blue);
                s.Arrow(780, 364, 780, 378);
                s.Box(640, 380, 280, 50, "6. 再読み込みで確認", Tone.Green);
                s.Arrow(638, 405, 600, 405, null, Tone.Gray);
                s.Text(450, 396, "次の四半期へ", 13, Tone.Gray);

                s.Op("特に S-01・S-10・S-17・S-22／S-23・S-27／S-29 は毎回必ず見る（出典一覧表の第 3 節）");
                s.Box(40, 250, 540, 100, "四半期ごとに必ず見る出典", Tone.Orange, "S-01（上限値）・S-10（サポート期限）・S-17（MFA 必須化）\nS-22／S-23（ライセンス・価格）・S-27／S-29（既定動作）");
                s.Stamp(300, 440, "最新を保つ");
            })
        .Ok("ビューアーで直した内容が見え、次回の確認予定が決まっている")
        .Pit("一度作って終わりにすると、上限値や期限はすぐ古くなる。資料は「保つ」までが作業")
        .Ref(@"entra-ad-spec-sheets\03_source_list.html「3. 更新時の確認手順」"));
}
