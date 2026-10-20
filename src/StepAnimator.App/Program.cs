using System.Drawing.Imaging;
using StepAnimator.App.Rendering;
using StepAnimator.Core.Content;

namespace StepAnimator.App;

internal static class Program
{
    /// <summary>
    /// 起動の入口。
    ///   (引数なし)            画面を開く
    ///   --shots &lt;フォルダー&gt; [流れ ...]  全手順の場面 (最後まで出した絵) を PNG に書き出す
    ///                         流れは dev / research / フォルダー名 (省略するとすべて)
    ///   --capture &lt;フォルダー&gt; 画面全体のスクリーンショットを数枚書き出す
    ///   --catalog &lt;ファイル.md&gt; ③ フォルダー別に収録したフォルダーの一覧を Markdown で書き出す
    /// </summary>
    [STAThread]
    private static int Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        GdiTextMetrics.Install();
        Application.ThreadException += (_, e) =>
            MessageBox.Show(e.Exception.Message, "手順アニメーション", MessageBoxButtons.OK, MessageBoxIcon.Error);

        if (args.Length >= 2 && args[0] == "--shots") return Shots(args[1], args.Skip(2).ToArray());
        if (args.Length >= 2 && args[0] == "--capture") return CaptureScreens(args[1]);
        if (args.Length >= 2 && args[0] == "--catalog") return WriteCatalog(args[1]);

        var path = AppSettings.DefaultPath;
        var settings = AppSettings.Load(path);
        Application.Run(new MainForm(Tracks.All, settings, path));
        return 0;
    }

    private static int Shots(string dir, string[] only)
    {
        Directory.CreateDirectory(dir);
        using var renderer = new StageRenderer();
        using var bmp = new Bitmap(960, 540);
        using var g = Graphics.FromImage(bmp);
        var tracks = Tracks.All.Concat(ProjectCatalog.All.Select(p => p.Track))
            .Where(t => only.Length == 0 || only.Contains(t.Id) || only.Contains(t.Id.Replace("p:", "")));
        foreach (var track in tracks)
        {
            foreach (var step in track.Steps)
            {
                renderer.Draw(g, new Rectangle(0, 0, 960, 540), step, step.Timeline.Total);
                bmp.Save(Path.Combine(dir, $"{track.Id.Replace("p:", "")}_{step.Number:000}.png"), ImageFormat.Png);
            }
        }
        return 0;
    }

    private static int WriteCatalog(string path)
    {
        var all = ProjectCatalog.All;
        var sb = new System.Text.StringBuilder();
        sb.AppendLine("# ③ フォルダー別 収録一覧");
        sb.AppendLine();
        sb.AppendLine($"`Desktop\\Calude` の直下のフォルダー {all.Count} 件の、成果物を作った手順です（`StepAnimator.exe --catalog` で生成）。");
        sb.AppendLine($"合計 {all.Sum(p => p.Track.Chapters.Count)} 章 / {all.Sum(p => p.Track.Steps.Count)} 手順 / {all.Sum(p => p.Track.Steps.Sum(s => s.Beats.Count))} 操作。");
        foreach (var (folder, reason) in ProjectCatalog.Excluded) sb.AppendLine($"`{folder}` は、{reason}、収録していません。");
        foreach (var cat in ProjectCatalog.Categories)
        {
            var list = all.Where(p => p.Category == cat).ToList();
            if (list.Count == 0) continue;
            sb.AppendLine();
            sb.AppendLine($"## {cat}（{list.Count} 件）");
            sb.AppendLine();
            sb.AppendLine("| フォルダー | 成果物 | 種類 | 章 | 手順 | 操作 | 使った技術・形式 |");
            sb.AppendLine("| --- | --- | --- | ---: | ---: | ---: | --- |");
            foreach (var p in list)
            {
                var t = p.Track;
                sb.AppendLine($"| `{p.Id}` | {p.Title.Replace("|", "／")} | {p.KindLabel} | {t.Chapters.Count} | {t.Steps.Count} | {t.Steps.Sum(s => s.Beats.Count)} | {string.Join("・", p.Script.Tech).Replace("|", "／")} |");
            }
        }
        File.WriteAllText(path, sb.ToString(), new System.Text.UTF8Encoding(false));
        return 0;
    }

    private static int CaptureScreens(string dir)
    {
        Directory.CreateDirectory(dir);
        var settings = new AppSettings();
        using var form = new MainForm(Tracks.All, settings, Path.Combine(Path.GetTempPath(), "StepAnimator-capture.json"));
        form.WindowState = FormWindowState.Normal;
        form.Size = new Size(1366, 768);
        form.Show();
        Application.DoEvents();
        (string Track, int Step, double? Time, string Name)[] shots =
        [
            ("dev", 1, null, "01_開発手順_手順1"),
            ("dev", 8, 9.0, "02_開発手順_手順8_途中"),
            ("dev", 12, null, "03_開発手順_手順12"),
            ("research", 1, null, "04_調査結果_手順1"),
            ("p:procedure-animator", 1, null, "06_フォルダー別_procedure-animator"),
            ("p:entra-ad-spec-sheets", 3, null, "07_フォルダー別_entra-ad-spec-sheets"),
        ];
        foreach (var (track, step, time, name) in shots)
        {
            var steps = (Tracks.All.FirstOrDefault(t => t.Id == track) ?? ProjectCatalog.Find(track)?.Track)?.Steps.Count ?? 0;
            if (steps < step) continue;
            using var bmp = form.CaptureScreen(track, step, time);
            Application.DoEvents();
            using var bmp2 = form.CaptureScreen(track, step, time);
            bmp2.Save(Path.Combine(dir, name + ".png"), ImageFormat.Png);
        }
        // 「場面を大きく」(F11) の見え方
        using (var big = form.CaptureBig("dev", 17, 30.0))
        {
            big.Save(Path.Combine(dir, "05_場面を大きく.png"), ImageFormat.Png);
        }
        form.Close();
        return 0;
    }
}
