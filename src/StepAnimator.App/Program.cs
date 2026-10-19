using System.Drawing.Imaging;
using StepAnimator.App.Rendering;
using StepAnimator.Core.Content;

namespace StepAnimator.App;

internal static class Program
{
    /// <summary>
    /// 起動の入口。
    ///   (引数なし)            画面を開く
    ///   --shots &lt;フォルダー&gt;   全手順の場面 (最後まで出した絵) を PNG に書き出す
    ///   --capture &lt;フォルダー&gt; 画面全体のスクリーンショットを数枚書き出す
    /// </summary>
    [STAThread]
    private static int Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        Application.ThreadException += (_, e) =>
            MessageBox.Show(e.Exception.Message, "手順アニメーション", MessageBoxButtons.OK, MessageBoxIcon.Error);

        if (args.Length >= 2 && args[0] == "--shots") return Shots(args[1]);
        if (args.Length >= 2 && args[0] == "--capture") return CaptureScreens(args[1]);

        var path = AppSettings.DefaultPath;
        var settings = AppSettings.Load(path);
        Application.Run(new MainForm(Tracks.All, settings, path));
        return 0;
    }

    private static int Shots(string dir)
    {
        Directory.CreateDirectory(dir);
        using var renderer = new StageRenderer();
        using var bmp = new Bitmap(960, 540);
        using var g = Graphics.FromImage(bmp);
        foreach (var track in Tracks.All)
        {
            foreach (var step in track.Steps)
            {
                renderer.Draw(g, new Rectangle(0, 0, 960, 540), step, step.Timeline.Total);
                bmp.Save(Path.Combine(dir, $"{track.Id}_{step.Number:000}.png"), ImageFormat.Png);
            }
        }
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
        ];
        foreach (var (track, step, time, name) in shots)
        {
            if (Tracks.All.First(t => t.Id == track).Steps.Count < step) continue;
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
