namespace StepAnimator.Core.Model;

/// <summary>手順の流れ 1 本 (開発手順 / 調査結果の構築手順)。</summary>
public sealed class Track
{
    public required string Id { get; init; }
    public required string Title { get; init; }
    public required string Summary { get; init; }
    public required IReadOnlyList<Chapter> Chapters { get; init; }

    /// <summary>全章の手順を通し番号順に並べたもの。</summary>
    public IReadOnlyList<Step> Steps => _steps ??= Chapters.SelectMany(c => c.Steps).ToList();
    private List<Step>? _steps;
}

/// <summary>章。</summary>
public sealed class Chapter
{
    public required int Number { get; init; }
    public required string Title { get; init; }
    public required IReadOnlyList<Step> Steps { get; init; }
    public int FirstStep => Steps[0].Number;
    public int LastStep => Steps[^1].Number;
}

/// <summary>1 つの操作 (場面の中で 1 拍ぶんの動き)。</summary>
public sealed record Beat(string Text);

/// <summary>手順 1 つ。操作を順に並べ、操作ごとに場面の部品が現れる。</summary>
public sealed class Step
{
    public required int Number { get; init; }
    public required Chapter Chapter { get; set; }
    public required string Title { get; init; }
    public required string Aim { get; init; }
    public required IReadOnlyList<Beat> Beats { get; init; }
    public required IReadOnlyList<Element> Elements { get; init; }
    public required IReadOnlyList<string> Checks { get; init; }
    public required IReadOnlyList<string> Pitfalls { get; init; }

    /// <summary>参考にした実物 (フォルダー・ファイル)。</summary>
    public required IReadOnlyList<string> References { get; init; }

    public Timeline Timeline => _timeline ??= new Timeline(this);
    private Timeline? _timeline;
}

/// <summary>
/// 手順の時間割。操作ごとの開始時刻と、部品ごとの出現時刻を決める。
/// 同じ操作の部品は順番に 1 つずつ現れ、最後に少し間を置いて次の操作へ移る。
/// </summary>
public sealed class Timeline
{
    /// <summary>操作の最後に置く間 (秒)。読む時間。</summary>
    public const double Hold = 1.6;

    /// <summary>部品と部品のあいだの間 (秒)。</summary>
    public const double Gap = 0.15;

    private readonly double[] _beatStart;
    private readonly double[] _beatEnd;

    public Timeline(Step step)
    {
        var n = step.Beats.Count;
        _beatStart = new double[n];
        _beatEnd = new double[n];
        double t = 0;
        for (var b = 0; b < n; b++)
        {
            _beatStart[b] = t;
            var local = 0.2;
            foreach (var e in step.Elements.Where(e => e.Beat == b).OrderBy(e => e.Order))
            {
                e.Start = t + local;
                e.Duration = e.BaseDuration;
                local += e.Duration + Gap;
            }
            // 操作文を読む時間も見込む (長い文ほど長く待つ)
            var read = Math.Min(3.0, step.Beats[b].Text.Length * 0.03);
            t += local + Hold + read;
            _beatEnd[b] = t;
        }
        Total = t;
    }

    public double Total { get; }
    public int Count => _beatStart.Length;
    public double BeatStart(int beat) => _beatStart[Math.Clamp(beat, 0, Count - 1)];
    public double BeatEnd(int beat) => _beatEnd[Math.Clamp(beat, 0, Count - 1)];

    /// <summary>時刻 t に行っている操作の番号。</summary>
    public int BeatAt(double t)
    {
        for (var b = Count - 1; b >= 0; b--)
        {
            if (t >= _beatStart[b]) return b;
        }
        return 0;
    }

    /// <summary>部品の出来上がり具合 (0 = まだ / 1 = 出きった)。消えている間は -1。</summary>
    public double Progress(Element e, double t)
    {
        if (e.Until is int u && t >= BeatStart(u)) return -1;
        if (t < e.Start) return -1;
        return e.Duration <= 0 ? 1 : Math.Clamp((t - e.Start) / e.Duration, 0, 1);
    }
}
