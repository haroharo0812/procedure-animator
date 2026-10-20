using StepAnimator.Core.Model;

namespace StepAnimator.App.Rendering;

/// <summary>色の一覧。場面も画面の部品もここから取る。</summary>
public static class Palette
{
    public static readonly Color Backdrop = Color.FromArgb(38, 42, 51);
    public static readonly Color Stage = Color.FromArgb(250, 251, 253);
    public static readonly Color Grid = Color.FromArgb(238, 241, 246);
    public static readonly Color Ink = Color.FromArgb(32, 36, 44);
    public static readonly Color SubText = Color.FromArgb(96, 104, 118);
    public static readonly Color Shadow = Color.FromArgb(40, 0, 0, 0);
    public static readonly Color WindowBorder = Color.FromArgb(160, 166, 178);
    public static readonly Color MenuBar = Color.FromArgb(238, 238, 242);
    public static readonly Color MenuSelect = Color.FromArgb(204, 228, 247);
    public static readonly Color Gutter = Color.FromArgb(243, 244, 247);
    public static readonly Color Highlight = Color.FromArgb(255, 244, 196);
    public static readonly Color TerminalBody = Color.FromArgb(12, 12, 16);
    public static readonly Color TerminalText = Color.FromArgb(204, 204, 204);
    public static readonly Color TerminalPrompt = Color.FromArgb(97, 214, 214);
    public static readonly Color TerminalOk = Color.FromArgb(120, 220, 120);
    public static readonly Color TerminalError = Color.FromArgb(255, 110, 110);
    public static readonly Color TerminalHighlight = Color.FromArgb(52, 52, 24);
    public static readonly Color CodeComment = Color.FromArgb(0, 128, 0);
    public static readonly Color CodeTag = Color.FromArgb(128, 0, 0);
    public static readonly Color TableHead = Color.FromArgb(226, 233, 244);
    public static readonly Color TableLine = Color.FromArgb(196, 202, 212);
    public static readonly Brush StripeBrush = new SolidBrush(Color.FromArgb(247, 249, 252));
    public static readonly Color Folder = Color.FromArgb(240, 196, 80);
    public static readonly Color FolderLine = Color.FromArgb(196, 150, 40);
    public static readonly Color Caption = Color.FromArgb(220, 32, 36, 44);

    public static readonly Color Blue = Color.FromArgb(15, 108, 189);
    public static readonly Color Green = Color.FromArgb(46, 140, 70);
    public static readonly Color Orange = Color.FromArgb(222, 120, 20);
    public static readonly Color Red = Color.FromArgb(200, 40, 40);
    public static readonly Color Purple = Color.FromArgb(104, 33, 122);

    // 画面 (フォーム) の色
    public static readonly Color Panel = Color.FromArgb(245, 247, 250);
    public static readonly Color Accent = Blue;
    public static readonly Color Done = Green;

    /// <summary>(塗り, 線, 文字)。</summary>
    public static (Color Fill, Color Line, Color Text) Tone(Tone tone) => tone switch
    {
        Core.Model.Tone.Blue => (Color.FromArgb(224, 238, 251), Blue, Color.FromArgb(10, 60, 110)),
        Core.Model.Tone.Green => (Color.FromArgb(225, 244, 228), Green, Color.FromArgb(20, 80, 36)),
        Core.Model.Tone.Orange => (Color.FromArgb(253, 236, 214), Orange, Color.FromArgb(120, 60, 0)),
        Core.Model.Tone.Red => (Color.FromArgb(252, 226, 226), Red, Color.FromArgb(120, 20, 20)),
        Core.Model.Tone.Purple => (Color.FromArgb(238, 226, 244), Purple, Color.FromArgb(70, 20, 84)),
        Core.Model.Tone.Gray => (Color.FromArgb(236, 238, 242), Color.FromArgb(140, 146, 156), Color.FromArgb(70, 76, 86)),
        _ => (Color.White, Color.FromArgb(120, 126, 136), Ink),
    };

