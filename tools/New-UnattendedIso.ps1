<#
.SYNOPSIS
  Đóng lại ISO Windows 11 chính thức, thêm autounattend.xml vào gốc đĩa và boot UEFI không hỏi "Press any key".

.DESCRIPTION
  Setup mới của Windows 11 24H2+ có thể bỏ qua autounattend.xml nằm ở ổ DVD thứ hai,
  nên cách chắc chắn nhất là đặt file ở gốc đĩa cài. Không sửa file nào khác của Microsoft.
  Cần 7-Zip (7z.exe) hoặc NanaZip (NanaZipC.exe) để bung ISO; không cần quyền admin.

.EXAMPLE
  pwsh -File tools\New-UnattendedIso.ps1 -IsoPath $HOME\Downloads\Win11.iso -Unattend tools\autounattend.xml -OutIso D:\Win11-unattended.iso
#>
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$IsoPath,
    [Parameter(Mandatory)][string]$Unattend,
    [Parameter(Mandatory)][string]$OutIso,
    [string]$WorkDir = (Join-Path ([IO.Path]::GetTempPath()) 'wo-iso-tree')
)
$ErrorActionPreference = 'Stop'
function Say($m, $c = 'Cyan') { Write-Host ("[{0:HH:mm:ss}] {1}" -f (Get-Date), $m) -ForegroundColor $c }

$sevenZip = (Get-Command 7z.exe, NanaZipC.exe -ErrorAction SilentlyContinue | Select-Object -First 1).Source
if (-not $sevenZip) { throw 'Cần 7-Zip hoặc NanaZip để bung ISO (winget install 7zip.7zip).' }

if (Test-Path $WorkDir) { Remove-Item $WorkDir -Recurse -Force }
New-Item -ItemType Directory -Path $WorkDir | Out-Null
Say "Bung ISO bằng $(Split-Path $sevenZip -Leaf)..."
& $sevenZip x $IsoPath "-o$WorkDir" -y -bso0 -bsp0
if ($LASTEXITCODE -ne 0) { throw "Bung ISO lỗi ($LASTEXITCODE)" }
Copy-Item $Unattend (Join-Path $WorkDir 'autounattend.xml') -Force

if (-not ('WoIsoWriter' -as [type])) {
    Add-Type -TypeDefinition @'
using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
public static class WoIsoWriter {
    public static void Write(string path, object stream) {
        var s = (IStream)stream;
        var buf = new byte[1 << 20];
        IntPtr pcb = Marshal.AllocHGlobal(4);
        try {
            using (var fs = System.IO.File.Create(path)) {
                while (true) {
                    s.Read(buf, buf.Length, pcb);
                    int n = Marshal.ReadInt32(pcb);
                    if (n <= 0) break;
                    fs.Write(buf, 0, n);
                }
            }
        } finally { Marshal.FreeHGlobal(pcb); }
    }
}
'@
}
$efi = Join-Path $WorkDir 'efi\microsoft\boot\efisys_noprompt.bin'
if (-not (Test-Path $efi)) { $efi = Join-Path $WorkDir 'efi\microsoft\boot\efisys.bin' }
Say "Đóng ISO (UEFI, $(Split-Path $efi -Leaf))..."
$bootStream = New-Object -ComObject ADODB.Stream
$bootStream.Open(); $bootStream.Type = 1; $bootStream.LoadFromFile($efi)
$bootOpt = New-Object -ComObject IMAPI2FS.BootOptions
$bootOpt.AssignBootImage($bootStream)
$bootOpt.PlatformId = 0xEF
$bootOpt.Emulation = 0
$fsi = New-Object -ComObject IMAPI2FS.MsftFileSystemImage
$fsi.ChooseImageDefaultsForMediaType(18)
$fsi.FileSystemsToCreate = 4
$fsi.UDFRevision = 0x102
$fsi.VolumeName = 'WIN11_UNATTENDED'
$fsi.BootImageOptions = $bootOpt
$fsi.Root.AddTree($WorkDir, $false)
if (Test-Path $OutIso) { Remove-Item $OutIso -Force }
[WoIsoWriter]::Write($OutIso, $fsi.CreateResultImage().ImageStream)
$bootStream.Close()
Remove-Item $WorkDir -Recurse -Force
Say ("Xong: {0} ({1:N2} GB)" -f $OutIso, ((Get-Item $OutIso).Length / 1GB)) Green
