using StepAnimator.Core.Model;

namespace StepAnimator.Core;

/// <summary>
/// 再生の状態 (どの手順の、何秒目か) を持ち、進める・戻す・止めるを受け持つ。
/// 画面に依存しないので、テストから直接動かせる。
/// </summary>
public sealed class Player
{
    private Track _track;

    public Player(Track track, int stepIndex = 0)
    {
        _track = track;
        StepIndex = Math.Clamp(stepIndex, 0, track.Steps.Count - 1);
    }

    public Track Track => _track;
    public int StepIndex { get; private set; }
    public Step Step => _track.Steps[StepIndex];
    public double Time { get; private set; }
    public bool Playing { get; private set; }

    /// <summary>再生の速さ (1 = 標準)。</summary>
    public double Speed { get; set; } = 1.0;

    /// <summary>操作ごとに止める (1 操作ずつ見る)。</summary>
    public bool PauseEachBeat { get; set; }

    /// <summary>手順の最後まで行ったら次の手順へ進む。</summary>
    public bool AutoNext { get; set; }

    /// <summary>手順の終わりに着いてから次の手順へ移るまでの秒。</summary>
    public const double NextDelay = 1.5;

    public int Beat => Step.Timeline.BeatAt(Time);
    public bool AtEnd => Time >= Step.Timeline.Total;

    /// <summary>状態が変わったとき (手順・操作・再生/停止)。</summary>
    public event Action? Changed;

    private double _endWait;
    private int _lastBeat;

    public void SetTrack(Track track, int stepIndex)
    {
        _track = track;
        GoTo(stepIndex, play: false);
    }

    public void Play()
    {
        if (AtEnd) Time = 0;
        else
        {
            // 「1 操作ずつ止める」で操作の終わりに止まっていたら、次の操作の頭から再開する
            var tl = Step.Timeline;
            var b = Beat;
            if (b < tl.Count - 1 && Time >= tl.BeatEnd(b) - 0.001)
            {
                Time = tl.BeatStart(b + 1);
                _lastBeat = b + 1;
            }
        }
        Playing = true;
        _endWait = 0;
        Raise();
    }

    public void Pause()
    {
        Playing = false;
        Raise();
    }

    public void Toggle()
    {
        if (Playing) Pause();
        else Play();
    }

    /// <summary>手順を選んで頭から。</summary>
    public void GoTo(int stepIndex, bool play = true)
    {
        StepIndex = Math.Clamp(stepIndex, 0, _track.Steps.Count - 1);
        Time = 0;
        _lastBeat = 0;
        _endWait = 0;
        Playing = play;
        Raise();
    }

    public bool NextStep(bool play = true)
    {
        if (StepIndex >= _track.Steps.Count - 1) return false;
        GoTo(StepIndex + 1, play);
        return true;
    }

    public bool PrevStep(bool play = true)
    {
        if (StepIndex <= 0) return false;
        GoTo(StepIndex - 1, play);
        return true;
    }

    /// <summary>操作を選んで、その操作の頭から再生する。</summary>
    public void GoToBeat(int beat, bool play = true)
    {
        var tl = Step.Timeline;
        Time = tl.BeatStart(beat);
        _lastBeat = tl.BeatAt(Time);
        _endWait = 0;
        Playing = play;
        Raise();
    }

    /// <summary>次の操作へ。最後の操作なら次の手順へ。</summary>
    public void NextBeat()
    {
        var tl = Step.Timeline;
        var b = Beat;
        if (AtEnd || (b == tl.Count - 1 && !Playing && Time >= tl.BeatEnd(b) - 0.01))
        {
            NextStep();
            return;
        }
        if (b < tl.Count - 1) GoToBeat(b + 1);
        else
        {
            // 最後の操作の途中なら、その操作を最後まで見せる
            Time = tl.Total;
            Playing = false;
            Raise();
        }
    }

    /// <summary>前の操作へ。操作の途中なら、その操作の頭へ。</summary>
    public void PrevBeat()
    {
        var tl = Step.Timeline;
        var b = Beat;
        if (Time - tl.BeatStart(b) > 0.8 && !AtEnd) GoToBeat(b);
        else if (b > 0 && !AtEnd) GoToBeat(b - 1);
        else if (AtEnd) GoToBeat(tl.Count - 1);
        else if (PrevStep(play: false)) GoToBeat(Step.Timeline.Count - 1);
    }

    /// <summary>手順の最後の状態 (全部出した絵) にする。</summary>
    public void ShowAll()
    {
        Time = Step.Timeline.Total;
        Playing = false;
        Raise();
    }

    /// <summary>時刻を進める。画面の再描画が要るなら true。</summary>
    public bool Tick(double dt)
    {
        if (!Playing) return false;
        var tl = Step.Timeline;
        if (AtEnd)
        {
            if (!AutoNext)
            {
                Playing = false;
                Raise();
                return true;
            }
            _endWait += dt;
            if (_endWait >= NextDelay && !NextStep())
            {
                Playing = false;
                Raise();
            }
            return true;
        }
        var before = Beat;
        var next = Time + dt * Speed;
        if (PauseEachBeat && next >= tl.BeatEnd(before) && before < tl.Count - 1)
        {
            // 次の操作の頭で止める (読んでから「次の操作」で進める)
            Time = tl.BeatEnd(before) - 0.0001;
            Playing = false;
            Raise();
            return true;
        }
        Time = Math.Min(next, tl.Total);
        var after = Beat;
        if (after != _lastBeat || AtEnd)
        {
            _lastBeat = after;
            Raise();
        }
        return true;
    }

    /// <summary>時間の位置を直接決める (進み具合の帯を押したとき)。</summary>
    public void Seek(double time)
    {
        Time = Math.Clamp(time, 0, Step.Timeline.Total);
        _lastBeat = Beat;
        Raise();
    }

    private void Raise() => Changed?.Invoke();
}