    /// <summary>(タイトルバー, タイトル文字, 中身の地)。</summary>
    public static (Color Bar, Color BarText, Color Body) Window(WinKind kind) => kind switch
    {
        WinKind.VisualStudio => (Color.FromArgb(104, 33, 122), Color.White, Color.FromArgb(245, 245, 247)),
        WinKind.Ssms => (Color.FromArgb(62, 62, 66), Color.White, Color.FromArgb(245, 245, 247)),
        WinKind.Terminal => (Color.FromArgb(44, 44, 48), Color.White, TerminalBody),
        WinKind.Browser => (Color.FromArgb(222, 225, 230), Ink, Color.White),
        WinKind.Explorer => (Color.FromArgb(255, 255, 255), Ink, Color.White),
        WinKind.Document => (Color.FromArgb(43, 87, 154), Color.White, Color.White),
        WinKind.Dialog => (Color.FromArgb(240, 240, 240), Ink, Color.FromArgb(250, 250, 250)),
        WinKind.Viewer => (Color.FromArgb(15, 108, 189), Color.White, Color.FromArgb(248, 250, 252)),
        WinKind.Installer => (Color.FromArgb(92, 45, 145), Color.White, Color.White),
        WinKind.Pane => (Color.FromArgb(232, 232, 238), Ink, Color.White),
        _ => (Color.Gray, Color.White, Color.White),
    };

    public static Color FileColor(FileKind kind) => kind switch
    {
        FileKind.Cs => Color.FromArgb(104, 33, 122),
        FileKind.Proj => Color.FromArgb(46, 140, 70),
        FileKind.Sln => Color.FromArgb(140, 60, 160),
        FileKind.Sql => Color.FromArgb(200, 120, 0),
        FileKind.Json => Color.FromArgb(120, 120, 20),
        FileKind.Html => Color.FromArgb(220, 80, 40),
        FileKind.Css => Color.FromArgb(40, 100, 200),
        FileKind.Md => Color.FromArgb(70, 76, 86),
        FileKind.Ps1 => Color.FromArgb(1, 36, 86),
        FileKind.Cmd => Color.FromArgb(50, 50, 50),
        FileKind.Dll => Color.FromArgb(110, 110, 130),
        FileKind.Exe => Color.FromArgb(15, 108, 189),
        FileKind.Csv => Color.FromArgb(30, 130, 90),
        FileKind.Xlsx => Color.FromArgb(16, 124, 65),
        FileKind.Docx => Color.FromArgb(43, 87, 154),
        FileKind.Png => Color.FromArgb(180, 60, 140),
        FileKind.Bak => Color.FromArgb(150, 150, 150),
        FileKind.Ico => Color.FromArgb(0, 150, 160),
        FileKind.Js => Color.FromArgb(190, 160, 0),
        FileKind.Ts => Color.FromArgb(49, 120, 198),
        FileKind.Py => Color.FromArgb(55, 118, 171),
        FileKind.Java => Color.FromArgb(176, 114, 25),
        FileKind.C => Color.FromArgb(85, 85, 160),
        FileKind.Sh => Color.FromArgb(60, 120, 60),
        FileKind.Xml => Color.FromArgb(130, 90, 50),
        FileKind.Txt => Color.FromArgb(120, 126, 136),
        FileKind.Pptx => Color.FromArgb(196, 62, 28),
        FileKind.Pdf => Color.FromArgb(180, 20, 20),
        FileKind.Zip => Color.FromArgb(150, 120, 60),
        FileKind.Vue => Color.FromArgb(65, 184, 131),
        FileKind.Other => Color.FromArgb(120, 126, 136),
        _ => Folder,
    };

    public static string FileLabel(FileKind kind) => kind switch
    {
        FileKind.Proj => "PROJ",
        FileKind.Sln => "SLN",
        FileKind.Other => "FILE",
        _ => kind.ToString().ToUpperInvariant(),
    };
}
