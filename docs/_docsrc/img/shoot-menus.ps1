# 撮影用: 設定メニュー・分類/フォルダーの選択欄を開いた状態を撮る (文書作成用。アプリのソースは変えない)
# 主画面とポップアップ (メニュー・一覧) をそれぞれ PrintWindow で取り込み、位置を合わせて 1 枚に重ねる。
# 利用者の settings.json は退避して最後に戻す。
param([string]$Exe = "$PSScriptRoot\..\..\..\dist\StepAnimator.exe", [string]$Out = $PSScriptRoot)
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing, System.Windows.Forms, UIAutomationClient, UIAutomationTypes
Add-Type -Namespace Shot -Name N -MemberDefinition @'
[System.Runtime.InteropServices.DllImport("user32.dll")] public static extern bool GetWindowRect(System.IntPtr h, out RECT r);
[System.Runtime.InteropServices.DllImport("user32.dll")] public static extern bool SetForegroundWindow(System.IntPtr h);
[System.Runtime.InteropServices.DllImport("user32.dll")] public static extern bool ShowWindow(System.IntPtr h, int c);
[System.Runtime.InteropServices.DllImport("user32.dll")] public static extern bool MoveWindow(System.IntPtr h, int x, int y, int w, int hh, bool r);
[System.Runtime.InteropServices.DllImport("user32.dll")] public static extern bool PrintWindow(System.IntPtr h, System.IntPtr hdc, uint f);
[System.Runtime.InteropServices.DllImport("user32.dll")] public static extern bool IsWindowVisible(System.IntPtr h);
[System.Runtime.InteropServices.DllImport("user32.dll")] public static extern uint GetWindowThreadProcessId(System.IntPtr h, out uint pid);
public delegate bool EnumProc(System.IntPtr h, System.IntPtr l);
[System.Runtime.InteropServices.DllImport("user32.dll")] public static extern bool EnumWindows(EnumProc f, System.IntPtr l);
public struct RECT { public int Left, Top, Right, Bottom; }
public static System.Collections.Generic.List<System.IntPtr> Windows(uint pid) {
  var list = new System.Collections.Generic.List<System.IntPtr>();
  EnumWindows((h, l) => { uint p; GetWindowThreadProcessId(h, out p); if (p == pid && IsWindowVisible(h)) list.Add(h); return true; }, System.IntPtr.Zero);
  return list;
}
'@
$AE = [System.Windows.Automation.AutomationElement]; $TS = [System.Windows.Automation.TreeScope]
$set = Join-Path $env:LOCALAPPDATA 'StepAnimator\settings.json'
$bak = "$set.docshot-bak"
if (Test-Path $set) { Copy-Item $set $bak -Force }
function Rect($h) { $r = New-Object Shot.N+RECT; [Shot.N]::GetWindowRect($h, [ref]$r) | Out-Null; $r }
function Pw($h) {
    $r = Rect $h; $w = $r.Right - $r.Left; $hh = $r.Bottom - $r.Top
    $bmp = New-Object System.Drawing.Bitmap($w, $hh)
    $g = [System.Drawing.Graphics]::FromImage($bmp); $hdc = $g.GetHdc(); [Shot.N]::PrintWindow($h, $hdc, 2) | Out-Null; $g.ReleaseHdc($hdc); $g.Dispose()
    $bmp
}
function Grab($h, $pid2, $name) {
    $mr = Rect $h; $main = Pw $h
    $g = [System.Drawing.Graphics]::FromImage($main)
    foreach ($w in [Shot.N]::Windows($pid2)) {
        if ($w -eq $h) { continue }
        $r = Rect $w; $b = New-Object System.Drawing.Bitmap(($r.Right - $r.Left), ($r.Bottom - $r.Top))
        $gb = [System.Drawing.Graphics]::FromImage($b); $gb.CopyFromScreen($r.Left, $r.Top, 0, 0, $b.Size); $gb.Dispose()
        $g.DrawImage($b, $r.Left - $mr.Left, $r.Top - $mr.Top); $b.Dispose()
    }
    $g.Dispose()
    $main.Save((Join-Path $Out "$name.png"), [System.Drawing.Imaging.ImageFormat]::Png); $main.Dispose()
    Write-Host "saved $name"
}
function ByName($root, $name) { $root.FindFirst($TS::Descendants, (New-Object System.Windows.Automation.PropertyCondition($AE::NameProperty, $name))) }
$p = Start-Process $Exe -PassThru
try {
    for ($i = 0; $i -lt 60 -and $p.MainWindowHandle -eq [IntPtr]::Zero; $i++) { Start-Sleep -Milliseconds 500; $p.Refresh() }
    $h = $p.MainWindowHandle
    [Shot.N]::ShowWindow($h, 9) | Out-Null; [Shot.N]::MoveWindow($h, 10, 10, 1400, 900, $true) | Out-Null; Start-Sleep 2
    [Shot.N]::SetForegroundWindow($h) | Out-Null; Start-Sleep 1
    $main = $AE::FromHandle($h)
    (ByName $main '全体を見る').GetCurrentPattern([System.Windows.Automation.InvokePattern]::Pattern).Invoke(); Start-Sleep 1
    $btn = ByName $main '設定 ▼'
    $btn.GetCurrentPattern([System.Windows.Automation.InvokePattern]::Pattern).Invoke(); Start-Sleep 1
    Grab $h $p.Id '10_設定メニュー'
    [System.Windows.Forms.SendKeys]::SendWait('{ESC}'); Start-Sleep 1
    [Shot.N]::SetForegroundWindow($h) | Out-Null
    (ByName $main '③ フォルダー別（122 件）').GetCurrentPattern([System.Windows.Automation.SelectionItemPattern]::Pattern).Select(); Start-Sleep 2
    (ByName $main '全体を見る').GetCurrentPattern([System.Windows.Automation.InvokePattern]::Pattern).Invoke(); Start-Sleep 1
    $combos = $main.FindAll($TS::Descendants, (New-Object System.Windows.Automation.PropertyCondition($AE::ControlTypeProperty, [System.Windows.Automation.ControlType]::ComboBox)))
    $cat = $null; $proj = $null
    foreach ($c in $combos) { $v = ''; try { $v = $c.GetCurrentPattern([System.Windows.Automation.ValuePattern]::Pattern).Current.Value } catch {}; if ($v -like '*分類*') { $cat = $c } elseif ($v -like '*手順）') { $proj = $c } }
    $EC = [System.Windows.Automation.ExpandCollapsePattern]::Pattern
    if ($cat) { $cat.GetCurrentPattern($EC).Expand(); Start-Sleep 1; Grab $h $p.Id '11_分類の選択欄'; $cat.GetCurrentPattern($EC).Collapse(); Start-Sleep 1 }
    if ($proj) { $proj.GetCurrentPattern($EC).Expand(); Start-Sleep 1; Grab $h $p.Id '12_フォルダーの選択欄'; $proj.GetCurrentPattern($EC).Collapse(); Start-Sleep 1 }
    # 軽量モードの見え方は場面だけ違う (アンチエイリアスなし)。ここでは撮らない
}
finally {
    if (-not $p.HasExited) { $p.Kill() }
    Start-Sleep 1
    if (Test-Path $bak) { Move-Item $bak $set -Force }
}
