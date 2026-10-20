using StepAnimator.App.Rendering;
using StepAnimator.Core;
using StepAnimator.Core.Content;
using StepAnimator.Core.Content.Scripts;
using StepAnimator.Core.Model;

// 外部パッケージを使わない小さなテストランナー。
//   dotnet run --project tests\StepAnimator.Tests              … 全部
//   dotnet run --project tests\StepAnimator.Tests -- --filter 名前 … 名前に含むものだけ
//   dotnet run --project tests\StepAnimator.Tests -- --check 台本.json … 台本 (JSON) だけを確かめる
GdiTextMetrics.Install();
if (args.Length >= 1 && args[0] == "--check") return CheckScripts(args.Skip(1).ToArray());

var filter = args.Length >= 2 && args[0] == "--filter" ? args[1] : null;
var tests = new List<(string Name, Action Body)>();

void Test(string name, Action body) => tests.Add((name, body));
void Check(bool ok, string message)
{
    if (!ok) throw new Exception(message);
}

// ---- 台本の整合 ---------------------------------------------------------------

Test("手順の流れは 2 本（開発手順・調査結果の構築手順）", () =>
{
    Check(Tracks.All.Count == 2, $"流れの数 {Tracks.All.Count}");
    Check(Tracks.All[0].Id == "dev" && Tracks.All[1].Id == "research", "並び順");
});

// 手順の流れ 1 本の整合を確かめ、見つかった問題を返す
static IEnumerable<string> TrackProblems(Track track)
{
    for (var i = 0; i < track.Steps.Count; i++)
        if (track.Steps[i].Number != i + 1) yield return $"{i + 1} 番目の手順の番号が {track.Steps[i].Number}";

    var next = 1;
    for (var i = 0; i < track.Chapters.Count; i++)
    {
        var ch = track.Chapters[i];
        if (ch.Number != i + 1) yield return $"章番号 {ch.Number}";
        if (ch.Steps.Count == 0)
        {
            yield return $"第 {ch.Number} 章に手順が無い";
            continue;
        }
        if (ch.FirstStep != next) yield return $"第 {ch.Number} 章の最初の手順 {ch.FirstStep}（期待 {next}）";
        next = ch.LastStep + 1;
        if (!ch.Steps.All(s => s.Chapter == ch)) yield return $"第 {ch.Number} 章の手順の所属";
    }

    foreach (var s in track.Steps)
    {
        if (s.Aim.Length <= 10) yield return $"手順 {s.Number} のねらいが短い";
        if (s.Beats.Count < 2) yield return $"手順 {s.Number} の操作が {s.Beats.Count} 個";
        if (s.Checks.Count < 1) yield return $"手順 {s.Number} に確認が無い";
        if (s.References.Count < 1) yield return $"手順 {s.Number} に参考が無い";
        for (var b = 0; b < s.Beats.Count; b++)
            if (!s.Elements.Any(e => e.Beat == b)) yield return $"手順 {s.Number} の操作 {b + 1}「{s.Beats[b].Text}」に動きが無い";
        foreach (var e in s.Elements.Where(e => e.Until is not null))
            if (e.Until <= e.Beat) yield return $"手順 {s.Number} で、現れる前に消える部品がある";
        var tl = s.Timeline;
        for (var b = 1; b < tl.Count; b++)
            if (tl.BeatStart(b) <= tl.BeatStart(b - 1)) yield return $"手順 {s.Number} の時間割";
        foreach (var e in s.Elements)
            if (e.Start < tl.BeatStart(e.Beat) || e.Start + e.Duration > tl.BeatEnd(e.Beat) + 1e-6)
                yield return $"手順 {s.Number} の部品が自分の操作の外で動く";
        if (tl.Total >= 120) yield return $"手順 {s.Number} が {tl.Total:0} 秒もある";
    }
}

foreach (var track in Tracks.All)
{
    Test($"[{track.Title}] 手順番号・章の範囲・ねらい・操作・確認・参考・動き・時間割がそろっている", () =>
    {
        var problems = TrackProblems(track).ToList();
        Check(problems.Count == 0, string.Join("\n      ", problems));
    });
}

// ---- ③ フォルダー別 ---------------------------------------------------------------

