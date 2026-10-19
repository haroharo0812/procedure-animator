namespace StepAnimator.Core.Model;

/// <summary>
/// 窓の飾り (タイトルバー・メニューバー・アドレスバー) の寸法。
/// 場面を組み立てる側 (クリック位置の計算) と描く側で同じ値を使う。
/// </summary>
public static class Chrome
{
    public const float TitleHeight = 26;
    public const float BarHeight = 24;

    /// <summary>Visual Studio のメニューバーの項目。</summary>
    public static readonly string[] VsMenus =
        ["ファイル", "編集", "表示", "Git", "プロジェクト", "ビルド", "デバッグ", "テスト", "分析", "ツール", "ウィンドウ", "ヘルプ"];

    /// <summary>SSMS のメニューバーの項目。</summary>
    public static readonly string[] SsmsMenus = ["ファイル", "編集", "表示", "クエリ", "ツール", "ウィンドウ", "ヘルプ"];

    /// <summary>メニュー項目の幅 (全角 1 文字 12、半角 7 + 余白 18)。</summary>
    public static float MenuItemWidth(string label) =>
        18 + label.Sum(ch => ch < 0x80 ? 7f : 12f);

    /// <summary>窓の左端から、そのメニュー項目の左端までの距離。</summary>
    public static float MenuItemX(string[] menus, string label)
    {
        float x = 6;
        foreach (var m in menus)
        {
            if (m == label) return x;
            x += MenuItemWidth(m);
        }
        throw new ArgumentException($"メニュー「{label}」はありません。");
    }

    public static string[]? MenusOf(WinKind kind) => kind switch
    {
        WinKind.VisualStudio => VsMenus,
        WinKind.Ssms => SsmsMenus,
        _ => null,
    };

    /// <summary>窓の上端から中身の始まりまで。</summary>
    public static float ContentTop(WinKind kind) => kind switch
    {
        WinKind.VisualStudio or WinKind.Ssms => TitleHeight + BarHeight,
        WinKind.Pane => 22,
        _ => TitleHeight,
    };
}
