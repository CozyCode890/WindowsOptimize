<#
  So catalog của WindowsOptimize với WinUtil (ChrisTitusTech/winutil) và Win11Debloat (Raphire/Win11Debloat).
  Chỉ dùng khi phát triển (cần mạng). In ra:
    - gói Appx upstream gỡ mà catalog mình chưa có (cả trong danh sách rác lẫn danh sách giữ lại)
    - tên giá trị registry upstream dùng mà TweakCatalog chưa có
  Kết quả là gợi ý để duyệt tay, không tự sửa code.

  Cách chạy:  powershell -NoProfile -ExecutionPolicy Bypass -File tools\Sync-Upstream.ps1 [-OutFile upstream-diff.txt]
#>
param([string]$OutFile)
$ErrorActionPreference = 'Stop'
$ProgressPreference = 'SilentlyContinue'
$root = Split-Path $PSScriptRoot -Parent
$cat = Join-Path $root 'src\WindowsOptimize\Catalog'

function Get-Text([string[]]$urls) {
    foreach ($u in $urls) {
        try { return (Invoke-WebRequest -UseBasicParsing -Uri $u -Headers @{ 'User-Agent' = 'WindowsOptimize-sync' }).Content }
        catch { Write-Host "  (bỏ qua $u : $($_.Exception.Message))" -ForegroundColor DarkGray }
    }
    return ''
}

# ── Catalog của mình (đọc thẳng mã nguồn) ─────────────────────────────────────
$bloatSrc = Get-Content (Join-Path $cat 'BloatCatalog.cs') -Raw -Encoding UTF8
$tweakSrc = Get-Content (Join-Path $cat 'TweakCatalog.cs') -Raw -Encoding UTF8
$ourPatterns = [regex]::Matches($bloatSrc, '"([\w\.\*\-]+\.[\w\.\*\-]+)"') | ForEach-Object { $_.Groups[1].Value } | Sort-Object -Unique
function Test-Ours([string]$name) { foreach ($p in $ourPatterns) { if ($name -like $p) { return $true } }; return $false }
$ourValues = [regex]::Matches($tweakSrc, '(?:Dword|Str)\([^,]+,\s*"([^"]+)"') | ForEach-Object { $_.Groups[1].Value } | Sort-Object -Unique

# ── Upstream ──────────────────────────────────────────────────────────────────
Write-Host 'Tải WinUtil...'
$wuTweaks = Get-Text @('https://raw.githubusercontent.com/ChrisTitusTech/winutil/main/config/tweaks.json')
Write-Host 'Tải Win11Debloat...'
$w11Apps = Get-Text @(
    'https://raw.githubusercontent.com/Raphire/Win11Debloat/master/Config/Apps.json',
    'https://raw.githubusercontent.com/Raphire/Win11Debloat/master/Appslist.txt')
$w11Script = Get-Text @('https://raw.githubusercontent.com/Raphire/Win11Debloat/master/Win11Debloat.ps1')

$pkgRx = '(?<![\w\.])((?:Microsoft|MicrosoftWindows|MicrosoftCorporationII|Clipchamp|king\.com|[0-9A-F]{8})\.[\w\.]+)'
$upPkgs = @{}
foreach ($src in @(@{ n = 'WinUtil'; t = $wuTweaks }, @{ n = 'Win11Debloat'; t = $w11Apps })) {
    foreach ($m in [regex]::Matches($src.t, $pkgRx)) {
        $name = $m.Groups[1].Value.TrimEnd('.')
        if (-not $upPkgs.ContainsKey($name)) { $upPkgs[$name] = @() }
        if ($upPkgs[$name] -notcontains $src.n) { $upPkgs[$name] += $src.n }
    }
}
$upValues = @{}
foreach ($src in @(@{ n = 'WinUtil'; t = $wuTweaks }, @{ n = 'Win11Debloat'; t = $w11Script })) {
    foreach ($m in [regex]::Matches($src.t, '"Name"\s*:\s*"([^"]+)"|-Name\s+[''"]([^''"]+)[''"]')) {
        $v = if ($m.Groups[1].Success) { $m.Groups[1].Value } else { $m.Groups[2].Value }
        if ($v.Length -lt 3) { continue }
        if (-not $upValues.ContainsKey($v)) { $upValues[$v] = @() }
        if ($upValues[$v] -notcontains $src.n) { $upValues[$v] += $src.n }
    }
}

# ── So sánh ───────────────────────────────────────────────────────────────────
$out = New-Object System.Collections.Generic.List[string]
$out.Add("# So với upstream ($(Get-Date -Format yyyy-MM-dd))")
$out.Add('')
$out.Add('## Gói Appx upstream có, catalog mình chưa có (xem xét thêm vào BloatCatalog.All hoặc Keep)')
$upPkgs.Keys | Sort-Object | Where-Object { -not (Test-Ours $_) } | ForEach-Object { $out.Add("- $_  [$($upPkgs[$_] -join ', ')]") }
$out.Add('')
$out.Add('## Giá trị registry upstream dùng, TweakCatalog chưa có')
$upValues.Keys | Sort-Object | Where-Object { $ourValues -notcontains $_ } | ForEach-Object { $out.Add("- $_  [$($upValues[$_] -join ', ')]") }

if ($OutFile) { $out | Set-Content -Path $OutFile -Encoding UTF8; Write-Host "Đã ghi $OutFile" }
else { $out }
