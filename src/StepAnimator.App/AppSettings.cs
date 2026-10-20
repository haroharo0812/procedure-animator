using System.Text.Json;

namespace StepAnimator.App;

/// <summary>
/// 前回の続きから見られるように、見ていた位置と設定を保存する。
/// 保存先は %LOCALAPPDATA%\StepAnimator\settings.json。
/// </summary>
public sealed class AppSettings
{
    public string TrackId { get; set; } = "dev";

    /// <summary>③ フォルダー別で最後に選んだフォルダー。</summary>
    public string ProjectId { get; set; } = "";
    public Dictionary<string, int> StepByTrack { get; set; } = [];
    public Dictionary<string, List<int>> Viewed { get; set; } = [];
    public double Speed { get; set; } = 1.0;
    public bool PauseEachBeat { get; set; }
    public bool AutoNext { get; set; } = true;
    public bool Light { get; set; }

    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    public static string DefaultPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "StepAnimator", "settings.json");

    public static AppSettings Load(string path)
    {
        try
        {
            if (File.Exists(path)) return JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(path)) ?? new AppSettings();
        }
        catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException)
        {
            // 壊れていたら初期状態から始める
        }
        return new AppSettings();
    }

    public void Save(string path)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path, JsonSerializer.Serialize(this, Options));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // 保存できなくても動作は続ける
        }
    }

    public bool IsViewed(string track, int step) => Viewed.TryGetValue(track, out var l) && l.Contains(step);

    public bool MarkViewed(string track, int step)
    {
        if (!Viewed.TryGetValue(track, out var l)) Viewed[track] = l = [];
        if (l.Contains(step)) return false;
        l.Add(step);
        return true;
    }
}
