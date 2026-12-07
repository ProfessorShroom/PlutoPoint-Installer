#Requires -Version 5.1

[CmdletBinding()]
param(
    [string] $Market = 'en-GB',
    [switch] $Force,
    [switch] $Install,
    [int] $KeepArchiveDays = 30,
    [int] $MaxAttempts = 10,
    [int] $RetrySeconds = 30
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$TaskName      = 'Bing Wallpaper'
$InstallDir    = Join-Path $env:ProgramFiles 'Computer Repair Centre\Bing Wallpaper'
$StateKey      = 'HKCU:\Software\BingWallpaper'
$DesktopKey    = 'HKCU:\Control Panel\Desktop'
$WallpapersKey = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Explorer\Wallpapers'
$SpotlightKey  = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\DesktopSpotlight\Settings'
$DataDir       = Join-Path $env:LOCALAPPDATA 'BingWallpaper'
$LogFile       = Join-Path $DataDir 'BingWallpaper.log'
$ArchiveDir    = Join-Path $DataDir 'archive'
$ImagePath     = Join-Path $DataDir 'BingWallpaper.jpg'
$LegacyPath    = Join-Path ([Environment]::GetFolderPath('MyPictures')) 'BingWallpaper.jpg'

function Write-Log {
    param([string] $Message)

    $line = '{0:yyyy-MM-dd HH:mm:ss}  {1}' -f (Get-Date), $Message
    Write-Verbose $line
    Add-Content -Path $LogFile -Value $line -ErrorAction SilentlyContinue
}

function Initialize-Paths {
    foreach ($dir in @($DataDir, $ArchiveDir)) {
        if (-not (Test-Path $dir)) {
            New-Item -Path $dir -ItemType Directory -Force | Out-Null
        }
    }

    if ((Test-Path $LogFile) -and (Get-Item $LogFile).Length -gt 256KB) {
        Set-Content -Path $LogFile -Value (Get-Content $LogFile -Tail 200)
    }
}

function Uninstall-BingWallpaperApp {
    Get-Process -Name 'BingWallpaperApp', 'BingWallpaper' -ErrorAction SilentlyContinue |
        Stop-Process -Force -ErrorAction SilentlyContinue

    Get-AppxPackage -Name '*BingWallpaper*' -ErrorAction SilentlyContinue | ForEach-Object {
        Remove-AppxPackage -Package $_.PackageFullName -ErrorAction SilentlyContinue
        Write-Log "Removed the $($_.Name) package."
    }

    $uninstallKeys = @(
        'HKCU:\Software\Microsoft\Windows\CurrentVersion\Uninstall\*'
        'HKLM:\Software\Microsoft\Windows\CurrentVersion\Uninstall\*'
        'HKLM:\Software\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall\*'
    )

    foreach ($entry in Get-ItemProperty -Path $uninstallKeys -ErrorAction SilentlyContinue) {
        if (-not $entry.PSObject.Properties['DisplayName'] -or $entry.DisplayName -notlike 'Bing Wallpaper*') { continue }

        $code = $entry.PSChildName

        if ($code -match '^\{[0-9A-Fa-f-]{36}\}$') {
            $process = Start-Process -FilePath 'msiexec.exe' -ArgumentList "/x $code /qn /norestart" -Wait -PassThru
            Write-Log "Uninstalled $($entry.DisplayName) (msiexec exit $($process.ExitCode))."
        }
        elseif ($entry.PSObject.Properties['QuietUninstallString'] -and $entry.QuietUninstallString) {
            Start-Process -FilePath 'cmd.exe' -ArgumentList "/c `"$($entry.QuietUninstallString)`"" -Wait -WindowStyle Hidden
            Write-Log "Uninstalled $($entry.DisplayName)."
        }
        else {
            Write-Log "Couldn't uninstall $($entry.DisplayName) silently - no quiet uninstaller."
        }
    }
}

function Install-Task {
    Uninstall-BingWallpaperApp

    $target = Join-Path $InstallDir 'BingWallpaper.ps1'

    if (-not (Test-Path $InstallDir)) {
        New-Item -Path $InstallDir -ItemType Directory -Force | Out-Null
    }

    if ($PSCommandPath -ine $target) {
        Copy-Item -Path $PSCommandPath -Destination $target -Force
    }

    $oldCopy = Join-Path $DataDir 'BingWallpaper.ps1'
    if (Test-Path $oldCopy) {
        Remove-Item -Path $oldCopy -Force -ErrorAction SilentlyContinue
        Write-Log "Removed the old copy of the script from $oldCopy"
    }

    $arguments = "--headless powershell.exe -NoProfile -NonInteractive -ExecutionPolicy Bypass -WindowStyle Hidden -File `"$target`""
    $action    = New-ScheduledTaskAction -Execute 'conhost.exe' -Argument $arguments
    $atLogon       = New-ScheduledTaskTrigger -AtLogOn
    $atLogon.Delay = 'PT1M'

    $daily               = New-ScheduledTaskTrigger -Daily -At '09:00'
    $daily.StartBoundary = (Get-Date '09:00').ToString('s')

    $principal = New-ScheduledTaskPrincipal -GroupId 'S-1-5-32-545' -RunLevel Limited
    $settings  = New-ScheduledTaskSettingsSet -StartWhenAvailable -AllowStartIfOnBatteries -DontStopIfGoingOnBatteries `
        -MultipleInstances IgnoreNew -ExecutionTimeLimit (New-TimeSpan -Minutes 10)

    Register-ScheduledTask -TaskName $TaskName -Action $action -Trigger @($atLogon, $daily) -Principal $principal -Settings $settings -Force | Out-Null
    Write-Log "Registered the '$TaskName' task for $target (at logon and daily 09:00)."
}

function Get-RegistryValue {
    param([string] $Path, [string] $Name)

    $item = Get-ItemProperty -Path $Path -Name $Name -ErrorAction SilentlyContinue

    if (-not $item) { return $null }
    if (-not $item.PSObject.Properties[$Name]) { return $null }

    return $item.$Name
}

function Get-StateValue {
    param([string] $Name)

    Get-RegistryValue -Path $StateKey -Name $Name
}

function Set-StateValue {
    param([string] $Name, [string] $Value)

    if (-not (Test-Path $StateKey)) {
        New-Item -Path $StateKey -Force | Out-Null
    }

    Set-ItemProperty -Path $StateKey -Name $Name -Value $Value
}

function Test-WindowsWallpaper {
    param([string] $Path)

    $web = Join-Path $env:windir 'Web'

    return ($Path -like "$web\*") -or ($Path -like '*\IrisService\*')
}

function Get-TranscodedSource {
    $bytes = Get-RegistryValue -Path $DesktopKey -Name 'TranscodedImageCache'

    if (-not ($bytes -is [byte[]]) -or $bytes.Length -le 24) { return $null }

    $text = [Text.Encoding]::Unicode.GetString($bytes, 24, $bytes.Length - 24)

    return $text.Split([char] 0)[0].Trim()
}

function Get-WallpaperOwner {
    $lastSet = Get-StateValue -Name 'LastSetPath'

    if ([string]::IsNullOrWhiteSpace($lastSet)) {
        Write-Log 'No previous state - treating as first run.'
        return 'Ours'
    }

    $type = Get-RegistryValue -Path $WallpapersKey -Name 'BackgroundType'

    if ($type -eq 3) {
        Write-Log 'Wallpaper is Windows Spotlight - taking it back.'
        return 'Windows'
    }

    if ($type -eq 2) {
        Write-Log 'Wallpaper is a slideshow - user has taken over.'
        return 'User'
    }

    $current = Get-RegistryValue -Path $DesktopKey -Name 'WallPaper'

    if ([string]::IsNullOrWhiteSpace($current)) {
        Write-Log 'Wallpaper is empty (solid colour) - user has taken over.'
        return 'User'
    }

    $current = $current.Trim()

    if ($current -like '*TranscodedWallpaper*') {
        $source = Get-TranscodedSource

        if ($source -and (Test-WindowsWallpaper -Path $source)) {
            Write-Log "Wallpaper is a Windows theme ('$source') - taking it back."
            return 'Windows'
        }

        Write-Log 'Wallpaper is a slideshow or theme - user has taken over.'
        return 'User'
    }

    if ($current -ieq $lastSet) {
        return 'Ours'
    }

    if (Test-WindowsWallpaper -Path $current) {
        Write-Log "Wallpaper is a Windows default ('$current') - taking it back."
        return 'Windows'
    }

    Write-Log "Wallpaper is '$current', we last set '$lastSet' - user has taken over."
    return 'User'
}

function Get-BingImageInfo {
    $api = "https://www.bing.com/HPImageArchive.aspx?format=js&idx=0&n=1&mkt=$Market"

    Write-Log "Querying $api"

    $response = Invoke-RestMethod -Uri $api -UseBasicParsing
    $image    = $response.images[0]

    [pscustomobject]@{
        Urls      = @(
            'https://www.bing.com' + $image.urlbase + '_UHD.jpg'
            'https://www.bing.com' + $image.url
        )
        Copyright = $image.copyright
        StartDate = $image.startdate
    }
}

function Get-BingImage {
    param([string[]] $Urls, [string] $Destination)

    $temp = Join-Path $DataDir 'download.tmp'

    foreach ($url in $Urls) {
        try {
            Invoke-WebRequest -Uri $url -OutFile $temp -UseBasicParsing

            $size = (Get-Item $temp).Length

            if ($size -lt 10KB) {
                Write-Log "Rejected $url - only $size bytes."
                Remove-Item $temp -Force -ErrorAction SilentlyContinue
                continue
            }

            Write-Log ('Downloaded {0} ({1:N1} MB)' -f $url, ($size / 1MB))
            Move-Item -Path $temp -Destination $Destination -Force
            return $true
        }
        catch {
            Write-Log "Failed $url - $($_.Exception.Message)"
        }
    }

    return $false
}

function Set-Wallpaper {
    param([string] $Path)

    if (-not ('BingWallpaperNative' -as [type])) {
        Add-Type -TypeDefinition @'
using System.Runtime.InteropServices;

public class BingWallpaperNative {
    [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    public static extern int SystemParametersInfo(int uAction, int uParam, string lpvParam, int fuWinIni);
}
'@
    }

    Set-ItemProperty -Path $DesktopKey -Name 'WallpaperStyle' -Value '10'
    Set-ItemProperty -Path $DesktopKey -Name 'TileWallpaper'  -Value '0'

    $SPI_SETDESKWALLPAPER  = 0x0014
    $SPIF_UPDATEINIFILE    = 0x01
    $SPIF_SENDWININICHANGE = 0x02

    $result = [BingWallpaperNative]::SystemParametersInfo(
        $SPI_SETDESKWALLPAPER, 0, $Path, ($SPIF_UPDATEINIFILE -bor $SPIF_SENDWININICHANGE))

    if ($result -eq 0) {
        throw "SystemParametersInfo failed (error $([Runtime.InteropServices.Marshal]::GetLastWin32Error()))"
    }

    if (Test-Path $WallpapersKey) {
        Set-ItemProperty -Path $WallpapersKey -Name 'BackgroundType' -Value 0 -Type DWord
    }

    if (Test-Path $SpotlightKey) {
        Set-ItemProperty -Path $SpotlightKey -Name 'EnabledState' -Value 0 -Type DWord
    }
}

function Save-Archive {
    param([string] $StartDate)

    if ([string]::IsNullOrWhiteSpace($StartDate)) {
        Write-Log 'No startdate returned - skipping the archive copy.'
        return
    }

    $target = Join-Path $ArchiveDir "$StartDate.jpg"

    if (Test-Path $target) { return }

    Copy-Item -Path $ImagePath -Destination $target -Force
    Write-Log "Archived $StartDate.jpg"
}

function Remove-OldArchive {
    if ($KeepArchiveDays -le 0) { return }

    $cutoff  = (Get-Date).Date.AddDays(-$KeepArchiveDays)
    $culture = [Globalization.CultureInfo]::InvariantCulture
    $removed = 0

    foreach ($file in Get-ChildItem -Path $ArchiveDir -Filter '*.jpg' -ErrorAction SilentlyContinue) {
        $date = [datetime]::MinValue

        if (-not [datetime]::TryParseExact($file.BaseName, 'yyyyMMdd', $culture, 'None', [ref] $date)) {
            continue
        }

        if ($date -lt $cutoff) {
            Remove-Item -Path $file.FullName -Force -ErrorAction SilentlyContinue
            $removed++
        }
    }

    if ($removed -gt 0) {
        Write-Log "Pruned $removed image(s) older than $KeepArchiveDays days."
    }
}

function Invoke-WithRetry {
    param([scriptblock] $Action, [string] $What)

    for ($attempt = 1; $attempt -le $MaxAttempts; $attempt++) {
        try {
            $result = & $Action
            if ($result) { return $result }
            Write-Log "$What attempt $attempt/$MaxAttempts failed."
        }
        catch {
            Write-Log "$What attempt $attempt/$MaxAttempts failed - $($_.Exception.Message)"
        }

        if ($attempt -lt $MaxAttempts) {
            Start-Sleep -Seconds $RetrySeconds
        }
    }

    return $null
}

try {
    Initialize-Paths
    Write-Log "--- Starting (market $Market) ---"

    if ($Install) {
        Install-Task
    }

    if ($Force) {
        Write-Log 'Force specified - skipping the ownership check.'
        $owner = 'Forced'
    }
    else {
        $owner = Get-WallpaperOwner

        if ($owner -eq 'User') {
            Write-Log 'Leaving the wallpaper alone. Run with -Force to take over again.'
            exit 0
        }
    }

    [Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12

    $info = Invoke-WithRetry -What 'Metadata' -Action { Get-BingImageInfo }

    if ($null -eq $info) {
        Write-Log 'Giving up - no network.'
        exit 1
    }

    $previousPath = Get-StateValue -Name 'LastSetPath'
    $haveToday    = ((Get-StateValue -Name 'LastImageDate') -eq $info.StartDate) -and (Test-Path $ImagePath)

    if ($haveToday -and $owner -eq 'Ours') {
        Write-Log "Already showing today's image ($($info.StartDate))."
        exit 0
    }

    if ($haveToday) {
        Write-Log "Reapplying today's image ($($info.StartDate))."
    }
    elseif (-not (Invoke-WithRetry -What 'Download' -Action { Get-BingImage -Urls $info.Urls -Destination $ImagePath })) {
        Write-Log 'Could not download any image variant.'
        exit 1
    }

    Set-Wallpaper -Path $ImagePath

    Save-Archive -StartDate $info.StartDate
    Remove-OldArchive

    Set-StateValue -Name 'LastSetPath'   -Value $ImagePath
    Set-StateValue -Name 'LastImageDate' -Value $info.StartDate
    Set-StateValue -Name 'LastRunUtc'    -Value (Get-Date).ToUniversalTime().ToString('o')
    Set-StateValue -Name 'Copyright'     -Value $info.Copyright

    Write-Log "Set wallpaper: $($info.Copyright)"

    if ($previousPath -and ($previousPath -ieq $LegacyPath) -and (Test-Path $LegacyPath)) {
        Remove-Item -Path $LegacyPath -Force -ErrorAction SilentlyContinue
        Write-Log "Removed the old image from $LegacyPath"
    }

    exit 0
}
catch {
    Write-Log "Error: $($_.Exception.Message)"
    exit 1
}
