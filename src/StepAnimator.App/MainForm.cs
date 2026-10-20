using System.Diagnostics;
using StepAnimator.App.Controls;
using StepAnimator.App.Rendering;
using StepAnimator.Core;
using StepAnimator.Core.Content;
using StepAnimator.Core.Model;

namespace StepAnimator.App;

/// <summary>
/// 主画面。上から「手順の流れの切替と設定」「章の帯」、左に章と手順の木、
/// 中央に場面のアニメーション、その下に操作の一覧と確認事項、一番下に再生の操作を置く。
/// ③ フォルダー別では、木の上に分類とフォルダーの選択を出す。
/// </summary>
public sealed class MainForm : Form
{
    private readonly IReadOnlyList<Track> _tracks;
    private readonly AppSettings _settings;
    private readonly string _settingsPath;
    private readonly Player _player;

    private readonly System.Windows.Forms.Timer _timer = new();
    private readonly Stopwatch _clock = Stopwatch.StartNew();
    private double _last;
    private bool _wasMoving = true;

    private readonly RadioButton[] _trackButtons;
    private readonly RadioButton _projectButton;
    private readonly ComboBox _speed = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 80 };
    private readonly Button _settingsButton = new() { Text = "設定 ▼", Width = 84, Height = 32, FlatStyle = FlatStyle.Flat, BackColor = Color.White };
    private readonly ContextMenuStrip _settingsMenu = new();
    private readonly ToolStripMenuItem _pauseEach = new("1 操作ずつ止める") { CheckOnClick = true };
    private readonly ToolStripMenuItem _autoNext = new("次の手順へ自動で進む") { CheckOnClick = true };
    private readonly ToolStripMenuItem _light = new("軽量モード（低スペック PC 向け）") { CheckOnClick = true };
    private readonly ToolStripMenuItem _big = new("場面を大きく（F11）") { CheckOnClick = true };
    private readonly Label _settingsState = new() { AutoSize = true, ForeColor = Palette.SubText };

    // ③ フォルダー別の選択
    private readonly Panel _projectPanel = new() { Dock = DockStyle.Top, Height = 178, Padding = new Padding(8, 4, 8, 6), BackColor = Color.White };
    private readonly ComboBox _category = new() { Dock = DockStyle.Top, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox _project = new() { Dock = DockStyle.Top, DropDownStyle = ComboBoxStyle.DropDownList, MaxDropDownItems = 30, DropDownWidth = 560 };
    private readonly Label _projectInfo = new() { Dock = DockStyle.Fill, AutoEllipsis = true, Padding = new Padding(0, 4, 0, 0) };
    private readonly Label _treeHead = new() { Text = "章と手順（全部を順番どおりに収録）", Dock = DockStyle.Top, Height = 26, ForeColor = Palette.SubText, Padding = new Padding(8, 6, 0, 0) };
    private bool _syncingProject;
    private readonly SplitContainer _main = new() { Dock = DockStyle.Fill, Orientation = Orientation.Vertical, SplitterWidth = 6, BackColor = Color.FromArgb(226, 230, 236) };
    private readonly SplitContainer _center = new() { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, SplitterWidth = 6, BackColor = Color.FromArgb(226, 230, 236) };

    private readonly FlowStrip _flow = new() { Dock = DockStyle.Top };
    private readonly TreeView _tree = new() { Dock = DockStyle.Fill, HideSelection = false, FullRowSelect = true, ShowLines = false, ItemHeight = 24, BorderStyle = BorderStyle.None };
    private readonly StageView _stage = new() { Dock = DockStyle.Fill };
    private readonly Label _title = new() { Dock = DockStyle.Top, Height = 34, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(8, 0, 0, 0) };
    private readonly Label _aim = new() { Dock = DockStyle.Top, AutoSize = false, Height = 40, Padding = new Padding(10, 0, 8, 4) };
    private readonly OperationList _ops = new() { Dock = DockStyle.Fill };
    private readonly InfoView _info = new() { Dock = DockStyle.Fill };
    private readonly TimeBar _timeBar = new() { Dock = DockStyle.Fill };
    private readonly Label _position = new() { AutoSize = false, Width = 230, Dock = DockStyle.Right, TextAlign = ContentAlignment.MiddleRight };

    private readonly Button _prevStep = Btn("⏮ 前の手順");
    private readonly Button _prevBeat = Btn("◀ 前の操作");
    private readonly Button _play = Btn("▶ 再生", 110);
    private readonly Button _nextBeat = Btn("次の操作 ▶");
    private readonly Button _nextStep = Btn("次の手順 ⏭");
    private readonly Button _restart = Btn("↺ 最初から");
    private readonly Button _showAll = Btn("全体を見る");

    private readonly Dictionary<(string, int), TreeNode> _stepNodes = [];
    private int _shownStep = -1;
    private string _shownTrack = "";
    private bool _syncingTree;

    public MainForm(IReadOnlyList<Track> tracks, AppSettings settings, string settingsPath)
    {
        _tracks = tracks;
        _settings = settings;
        _settingsPath = settingsPath;

        Text = $"手順アニメーション ～開発手順と調査結果の構築手順～（全 {ProjectCatalog.All.Count} フォルダー）";
        Font = new Font(StageRenderer.UiFamily, 9.5f);
        // 小さい画面 (1366×768 など) でも収まるよう、作業領域に合わせる
        var area = Screen.PrimaryScreen?.WorkingArea ?? new Rectangle(0, 0, 1366, 768);
        Size = new Size(Math.Min(1400, area.Width), Math.Min(900, area.Height));
        MinimumSize = new Size(Math.Min(1000, area.Width), Math.Min(640, area.Height));
        StartPosition = FormStartPosition.CenterScreen;
        if (area.Width <= 1400 || area.Height <= 900) WindowState = FormWindowState.Maximized;
        BackColor = Palette.Panel;
        KeyPreview = true;
        try
        {
            Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        }
        catch
        {
            /* アイコンが無くても動かす */
        }

        var track = tracks.FirstOrDefault(t => t.Id == settings.TrackId) ?? ProjectCatalog.Find(settings.TrackId)?.Track ?? tracks[0];
        _player = new Player(track, settings.StepByTrack.GetValueOrDefault(track.Id))
        {
            Speed = settings.Speed,
            PauseEachBeat = settings.PauseEachBeat,
            AutoNext = settings.AutoNext,
        };

        _trackButtons = tracks.Select((t, i) => TrackButton($"{(char)('①' + i)} {t.Title}（{t.Steps.Count} 手順）", t, i == 0 ? 200 : 260)).ToArray();
        _projectButton = TrackButton($"{(char)('①' + tracks.Count)} フォルダー別（{ProjectCatalog.All.Count} 件）", null, 220);

        BuildLayout();
        WireEvents();

        _speed.Items.AddRange(["0.5 倍", "0.75 倍", "1 倍", "1.5 倍", "2 倍"]);
        _speed.SelectedIndex = SpeedIndex(settings.Speed);
        _pauseEach.Checked = settings.PauseEachBeat;
        _autoNext.Checked = settings.AutoNext;
        _light.Checked = settings.Light;
        _stage.Light = settings.Light;
        FillCategories();
        var current = ProjectCatalog.Find(track.Id) ?? ProjectCatalog.Find("p:" + settings.ProjectId);
        if (current is not null) SelectProject(current);
        foreach (var b in _trackButtons) b.Checked = b.Tag == track;
        _projectButton.Checked = track.Id.StartsWith("p:", StringComparison.Ordinal);
        UpdateSettingsState();

        LoadTrack(track);
        _player.GoTo(_player.StepIndex, play: false);
    }

    private static RadioButton TrackButton(string text, Track? track, int width) => new()
    {
        Text = text,
        Appearance = Appearance.Button,
        AutoSize = false,
        Size = new Size(width, 34),
        TextAlign = ContentAlignment.MiddleCenter,
        FlatStyle = FlatStyle.Flat,
        Font = new Font(StageRenderer.UiFamily, 10.5f, FontStyle.Bold),
        Tag = track,
        Margin = new Padding(0, 0, 6, 0),
    };

    private static Button Btn(string text, int width = 104) => new()
    {
        Text = text,
        Width = width,
        Height = 36,
        FlatStyle = FlatStyle.Flat,
        BackColor = Color.White,
        Margin = new Padding(0, 0, 6, 0),
        Font = new Font(StageRenderer.UiFamily, 10f),
    };

    private static readonly double[] Speeds = [0.5, 0.75, 1.0, 1.5, 2.0];

    private static int SpeedIndex(double speed)
    {
        var i = Array.FindIndex(Speeds, s => Math.Abs(s - speed) < 0.01);
        return i < 0 ? 2 : i;
    }

    // ---- 配置 ------------------------------------------------------------------

    private void BuildLayout()
    {
        // 上: 手順の流れの切替と設定
        var top = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 48, Padding = new Padding(8, 7, 8, 0), BackColor = Color.White, WrapContents = false };
        top.Controls.AddRange(_trackButtons);
        top.Controls.Add(_projectButton);
        top.Controls.Add(new Label { Text = "速さ", AutoSize = true, Margin = new Padding(24, 9, 4, 0) });
        _speed.Margin = new Padding(0, 5, 14, 0);
        top.Controls.Add(_speed);
        _settingsMenu.Items.AddRange([_pauseEach, _autoNext, _light, _big]);
        _settingsButton.Margin = new Padding(0, 1, 10, 0);
        top.Controls.Add(_settingsButton);
        _settingsState.Margin = new Padding(0, 9, 0, 0);
        top.Controls.Add(_settingsState);

        // 下: 再生の操作
        var controls = new Panel { Dock = DockStyle.Bottom, Height = 84, Padding = new Padding(10, 6, 10, 8), BackColor = Color.White };
        var buttons = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 40, WrapContents = false };
        buttons.Controls.AddRange([_prevStep, _prevBeat, _play, _nextBeat, _nextStep, _restart, _showAll]);
        _play.BackColor = Palette.Accent;
        _play.ForeColor = Color.White;
        _play.Font = new Font(StageRenderer.UiFamily, 10.5f, FontStyle.Bold);
        var keys = new Label
        {
            Text = "Space 再生/停止　← → 操作　PgUp / PgDn 手順　F11 場面を大きく",
            AutoSize = true,
            ForeColor = Palette.SubText,
            Margin = new Padding(12, 11, 0, 0),
        };
        buttons.Controls.Add(keys);
        var barRow = new Panel { Dock = DockStyle.Top, Height = 26 };
        barRow.Controls.Add(_timeBar);
        barRow.Controls.Add(_position);
        _position.Font = new Font(StageRenderer.UiFamily, 10f, FontStyle.Bold);
        controls.Controls.Add(barRow);
        controls.Controls.Add(buttons);

        // 中央下: 手順の説明
        var detail = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
        var split = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Vertical, SplitterWidth = 6, BackColor = Color.FromArgb(226, 230, 236) };
        split.Panel1.BackColor = Color.White;
        split.Panel2.BackColor = Color.White;
        var opsHead = new Label { Text = "操作の順番（押すとその操作から再生）", Dock = DockStyle.Top, Height = 22, ForeColor = Palette.SubText, Padding = new Padding(8, 4, 0, 0) };
        split.Panel1.Controls.Add(_ops);
        split.Panel1.Controls.Add(opsHead);
        split.Panel2.Controls.Add(_info);
        detail.Controls.Add(split);
        detail.Controls.Add(_aim);
        detail.Controls.Add(_title);
        _title.Font = new Font(StageRenderer.UiFamily, 13f, FontStyle.Bold);
        _title.ForeColor = Palette.Ink;
        _aim.Font = new Font(StageRenderer.UiFamily, 10f);
        _aim.ForeColor = Palette.SubText;

        var center = _center;
        center.Panel1.Controls.Add(_stage);
        center.Panel2.Controls.Add(detail);

        // 左: 章と手順の木
        var left = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
        _tree.Font = new Font(StageRenderer.UiFamily, 9.5f);
        _projectInfo.ForeColor = Palette.SubText;
        _projectPanel.Controls.Add(_projectInfo);
        _projectPanel.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 4 });
        _projectPanel.Controls.Add(_project);
        _projectPanel.Controls.Add(new Label { Text = "フォルダー（Desktop\\Calude の直下）", Dock = DockStyle.Top, Height = 20, ForeColor = Palette.SubText, Padding = new Padding(0, 4, 0, 0) });
        _projectPanel.Controls.Add(_category);
        _projectPanel.Controls.Add(new Label { Text = "分類", Dock = DockStyle.Top, Height = 18, ForeColor = Palette.SubText });
        left.Controls.Add(_tree);
        left.Controls.Add(_treeHead);
        left.Controls.Add(_projectPanel);

        var main = _main;
        main.Panel1.Controls.Add(left);
        main.Panel2.Controls.Add(center);

        Controls.Add(main);
        Controls.Add(_flow);
        Controls.Add(top);
        Controls.Add(controls);

        Load += (_, _) =>
        {
            main.SplitterDistance = Math.Min(330, main.Width / 4);
            // 説明の欄は高さの 4 割まで (190〜250px)。残りを場面に使う
            center.SplitterDistance = Math.Max(240, center.Height - Math.Clamp((int)(center.Height * 0.4), 190, 250));
            split.SplitterDistance = (int)(split.Width * 0.58);
        };
    }

    private void WireEvents()
    {
        _timer.Tick += (_, _) => Tick();
        _player.Changed += OnPlayerChanged;

        foreach (var b in _trackButtons.Append(_projectButton))
        {
            b.CheckedChanged += (_, _) =>
            {
                b.BackColor = b.Checked ? Palette.Accent : Color.White;
                b.ForeColor = b.Checked ? Color.White : Palette.Ink;
                if (!b.Checked) return;
                var t = b.Tag as Track ?? (_project.SelectedItem as ProjectItem)?.Entry.Track;
                if (t is null || t == _player.Track) return;
                SwitchTrack(t);
            };
        }
        _settingsButton.Click += (_, _) => _settingsMenu.Show(_settingsButton, new Point(0, _settingsButton.Height));
        _category.SelectedIndexChanged += (_, _) =>
        {
            if (_syncingProject) return;
            FillProjects(keep: null);
            // 絞り込みで今のフォルダーが一覧から外れたら、一覧の先頭のフォルダーへ移る
            if (_projectButton.Checked && _project.SelectedItem is ProjectItem it && it.Entry.Track != _player.Track) SwitchTrack(it.Entry.Track);
        };
        _project.SelectedIndexChanged += (_, _) =>
        {
            if (_syncingProject || _project.SelectedItem is not ProjectItem item) return;
            ShowProjectInfo(item.Entry);
            _settings.ProjectId = item.Entry.Id;
            if (_projectButton.Checked) SwitchTrack(item.Entry.Track);
            else _projectButton.Checked = true;
        };

        _speed.SelectedIndexChanged += (_, _) =>
        {
            _player.Speed = Speeds[Math.Max(0, _speed.SelectedIndex)];
            _settings.Speed = _player.Speed;
        };
        _pauseEach.CheckedChanged += (_, _) =>
        {
            _settings.PauseEachBeat = _player.PauseEachBeat = _pauseEach.Checked;
            UpdateSettingsState();
        };
        _autoNext.CheckedChanged += (_, _) =>
        {
            _settings.AutoNext = _player.AutoNext = _autoNext.Checked;
            UpdateSettingsState();
        };
        _big.CheckedChanged += (_, _) => SetBig(_big.Checked);
        _light.CheckedChanged += (_, _) =>
        {
            _settings.Light = _stage.Light = _light.Checked;
            UpdateTimer();
            UpdateSettingsState();
        };

        _prevStep.Click += (_, _) => _player.PrevStep();
        _nextStep.Click += (_, _) => _player.NextStep();
        _prevBeat.Click += (_, _) => _player.PrevBeat();
        _nextBeat.Click += (_, _) => _player.NextBeat();
        _play.Click += (_, _) => _player.Toggle();
        _restart.Click += (_, _) => _player.GoTo(_player.StepIndex);
        _showAll.Click += (_, _) => _player.ShowAll();

        _ops.BeatClicked += b => _player.GoToBeat(b);
        _timeBar.BeatClicked += b => _player.GoToBeat(b);
        _flow.ChapterClicked += ch => _player.GoTo(IndexOf(ch.Steps[0]));
        _tree.AfterSelect += (_, e) =>
        {
            if (_syncingTree) return;
            if (e.Node?.Tag is Step s) _player.GoTo(IndexOf(s));
            else if (e.Node?.Tag is Chapter ch && e.Action != TreeViewAction.Unknown) _player.GoTo(IndexOf(ch.Steps[0]));
        };

        FormClosing += (_, _) =>
        {
            _settings.StepByTrack[_player.Track.Id] = _player.StepIndex;
            _settings.Save(_settingsPath);
        };
    }

    private int IndexOf(Step s) => s.Number - 1;

    // ---- 手順の流れを読み込む ----------------------------------------------------

    private void SwitchTrack(Track t)
    {
        _settings.StepByTrack[_player.Track.Id] = _player.StepIndex;
        _settings.TrackId = t.Id;
        LoadTrack(t);
        _player.SetTrack(t, _settings.StepByTrack.GetValueOrDefault(t.Id));
    }

    // ---- ③ フォルダー別の選択 -------------------------------------------------------

    /// <summary>フォルダーの一覧の 1 行。</summary>
    private sealed record ProjectItem(ProjectEntry Entry)
    {
        public override string ToString() => $"{Entry.Id}　{Entry.Title}（{Entry.StepCount} 手順）";
    }

    private void FillCategories()
    {
        _syncingProject = true;
        _category.Items.Clear();
        _category.Items.Add($"すべての分類（{ProjectCatalog.All.Count} 件）");
        foreach (var c in ProjectCatalog.Categories)
        {
            var n = ProjectCatalog.All.Count(p => p.Category == c);
            if (n > 0) _category.Items.Add($"{c}（{n} 件）");
        }
        _category.SelectedIndex = 0;
        _syncingProject = false;
        FillProjects(keep: null);
    }

    private string? SelectedCategory =>
        _category.SelectedIndex <= 0 || _category.SelectedItem is not string item ? null : ProjectCatalog.Categories.FirstOrDefault(c => item.StartsWith(c, StringComparison.Ordinal));

    private void FillProjects(ProjectEntry? keep)
    {
        var cat = SelectedCategory;
        var items = ProjectCatalog.All.Where(p => cat is null || p.Category == cat).Select(p => new ProjectItem(p)).ToList();
        _syncingProject = true;
        _project.BeginUpdate();
        _project.Items.Clear();
        _project.Items.AddRange(items.ToArray<object>());
        _project.EndUpdate();
        var target = keep ?? (_player is not null ? ProjectCatalog.Find(_player.Track.Id) : null);
        var index = items.FindIndex(i => i.Entry == target);
        _project.SelectedIndex = index >= 0 ? index : items.Count > 0 ? 0 : -1;
        _syncingProject = false;
        if (_project.SelectedItem is ProjectItem sel) ShowProjectInfo(sel.Entry);
    }

    /// <summary>一覧でそのフォルダーを選んだ状態にする (分類はそのフォルダーの分類に合わせる)。</summary>
    private void SelectProject(ProjectEntry entry)
    {
        _syncingProject = true;
        var cat = Array.IndexOf(ProjectCatalog.Categories, entry.Category);
        _category.SelectedIndex = 0;
        for (var i = 1; i < _category.Items.Count; i++)
        {
            if (cat >= 0 && _category.Items[i] is string c && c.StartsWith(entry.Category, StringComparison.Ordinal)) _category.SelectedIndex = i;
        }
        _syncingProject = false;
        FillProjects(entry);
    }

    private void ShowProjectInfo(ProjectEntry e) =>
        _projectInfo.Text = $"{e.KindLabel}｜{string.Join("・", e.Script.Tech)}\n{e.Script.Summary}";

    private void UpdateSettingsState()
    {
        var on = new[] { (_pauseEach, "1 操作ずつ"), (_autoNext, "自動で次へ"), (_light, "軽量") }.Where(x => x.Item1.Checked).Select(x => x.Item2).ToList();
        _settingsState.Text = on.Count == 0 ? "" : "（" + string.Join("・", on) + "）";
    }

    private void LoadTrack(Track track)
    {
        var isProject = track.Id.StartsWith("p:", StringComparison.Ordinal);
        _projectPanel.Visible = isProject;
        _treeHead.Text = isProject ? "章と手順（このフォルダーの成果物を作った順）" : "章と手順（全部を順番どおりに収録）";
        _flow.Track = track;
        _flow.ViewedCount = ch => ch.Steps.Count(s => _settings.IsViewed(track.Id, s.Number));
        _tree.BeginUpdate();
        _tree.Nodes.Clear();
        _stepNodes.Clear();
        foreach (var ch in track.Chapters)
        {
            var cn = new TreeNode($"第 {ch.Number} 章　{ch.Title}") { Tag = ch, NodeFont = new Font(StageRenderer.UiFamily, 9.5f, FontStyle.Bold) };
            foreach (var s in ch.Steps)
            {
                var sn = new TreeNode(StepLabel(track, s)) { Tag = s };
                if (_settings.IsViewed(track.Id, s.Number)) sn.ForeColor = Palette.Done;
                _stepNodes[(track.Id, s.Number)] = sn;
                cn.Nodes.Add(sn);
            }
            _tree.Nodes.Add(cn);
        }
        _tree.ExpandAll();
        _tree.EndUpdate();
        _shownStep = -1;
    }

    private string StepLabel(Track track, Step s) =>
        $"{(_settings.IsViewed(track.Id, s.Number) ? "✓" : "　")} 手順 {s.Number}　{s.Title}";

    // ---- 再生の状態が変わったとき --------------------------------------------------

    private void OnPlayerChanged()
    {
        var step = _player.Step;
        var track = _player.Track;
        if (step.Number != _shownStep || track.Id != _shownTrack)
        {
            _shownStep = step.Number;
            _shownTrack = track.Id;
            _settings.StepByTrack[track.Id] = _player.StepIndex;
            _title.Text = $"第 {step.Chapter.Number} 章　{step.Chapter.Title}　／　手順 {step.Number}　{step.Title}";
            _aim.Text = "ねらい：" + step.Aim;
            _ops.SetStep(step);
            _info.SetStep(step);
            _flow.CurrentChapter = step.Chapter.Number - 1;
            _flow.Invalidate();
            if (_stepNodes.TryGetValue((track.Id, step.Number), out var node))
            {
                _syncingTree = true;
                _tree.SelectedNode = node;
                node.EnsureVisible();
                ScrollTreeLeft();
                _syncingTree = false;
            }
            _stage.Step = step;
            _timeBar.Step = step;
            _prevStep.Enabled = _player.StepIndex > 0;
            _nextStep.Enabled = _player.StepIndex < track.Steps.Count - 1;
        }

        _ops.Current = _player.AtEnd ? step.Beats.Count : _player.Beat;
        UpdateCaption();
        _play.Text = _player.Playing ? "⏸ 一時停止" : _player.AtEnd ? "↺ もう一度" : "▶ 再生";
        _position.Text = $"手順 {step.Number} / {track.Steps.Count}　操作 {Math.Min(_player.Beat + 1, step.Beats.Count)} / {step.Beats.Count}";

        if (_player.AtEnd && _settings.MarkViewed(track.Id, step.Number))
        {
            if (_stepNodes.TryGetValue((track.Id, step.Number), out var n))
            {
                n.Text = StepLabel(track, step);
                n.ForeColor = Palette.Done;
            }
            _flow.Invalidate();
        }

        _stage.Time = _player.Time;
        _timeBar.Time = _player.Time;
        _stage.Invalidate();
        _timeBar.Invalidate();
        UpdateTimer();
    }

    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

    /// <summary>長い手順名を選ぶと木が横にずれるので、左端へ戻す。</summary>
    private void ScrollTreeLeft()
    {
        const int WM_HSCROLL = 0x0114, SB_LEFT = 6;
        if (_tree.IsHandleCreated) SendMessage(_tree.Handle, WM_HSCROLL, SB_LEFT, IntPtr.Zero);
    }

    /// <summary>場面を大きく：章と手順の木と説明の欄を隠し、操作の文は場面の下に字幕で出す。</summary>
    private void SetBig(bool big)
    {
        _main.Panel1Collapsed = big;
        _center.Panel2Collapsed = big;
        UpdateCaption();
        _stage.Invalidate();
    }

    private void UpdateCaption()
    {
        var step = _player.Step;
        var beat = Math.Min(_player.Beat, step.Beats.Count - 1);
        _stage.Caption = _big.Checked
            ? $"手順 {step.Number}　{step.Title}　｜　操作 {beat + 1}/{step.Beats.Count}：{step.Beats[beat].Text}"
            : null;
    }

    /// <summary>再生中だけタイマーを回す (止まっている間は CPU を使わない)。</summary>
    private void UpdateTimer()
    {
        _timer.Interval = _light.Checked ? 66 : 33;
        if (_player.Playing && !_timer.Enabled)
        {
            _last = _clock.Elapsed.TotalSeconds;
            _timer.Start();
        }
        else if (!_player.Playing && _timer.Enabled)
        {
            _timer.Stop();
        }
    }

    private void Tick()
    {
        var now = _clock.Elapsed.TotalSeconds;
        var dt = Math.Min(0.2, now - _last);
        _last = now;
        if (!_player.Tick(dt)) return;
        _stage.Time = _player.Time;
        _timeBar.Time = _player.Time;
        // 操作の終わりの「読む間」など、何も動いていない間は場面を描き直さない
        var moving = StageRenderer.IsMoving(_player.Step, _player.Time);
        if (moving || _wasMoving) _stage.Invalidate();
        _wasMoving = moving;
        _timeBar.Invalidate();
    }

    // ---- キー操作 -----------------------------------------------------------------

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (ActiveControl is ComboBox) return base.ProcessCmdKey(ref msg, keyData);
        switch (keyData)
        {
            case Keys.Space:
                _player.Toggle();
                return true;
            case Keys.Right:
                _player.NextBeat();
                return true;
            case Keys.Left:
                _player.PrevBeat();
                return true;
            case Keys.PageDown:
                _player.NextStep();
                return true;
            case Keys.PageUp:
                _player.PrevStep();
                return true;
            case Keys.Home:
                _player.GoTo(_player.StepIndex);
                return true;
            case Keys.F11:
                _big.Checked = !_big.Checked;
                return true;
            case Keys.Escape when _big.Checked:
                _big.Checked = false;
                return true;
            case Keys.End:
                _player.ShowAll();
                return true;
            case Keys.Control | Keys.D1:
                _trackButtons[0].Checked = true;
                return true;
            case Keys.Control | Keys.D2:
                if (_trackButtons.Length > 1) _trackButtons[1].Checked = true;
                return true;
            case Keys.Control | Keys.D3:
                _projectButton.Checked = true;
                return true;
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _timer.Dispose();
        base.Dispose(disposing);
    }

    // ---- 自動撮影 (動作確認用) -------------------------------------------------------

    /// <summary>「場面を大きく」にした状態で画像にする。</summary>
    public Bitmap CaptureBig(string trackId, int stepNumber, double time)
    {
        _big.Checked = true;
        Application.DoEvents();
        var bmp = CaptureScreen(trackId, stepNumber, time);
        _big.Checked = false;
        return bmp;
    }

    /// <summary>指定の手順・時刻の画面全体を画像にする。</summary>
    public Bitmap CaptureScreen(string trackId, int stepNumber, double? time)
    {
        var t = _tracks.FirstOrDefault(x => x.Id == trackId);
        if (t is null)
        {
            var entry = ProjectCatalog.Find(trackId) ?? throw new ArgumentException($"流れ {trackId} はありません。");
            SelectProject(entry);
            _projectButton.Checked = true;
            if (_player.Track != entry.Track) SwitchTrack(entry.Track);
        }
        else
        {
            foreach (var b in _trackButtons) b.Checked = b.Tag == t;
        }
        _player.GoTo(stepNumber - 1, play: false);
        if (time is double tm) _player.Seek(tm);
        else _player.ShowAll();
        var bmp = new Bitmap(Width, Height);
        DrawToBitmap(bmp, new Rectangle(Point.Empty, Size));
        return bmp;
    }
}
