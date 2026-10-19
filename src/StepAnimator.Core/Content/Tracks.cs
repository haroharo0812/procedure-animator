using StepAnimator.Core.Model;

namespace StepAnimator.Core.Content;

/// <summary>収録している手順の流れ。</summary>
public static class Tracks
{
    private static IReadOnlyList<Track>? _all;

    /// <summary>① 開発手順、② 調査結果の構築手順 の順。</summary>
    public static IReadOnlyList<Track> All => _all ??= [DevTrack.Build(), ResearchTrack.Build()];
}
