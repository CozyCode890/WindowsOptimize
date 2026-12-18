<#
  Commit → gộp vào main → push → tag → chờ GitHub build → in link Release. Chỉ in vài dòng kết quả.

  powershell -NoProfile -ExecutionPolicy Bypass -File tools\Release.ps1 -Message "Mô tả thay đổi" [-Version 1.2.0] [-NoRelease]
    -Message    nội dung commit (bỏ qua nếu không có thay đổi chưa commit)
    -Version    số phiên bản; bỏ trống = tăng số cuối của tag mới nhất (v1.1.0 → v1.1.1)
    -NoRelease  chỉ commit + push main, không tạo tag/Release
#>
param([string]$Message, [string]$Version, [switch]$NoRelease)
$ErrorActionPreference = 'Stop'
Set-Location (Split-Path $PSScriptRoot -Parent)

function Git {
    $ErrorActionPreference = 'Continue'   # git ghi tiến trình ra stderr: không coi là lỗi
    $out = & git.exe @args 2>&1
    if ($LASTEXITCODE -ne 0) { throw "git $($args -join ' ') lỗi:`n$($out -join "`n")" }
    return $out
}
function Ok($m) { Write-Host "✓ $m" -ForegroundColor Green }

try {
    # 1. Commit thay đổi đang có
    if (Git status --porcelain) {
        if (-not $Message) { throw 'Có thay đổi chưa commit: cần -Message "..."' }
        Git add -A | Out-Null
        Git commit -q -m $Message -m 'Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>' | Out-Null
        Ok "Commit: $Message"
    }

    # 2. Đang ở nhánh khác → gộp vào main
    $branch = (Git rev-parse --abbrev-ref HEAD).Trim()
    if ($branch -ne 'main') {
        Git switch -q main | Out-Null
        Git merge -q --ff-only $branch | Out-Null
        Git branch -q -d $branch | Out-Null
        Ok "Gộp $branch vào main"
    }

    # 3. Push main
    Git pull -q --ff-only origin main | Out-Null
    Git push -q origin main | Out-Null
    Ok "Push main ($((Git rev-parse --short HEAD).Trim()))"
    if ($NoRelease) { return }

    # 4. Tag
    if (-not $Version) {
        $last = (Git tag --list 'v*' --sort=-v:refname | Select-Object -First 1)
        if (-not $last) { $Version = '1.0.0' }
        else { $p = $last.TrimStart('v').Split('.'); $p[2] = [int]$p[2] + 1; $Version = $p -join '.' }
    }
    $tag = 'v' + $Version.TrimStart('v')
    if (Git tag --list $tag) { throw "Tag $tag đã có." }
    $note = if ($Message) { "${tag}: $Message" } else { $tag }
    Git tag -a $tag -m $note | Out-Null
    Git push -q origin $tag | Out-Null
    Ok "Tag $tag"

    # 5. Chờ workflow build & tạo Release
    if (-not (Get-Command gh -ErrorAction SilentlyContinue)) { Ok "Đã đẩy tag, GitHub đang build (cài gh để theo dõi)."; return }
    Write-Host '… Đang chờ GitHub build' -ForegroundColor DarkGray
    $sha = (Git rev-parse HEAD).Trim()
    $id = $null
    for ($i = 0; $i -lt 30 -and -not $id; $i++) {
        Start-Sleep 3
        $id = gh run list --commit $sha --event push --json databaseId,headBranch --jq ".[] | select(.headBranch==`"$tag`") | .databaseId" 2>$null | Select-Object -First 1
    }
    if (-not $id) { throw 'Không thấy workflow chạy cho tag này.' }
    gh run watch $id --exit-status *> $null
    if ($LASTEXITCODE -ne 0) { throw "Build lỗi: gh run view $id --log-failed" }
    $url = gh release view $tag --json url --jq .url
    Ok "Release: $url"
}
catch {
    Write-Host "✗ $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}