Test("③ フォルダー別：Desktop\\Calude の直下のフォルダーを（node_modules を除き）すべて収録している", () =>
{
    var root = CaludeFolder();
    if (root is null)
    {
        Console.WriteLine("      （Desktop\\Calude の中で動かしていないので、フォルダーの突き合わせは省略）");
        return;
    }
    var folders = Directory.GetDirectories(root).Select(d => Path.GetFileName(d)).Where(n => !n.StartsWith('.')).ToHashSet(StringComparer.OrdinalIgnoreCase);
    var ids = ProjectCatalog.All.Select(p => p.Id).ToHashSet(StringComparer.OrdinalIgnoreCase);
    var missing = folders.Where(f => !ids.Contains(f) && !ProjectCatalog.Excluded.ContainsKey(f)).OrderBy(f => f).ToList();
    var extra = ids.Where(i => !folders.Contains(i)).ToList();
    Check(missing.Count == 0, $"台本の無いフォルダー {missing.Count} 件: " + string.Join(", ", missing));
    Check(extra.Count == 0, "フォルダーの無い台本: " + string.Join(", ", extra));
});

Test("③ フォルダー別：台本の id は重ならず、分類・種類は決められたもの", () =>
{
    Check(ProjectCatalog.LoadErrors.Count == 0, "JSON として読めない台本: " + string.Join(", ", ProjectCatalog.LoadErrors));
    var dup = ProjectCatalog.All.GroupBy(p => p.Id).Where(g => g.Count() > 1).Select(g => g.Key).ToList();
    Check(dup.Count == 0, "id が重なる: " + string.Join(", ", dup));
    foreach (var p in ProjectCatalog.All)
    {
        Check(ProjectCatalog.Categories.Contains(p.Category), $"{p.Id} の分類「{p.Category}」");
        Check(p.Kind is "dev" or "research" or "mixed", $"{p.Id} の種類「{p.Kind}」");
    }
});

Test("③ フォルダー別：どの台本も組み立てられ、問題が無い", () =>
{
    var problems = ProjectCatalog.All.SelectMany(p => p.Problems.Select(x => $"{p.Id}: {x}")).ToList();
    Check(problems.Count == 0, $"{problems.Count} 件\n      " + string.Join("\n      ", problems.Take(40)));
});

Test("③ フォルダー別：手順番号・章の範囲・ねらい・操作・確認・参考・動き・時間割がそろっている", () =>
{
    var problems = ProjectCatalog.All.SelectMany(p => TrackProblems(p.Track).Select(x => $"{p.Id}: {x}")).ToList();
    Check(problems.Count == 0, $"{problems.Count} 件\n      " + string.Join("\n      ", problems.Take(40)));
});

// ---- 描画 ---------------------------------------------------------------------

Test("全手順を 5 つの時刻で描いても例外が出ない", () =>
{
    using var renderer = new StageRenderer();
    using var bmp = new Bitmap(480, 270);
    using var g = Graphics.FromImage(bmp);
    foreach (var track in AllTracks())
        foreach (var s in track.Steps)
            foreach (var f in new[] { 0, 0.25, 0.5, 0.75, 1.0 })
                renderer.Draw(g, new Rectangle(0, 0, 480, 270), s, s.Timeline.Total * f);
});

Test("軽量モードでも描ける", () =>
{
    using var renderer = new StageRenderer { Light = true };
    using var bmp = new Bitmap(320, 180);
    using var g = Graphics.FromImage(bmp);
    foreach (var s in AllTracks().SelectMany(t => t.Steps)) renderer.Draw(g, new Rectangle(0, 0, 320, 180), s, s.Timeline.Total / 2);
});

Test("文字が枠や場面からはみ出さない", () =>
{
    using var renderer = new StageRenderer();
    using var bmp = new Bitmap(960, 540);
    using var g = Graphics.FromImage(bmp);
    var problems = new List<string>();
    foreach (var track in AllTracks())
        foreach (var s in track.Steps)
            problems.AddRange(renderer.Overflows(g, s).Select(p => $"{track.Id} 手順 {s.Number}: {p}"));
    Check(problems.Count == 0, $"{problems.Count} 件\n      " + string.Join("\n      ", problems.Take(40)));
});

