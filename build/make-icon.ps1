<#
    アプリのアイコン (.ico) を生成する。
    図柄は「順に上がる手順（階段）と再生ボタン」。公式アイコンは使わず自前で描く。

        powershell -ExecutionPolicy Bypass -File build\make-icon.ps1 [-OutPath src\StepAnimator.App\app.ico]
#>
[CmdletBinding()]
param(
    [string] $OutPath
)

$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing

$root = Split-Path -Parent $PSScriptRoot
if (-not $OutPath) { $OutPath = Join-Path $root 'src\StepAnimator.App\app.ico' }

function New-RoundRect([float] $x, [float] $y, [float] $w, [float] $h, [float] $r) {
    $p = New-Object System.Drawing.Drawing2D.GraphicsPath
    $r = [Math]::Max(1.0, [Math]::Min($r, [Math]::Min($w, $h)))
    $p.AddArc($x, $y, $r, $r, 180, 90)
    $p.AddArc($x + $w - $r, $y, $r, $r, 270, 90)
    $p.AddArc($x + $w - $r, $y + $h - $r, $r, $r, 0, 90)
    $p.AddArc($x, $y + $h - $r, $r, $r, 90, 90)
    $p.CloseFigure()
    return $p
}

function New-IconBitmap([int] $size) {
    $bmp = New-Object System.Drawing.Bitmap $size, $size, ([System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
    $g = [System.Drawing.Graphics]::FromImage($bmp)
    $g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
    $g.Clear([System.Drawing.Color]::Transparent)
    $s = $size / 256.0

    # 下地（アプリの配色 #0F6CBD → #0A3F70 のグラデーション、角丸）
    $rect = New-Object System.Drawing.RectangleF 0, 0, $size, $size
    $bg = New-Object System.Drawing.Drawing2D.LinearGradientBrush(
        $rect,
        [System.Drawing.Color]::FromArgb(255, 15, 108, 189),
        [System.Drawing.Color]::FromArgb(255, 10, 63, 112),
        60.0)
    $path = New-RoundRect 0 0 $size $size ([Math]::Max(4, 54 * $s))
    $g.FillPath($bg, $path)

    # 手順の階段（左下から右上へ 3 段。最後の段だけ緑 = 完了）
    $white = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::White)
    $green = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 120, 214, 140))
    $steps = @(
        @{ X = 30;  Y = 168; W = 70 },
        @{ X = 82;  Y = 120; W = 70 },
        @{ X = 134; Y = 72;  W = 70 }
    )
    $h = 30
    for ($i = 0; $i -lt $steps.Count; $i++) {
        $st = $steps[$i]
        $brush = if ($i -eq 2) { $green } else { $white }
        $p = New-RoundRect ($st.X * $s) ($st.Y * $s) ($st.W * $s) ($h * $s) (12 * $s)
        $g.FillPath($brush, $p)
        $p.Dispose()
    }

    # 段をつなぐ矢印（順に進む、の意）。小さいサイズでは省く
    if ($size -ge 32) {
        $arrowPen = New-Object System.Drawing.Pen ([System.Drawing.Color]::FromArgb(200, 255, 255, 255)), ([float][Math]::Max(1.5, 8 * $s))
        $arrowPen.StartCap = [System.Drawing.Drawing2D.LineCap]::Round
        $arrowPen.EndCap = [System.Drawing.Drawing2D.LineCap]::ArrowAnchor
        $g.DrawLine($arrowPen, [float](46 * $s), [float](150 * $s), [float](80 * $s), [float](128 * $s))
        $g.DrawLine($arrowPen, [float](98 * $s), [float](102 * $s), [float](132 * $s), [float](80 * $s))
        $arrowPen.Dispose()
    }

    # 再生ボタン（右下のオレンジの丸と白い三角）
    $cx = 182 * $s; $cy = 184 * $s; $rad = 50 * $s
    $orange = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 240, 140, 30))
    $ring = New-Object System.Drawing.Pen ([System.Drawing.Color]::White), ([float][Math]::Max(1.0, 8 * $s))
    $g.FillEllipse($orange, [float]($cx - $rad), [float]($cy - $rad), [float]($rad * 2), [float]($rad * 2))
    $g.DrawEllipse($ring, [float]($cx - $rad), [float]($cy - $rad), [float]($rad * 2), [float]($rad * 2))
    $tri = [System.Drawing.PointF[]]@(
        (New-Object System.Drawing.PointF ([float]($cx - 16 * $s)), ([float]($cy - 26 * $s))),
        (New-Object System.Drawing.PointF ([float]($cx + 28 * $s)), ([float]$cy)),
        (New-Object System.Drawing.PointF ([float]($cx - 16 * $s)), ([float]($cy + 26 * $s)))
    )
    $g.FillPolygon($white, $tri)

    $ring.Dispose(); $orange.Dispose(); $green.Dispose(); $white.Dispose()
    $path.Dispose(); $bg.Dispose(); $g.Dispose()
    return $bmp
}

# ICO は PNG を並べたコンテナとして組み立てる（Windows Vista 以降が対応）。
$sizes = @(16, 24, 32, 48, 64, 128, 256)
$pngs = @()
foreach ($size in $sizes) {
    $bmp = New-IconBitmap $size
    $ms = New-Object System.IO.MemoryStream
    $bmp.Save($ms, [System.Drawing.Imaging.ImageFormat]::Png)
    $pngs += , $ms.ToArray()
    $ms.Dispose(); $bmp.Dispose()
}

$out = New-Object System.IO.MemoryStream
$w = New-Object System.IO.BinaryWriter $out
$w.Write([uint16]0)
$w.Write([uint16]1)
$w.Write([uint16]$sizes.Count)
$offset = 6 + 16 * $sizes.Count
for ($i = 0; $i -lt $sizes.Count; $i++) {
    $size = $sizes[$i]
    $w.Write([byte]$(if ($size -ge 256) { 0 } else { $size }))
    $w.Write([byte]$(if ($size -ge 256) { 0 } else { $size }))
    $w.Write([byte]0)
    $w.Write([byte]0)
    $w.Write([uint16]1)
    $w.Write([uint16]32)
    $w.Write([uint32]$pngs[$i].Length)
    $w.Write([uint32]$offset)
    $offset += $pngs[$i].Length
}
foreach ($png in $pngs) { $w.Write($png) }
$w.Flush()

$dir = Split-Path -Parent $OutPath
if ($dir -and -not (Test-Path $dir)) { New-Item -ItemType Directory -Force $dir | Out-Null }
[System.IO.File]::WriteAllBytes($OutPath, $out.ToArray())
$w.Dispose(); $out.Dispose()

# 確認用に 256px の PNG も出す
$preview = Join-Path (Split-Path -Parent $OutPath) 'app-icon-preview.png'
$bmp = New-IconBitmap 256
$bmp.Save($preview, [System.Drawing.Imaging.ImageFormat]::Png)
$bmp.Dispose()

Write-Host "icon written: $OutPath ($((Get-Item $OutPath).Length) bytes, $($sizes.Count) sizes)"
Write-Host "preview     : $preview"