Test("再生中の 1 コマは 1280×720 でも 33 ミリ秒（毎秒 30 回の 1 回分）より十分短い", () =>
{
    using var renderer = new StageRenderer();
    using var bmp = new Bitmap(1280, 720);
    using var g = Graphics.FromImage(bmp);
    var steps = AllTracks().SelectMany(t => t.Steps).ToList();
    var sw = System.Diagnostics.Stopwatch.StartNew();
    var frames = 0;
    // 再生と同じく、1/30 秒ずつ進めて描く (先頭・途中・最後の手順を含む 12 手順)
    foreach (var s in steps.Where((_, i) => i % Math.Max(8, steps.Count / 12) == 0))
    {
        for (var t = 0.0; t <= s.Timeline.Total; t += 1.0 / 30, frames++)
            renderer.DrawCached(g, new Rectangle(0, 0, 1280, 720), s, t);
    }
    var avg = sw.Elapsed.TotalMilliseconds / frames;
    Console.WriteLine($"      平均 {avg:0.00} ms / コマ（{frames} コマ）");
    Check(avg < 10, $"平均 {avg:0.0} ms");
});

Test("部品の画像を使い回しても、全部を描き直したときと同じ絵になる", () =>
{
    using var renderer = new StageRenderer();
    using var full = new Bitmap(480, 270);
    using var cached = new Bitmap(480, 270);
    using var g1 = Graphics.FromImage(full);
    using var g2 = Graphics.FromImage(cached);
    var s = Tracks.All[0].Steps[7];
    foreach (var t in new[] { 1.0, 5.0, s.Timeline.Total / 2, s.Timeline.Total })
    {
        renderer.Draw(g1, new Rectangle(0, 0, 480, 270), s, t);
        renderer.DrawCached(g2, new Rectangle(0, 0, 480, 270), s, t);
        var diff = 0;
        for (var y = 0; y < 270; y += 3)
            for (var x = 0; x < 480; x += 3)
            {
                var a = full.GetPixel(x, y);
                var c = cached.GetPixel(x, y);
                if (Math.Abs(a.R - c.R) + Math.Abs(a.G - c.G) + Math.Abs(a.B - c.B) > 60) diff++;
            }
        Check(diff < 40, $"t={t:0.0} で {diff} 点違う");
    }
});

// ---- 再生の操作 -----------------------------------------------------------------

Test("再生：最後まで進むと止まり、自動で次へが有効なら次の手順へ移る", () =>
{
    var track = Tracks.All[0];
    var p = new Player(track) { AutoNext = false };
    p.Play();
    for (var i = 0; i < 10000 && p.Playing; i++) p.Tick(0.1);
    Check(p.AtEnd && !p.Playing, "最後で止まらない");
    p.AutoNext = true;
    p.Play();
    Check(p.Time == 0, "最後からの再生は頭から");
    for (var i = 0; i < 10000 && p.StepIndex == 0; i++) p.Tick(0.1);
    Check(p.StepIndex == 1, "次の手順へ移らない");
});

Test("再生：1 操作ずつ止めるでは、操作の終わりで止まり、再生で次の操作へ進む", () =>
{
    var p = new Player(Tracks.All[0]) { PauseEachBeat = true };
    p.Play();
    for (var i = 0; i < 10000 && p.Playing; i++) p.Tick(0.05);
    Check(p.Beat == 0 && !p.Playing, $"操作 1 の終わりで止まらない（操作 {p.Beat + 1}）");
    p.Play();
    p.Tick(0.05);
    Check(p.Beat == 1, $"再開で操作 2 へ進まない（操作 {p.Beat + 1}）");
});

Test("再生：次の操作・前の操作・次の手順・前の手順", () =>
{
    var p = new Player(Tracks.All[1]);
    p.NextBeat();
    Check(p.Beat == 1, "次の操作");
    p.PrevBeat();
    Check(p.Beat == 0, "前の操作");
    p.NextStep();
    Check(p.StepIndex == 1 && p.Time == 0, "次の手順");
    p.PrevStep();
    Check(p.StepIndex == 0, "前の手順");
    p.PrevStep();
    Check(p.StepIndex == 0, "最初より前へは行かない");
    p.ShowAll();
    Check(p.AtEnd, "全体を見る");
    p.NextBeat();
    Check(p.StepIndex == 1, "最後で次の操作を押すと次の手順");
});

// ---- 実行 -----------------------------------------------------------------------

var passed = 0;
var failed = 0;
foreach (var (name, body) in tests.Where(t => filter is null || t.Name.Contains(filter, StringComparison.Ordinal)))
{
    try
    {
        body();
        passed++;
        Console.WriteLine($"  ✓ {name}");
    }
    catch (Exception ex)
    {
        failed++;
        Console.WriteLine($"  ✗ {name}\n      {ex.Message}");
    }
}
var counts = string.Join("、", Tracks.All.Select(t => $"{t.Title} {t.Chapters.Count} 章 {t.Steps.Count} 手順 {t.Steps.Sum(s => s.Beats.Count)} 操作"));
var projects = ProjectCatalog.All;
Console.WriteLine($"\n{counts}");
Console.WriteLine($"③ フォルダー別 {projects.Count} フォルダー {projects.Sum(p => p.Track.Chapters.Count)} 章 {projects.Sum(p => p.Track.Steps.Count)} 手順 {projects.Sum(p => p.Track.Steps.Sum(s => s.Beats.Count))} 操作");
Console.WriteLine($"合格 {passed} / 失敗 {failed}");
return failed == 0 ? 0 : 1;

static IEnumerable<Track> AllTracks() => Tracks.All.Concat(ProjectCatalog.All.Select(p => p.Track));

// Desktop\Calude (このアプリのフォルダーの 1 つ上)。見つからなければ null
static string? CaludeFolder()
{
    for (var d = new DirectoryInfo(AppContext.BaseDirectory); d is not null; d = d.Parent)
    {
        if (d.Name.Equals("procedure-animator", StringComparison.OrdinalIgnoreCase)) return d.Parent?.FullName;
    }
    return null;
}

// 台本 (JSON) を確かめる。問題 (直さないといけないこと) が無ければ 0 を返す
static int CheckScripts(string[] paths)
{
    var files = paths.SelectMany(p => Directory.Exists(p) ? Directory.GetFiles(p, "*.json") : [p]).ToList();
    if (files.Count == 0)
    {
        Console.WriteLine("確かめる台本を指定してください: --check <ファイル.json または フォルダー> ...");
        return 2;
    }
    using var renderer = new StageRenderer();
    using var bmp = new Bitmap(960, 540);
    using var g = Graphics.FromImage(bmp);
    var bad = 0;
    foreach (var file in files)
    {
        Console.WriteLine($"■ {Path.GetFileName(file)}");
        ProjectEntry entry;
        try
        {
            entry = ProjectCatalog.LoadFile(file);
        }
        catch (Exception ex) when (ex is System.Text.Json.JsonException or IOException)
        {
            Console.WriteLine($"  ✗ JSON として読めません: {ex.Message}");
            bad++;
            continue;
        }
        var problems = new List<string>();
        try
        {
            var track = entry.Track;
            problems.AddRange(entry.Problems);
            problems.AddRange(TrackProblems(track));
            if (entry.Id != Path.GetFileNameWithoutExtension(file)) problems.Add($"id「{entry.Id}」がファイル名と違います");
            foreach (var s in track.Steps)
            {
                problems.AddRange(renderer.Overflows(g, s).Select(p => $"手順 {s.Number}: {p}"));
                foreach (var f in new[] { 0, 0.5, 1.0 }) renderer.Draw(g, new Rectangle(0, 0, 960, 540), s, s.Timeline.Total * f);
            }
            Console.WriteLine($"  {track.Chapters.Count} 章 / {track.Steps.Count} 手順 / {track.Steps.Sum(s => s.Beats.Count)} 操作 / 最長の手順 {track.Steps.Max(s => s.Timeline.Total):0} 秒");
        }
        catch (Exception ex)
        {
            problems.Add($"組み立てで例外: {ex.Message}");
        }
        foreach (var p in problems.Distinct()) Console.WriteLine($"  ✗ {p}");
        foreach (var w in entry.Warnings) Console.WriteLine($"  △ {w}");
        if (problems.Count > 0) bad++;
        else Console.WriteLine("  ✓ 問題なし");
    }
    Console.WriteLine($"\n台本 {files.Count} 本のうち、問題のあるもの {bad} 本");
    return bad == 0 ? 0 : 1;
}
