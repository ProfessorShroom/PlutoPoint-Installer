<p align="center">
  <img src="Resources/computerRepairCentre/computerRepairCentreLogo.png" alt="Computer Repair Centre Installer" height="300"/>
</p>

<p align="center"> 
  <a href="https://github.com/ProfessorShroom/PlutoPoint-Installer/releases"><img alt="Release" src="https://img.shields.io/github/v/release/ProfessorShroom/PlutoPoint-Installer?style=for-the-badge&label=release&color=8A2BE2&filter=v*"></a>
  <a href="https://github.com/ProfessorShroom/PlutoPoint-Installer/actions/workflows/build.yml"><img alt="Build" src="https://img.shields.io/github/actions/workflow/status/ProfessorShroom/PlutoPoint-Installer/build.yml?style=for-the-badge&label=build"></a>
  <img alt=".NET 10" src="https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge"> 
  <img alt="Arch" src="https://img.shields.io/badge/Arch-x64%2FARM-blue?style=for-the-badge"> 
  <img alt="Platform" src="https://img.shields.io/badge/platform-Windows%2010%2F11-0078D4?style=for-the-badge&logo=windows&logoColor=white"> 
  <a href="https://github.com/ProfessorShroom/PlutoPoint-Installer/blob/main/LICENSE.md"><img alt="License" src="https://img.shields.io/badge/license-Proprietary-red?style=for-the-badge"></a> 
</p>

## PlutoPoint Installer

**_Copyright © Charlie Howard 2016-2027 All rights reserved_**

A C#-based GUI installer for Windows 10/11, built on .NET 10 with an Avalonia UI. It also runs on Windows 11 on ARM (x64 build under emulation) and installs native ARM64 versions of apps where they exist.

Gives you the option to install the Computer Repair Centre OEM (location based) information, Bing Wallpapers, AnyDesk, BitDefender, Discord, Google Chrome, LibreOffice, Microsoft Office 2024 (Requires Product Key), Mozilla Firefox, Mozilla Thunderbird, NanaZip, Nvidia App, Steam, and VLC.

If run on Windows 10 or Windows 11 it disables Fast Startup and location tracking, sets File Explorer to open to "This PC" by default, hides the People icon, and hides recently used files and folders in File Explorer.

If run on Windows 11 it will also disable automatic device encryption.

Disables sleep and screen timeout while on AC power during the install, then restores the original setting once it's finished, so the computer can't fall asleep mid-install. The "power" box lets you disable sleep on AC power permanently instead.

### Screenshot

<p align="center">
  <img src="images/installer.png" alt="Computer Repair Centre Installer"/>
</p>

### Changelog

#### Latest Update

**Version 9.5.0.0**

- **_9.5.0.0_** Snow falls behind everything in the window from 1 December to 5 January, and slowly piles up along the bottom.
- **_9.5.0.0_** The little something for Christmas has moved. Look in the snow.
- **_9.5.0.0_** Holidays and birthdays no longer change the colours, icon or picture. Their messages, titles and sounds are still there.


#### Older Updates

<details markdown="1">
<summary><strong>Version 9.x - The .NET 10 Update</strong></summary>

**Version 9.4.1.0**

- **_9.4.1.0_** New darker blue-to-purple gradient background, matching [professorshroom.com](https://professorshroom.com).
- **_9.4.1.0_** "Computer Repair Centre" in the title is now light blue, so it stays readable on the new background. Holiday and birthday colours haven't changed.

**Version 9.4.0.0**

- **_9.4.0.0_** **Retry failed** button. If any apps fail, it appears next to Install and tries just those apps again, without redoing everything else. The summary is updated with the new results, and a ticked restart or shutdown goes ahead once nothing is left failed.
- **_9.4.0.0_** If something fails, the restart or shutdown at the end is cancelled, so you can see the summary and retry. The last line of the log also says how many failed.
- **_9.4.0.0_** A wrong password now lets you try again instead of closing the installer. Pressing Enter submits the password, and the password box is ready to type in straight away.
- **_9.4.0.0_** winget now has 10 minutes to install each app instead of 3. On a slow connection, big apps like LibreOffice could be stopped partway through, and the direct download could then clash with an install that was still running.
- **_9.4.0.0_** Every MSI installer now runs with /norestart, so none of them can restart the computer partway through. Before, only LibreOffice did.
- **_9.4.0.0_** NanaZip now installs if the Windows username has an apostrophe in it.

**Version 9.3.0.2 / 9.3.0.1 / 9.3.0.0**

- **_9.3.0.2_** Releases now use [ProfessorShroom[bot]](https://github.com/apps/professorshroom) as they should.
- **_9.3.0.1_** Workflow changes, now uses [ProfessorShroom[bot]](https://github.com/apps/professorshroom).
- **_9.3.0.0_** Bing Wallpaper is now our own script instead of Microsoft's Bing Wallpaper app. It sets Bing's image of the day at logon and every day at 9am, for every user on the PC.
- **_9.3.0.0_** Bing Wallpaper leaves the wallpaper alone if the customer picks their own, but takes it back from Windows defaults and Windows Spotlight.
- **_9.3.0.0_** Microsoft's Bing Wallpaper app is uninstalled when Bing Wallpaper is installed, so the two don't fight over the wallpaper.
- **_9.3.0.0_** The OEM support website links now go to computerrepaircentre.uk.
- **_9.3.0.0_** Removed the OEM logo, as Windows 11 no longer shows it. Any logo set by an older version is cleared.
- **_9.3.0.0_** Removed the Bing Wallpaper app and OEM logo links from Downloads.json.

**Version 9.2.0.0**

- **_9.2.0.0_** Discord, Google Chrome, Mozilla Firefox and Mozilla Thunderbird now have backup download links in Downloads.json, used if the normal download fails.
- **_9.2.0.0_** Google Chrome and Mozilla Firefox on ARM64 have their own backup links.
- **_9.2.0.0_** NanaZip now downloads the latest release from GitHub, and only uses the link in Downloads.json as a backup.
- **_9.2.0.0_** All backup download links in Downloads.json are now grouped under "fallback", with ARM64 ones under "fallback" > "arm64".
- **_9.2.0.0_** Removed the old SHA-256 Passwords.json and IPs.json. PasswordsV2.json and IPsV2.json are now called Passwords.json and IPs.json.

**Version 9.1.0.0**

- **_9.1.0.0_** Added a little something for Christmas.
- **_9.1.0.0_** The next app now downloads while the current one is installing.
- **_9.1.0.0_** winget now gets ready as soon as the installer opens, instead of when the first app needs it.
- **_9.1.0.0_** Apps installed with winget are now checked with a quick file and registry check, and only fall back to asking winget if that doesn't find them.
- **_9.1.0.0_** Checking whether NanaZip is installed no longer starts PowerShell.
- **_9.1.0.0_** The list of installed programs is now read once and reused until something is installed or removed.
- **_9.1.0.0_** The window now opens without waiting for the CPU and GPU check, and the CPU and GPU are checked at the same time.
- **_9.1.0.0_** Startup is faster because the installer is now built with ReadyToRun.
- **_9.1.0.0_** The public IP address is now requested from all services at once, and the shop list loads at the same time.
- **_9.1.0.0_** Shop and password hashes are now checked in parallel, and the password list loads in the background when the shop isn't recognised.
- **_9.1.0.0_** Only IPv4 addresses are now used to recognise the shop.
- **_9.1.0.0_** The install log now keeps its file open and adds new lines to the window in batches, so it no longer slows down as the log grows.
- **_9.1.0.0_** The README screenshot now always uses the normal theme, instead of whichever holiday or birthday it is when it's taken.

**Version 9.0.0.0 - The .NET 10 Update**

- **_9.0.0.0_** AMD Chipset Drivers, AMD Software: Adrenalin Edition and Nvidia App are now skipped if they're already installed.
- **_9.0.0.0_** Installers that get stuck are now stopped after 10 minutes, or 20 minutes for BitDefender, Microsoft Office 2024 and AMD Software: Adrenalin Edition.
- **_9.0.0.0_** Downloads that receive nothing for 60 seconds now fail and retry instead of waiting forever.
- **_9.0.0.0_** Cancel now stops downloads straight away. While an app is installing it becomes Force Stop, which ends that installer.
- **_9.0.0.0_** Beta builds now have a β badge.
- **_9.0.0.0_** Updated to .NET 10 and Avalonia 12.2.0.
- **_9.0.0.0_** Passwords and shop IP addresses are now checked using salted PBKDF2-SHA512 hashes instead of plain SHA-256.
- **_9.0.0.0_** Beta builds no longer use orange, and now show holidays and birthdays.
- **_9.0.0.0_** Long titles now shrink to fit instead of running into the OEM dropdown.
- **_9.0.0.0_** Windows settings are now applied separately, so one failing no longer skips the rest.
- **_9.0.0.0_** Closing or restarting during an install now stops it, puts the sleep settings back and deletes the downloaded files first.
- **_9.0.0.0_** The launcher now carries on to the installer if it can't check for or download its own update.
- **_9.0.0.0_** The launcher's backup download link now uses HTTPS.
- **_9.0.0.0_** Split the main window's code into smaller files, and added tests.
- **_9.0.0.0_** The changelog in the README is now made from CHANGELOG.md automatically.
- **_9.0.0.0_** The launcher now gets its version from its release tag.
- **_9.0.0.0_** Download links are now checked every week.
- **_9.0.0.0_** Fixed the window freezing during winget checks.
- **_9.0.0.0_** Fixed Empty Recycle Bin always saying it worked.
- **_9.0.0.0_** Fixed Close cancelling shutdowns the installer didn't schedule.
- **_9.0.0.0_** Fixed the year range in the copyright workflow's commit message.

</details>

<details markdown="1">
<summary><strong>Version 8.x - The Reliability Update</strong></summary>

**Version 8.1.1.1 / 8.1.1.0**

- **_8.1.1.1_** The progress bar is now purple instead of see-through black, and matches the colours of each holiday and birthday.
- **_8.1.1.1_** The shine on the progress bar now goes all the way across.
- **_8.1.1.0_** Made the "Computer Repair Centre Installer" title larger.

**Version 8.1.0.0**

- **_8.1.0.0_** "Computer Repair Centre" in the title now uses the Neo Tech font, the same as the Computer Repair Centre website.
- **_8.1.0.0_** "Computer Repair Centre" in the title now has a colour gradient, it changes colour for each holiday and birthday.
- **_8.1.0.0_** The rest of the installer now uses the Ubuntu font, including the install log, which used Consolas.
- **_8.1.0.0_** The Ubuntu and Neo Tech fonts are now built into the installer, so they show even if the computer doesn't have them installed.
- **_8.1.0.0_** Redesigned the Software and Utilities boxes to match the install log, with see-through rounded backgrounds instead of outlines and the headings centred inside. The tops of all three boxes now line up.
- **_8.1.0.0_** The Software and Utilities headings are now white, and change colour with holidays and birthdays like the title does.

**Version 8.0.0.0 - The Reliability Update**

- **_8.0.0.0_** The OS label is no longer a few pixels above Current location due to the emjoi, as they are now one text block.
- **_8.0.0.0_** Rebuilt how apps are installed. Every app now goes through the same steps, so they all behave the same way.
- **_8.0.0.0_** After installing, each app is checked to make sure it's actually there. If the installer said it worked but the app can't be found, it's shown as "Unverified" in the summary.
- **_8.0.0.0_** Already installed apps are now also found from Windows' installed programs list, so apps installed somewhere else (like Steam on another drive) aren't reinstalled.
- **_8.0.0.0_** NanaZip is now detected from Windows' app list instead of searching the WindowsApps folder.
- **_8.0.0.0_** A failed download no longer crashes the installer. That app is marked as failed and the rest carry on.
- **_8.0.0.0_** If the latest LibreOffice version can't be found, it now uses the backup download instead of stopping the whole install.
- **_8.0.0.0_** The LibreOffice backup link now comes from Downloads.json (libreoffice.professorshroom.com) instead of an old hard-coded link.
- **_8.0.0.0_** The installer now waits for the download links to load, instead of crashing if Install was clicked too quickly.
- **_8.0.0.0_** The Install button is greyed out while installing, so it can't be run twice at once.
- **_8.0.0.0_** While installing, the Install button becomes a Cancel button. Cancelling stops the install after the current step, marks the remaining apps as skipped and still puts the sleep settings back.
- **_8.0.0.0_** Google Chrome's install and the LibreOffice version check no longer freeze the window.
- **_8.0.0.0_** If the OEM logo can't be downloaded, the shop details are still set.
- **_8.0.0.0_** Moving the taskbar no longer crashes if its registry key is missing.
- **_8.0.0.0_** AMD options on ARM devices now show as skipped instead of failed.
- **_8.0.0.0_** The Nvidia App download now retries if it fails.
- **_8.0.0.0_** VLC Media Player is now counted in the progress bar, and the progress bar starts from zero if Install is run again.
- **_8.0.0.0_** Downloads now use HttpClient instead of the old WebClient.
- **_8.0.0.0_** Updated Avalonia to 11.3.23.
- **_8.0.0.0_** The standard and beta launchers are now built from one project.
- **_8.0.0.0_** update.xml and updateBeta.xml are now updated automatically when a new launcher is released.
- **_8.0.0.0_** The installer release workflow now uses setup-dotnet v5.
- **_8.0.0.0_** Fixed sleep not actually being turned off during the install. The original sleep and screen timeout settings are now saved and put back afterwards, even if the install stops early.
- **_8.0.0.0_** Fixed the power button setting not taking effect.
- **_8.0.0.0_** Fixed the password not being asked for if the location check failed or hadn't finished yet.
- **_8.0.0.0_** Fixed the location not showing in the log.
- **_8.0.0.0_** Fixed Google Chrome sometimes being marked as both failed and installed.

</details>

<details markdown="1">
<summary><strong>Version 7.x - The .NET 8 / Avalonia Update</strong></summary>

**Version 7.1.0.2 / 7.1.0.1 / 7.1.0.0**

- **_7.1.0.2_** Now deletes the beta launcher too.
- **_7.1.0.1_** Organised all software alphabetically.
- **_7.1.0.0_** Beta launcher now picks the newest installer from GitHub, whether that's a beta or a full release.
- **_7.1.0.0_** If a full release has the same or a higher version than the latest beta, the beta launcher downloads the release instead, so it can be used as a main launcher.
- **_7.1.0.0_** Both launchers shows which version they're downloading.
- **_7.1.0.0_** If GitHub can't be reached, the beta launcher falls back to the latest release instead of failing.
- **_7.1.0.0_** Beta launcher no longer uses the crcinstallerbeta.professorshroom.com link.
- **_7.1.0.0_** Betas are now tagged like v7.1.0.0b1 and published as GitHub pre-releases, so the standard launcher never downloads them.
- **_7.1.0.0_** Launcher releases and the installer-latest release no longer take GitHub's "Latest" label from the current installer release.
- **_7.1.0.0_** Fixed the release badge in the README picking up launcher releases.

**Version 7.0.8.3 / 7.0.8.2 / 7.0.8.1 / 7.0.8.0**

- **_7.0.8.3_** Expanded the Window as now there's two extra icons it needs more space.
- **_7.0.8.2_** Fixed crash caused by .ico files instead of .png.
- **_7.0.8.1_** Added a crash handler.
- **_7.0.8.0_** Added AMD Chipset Drivers as an install option, ticked automatically when an AMD CPU is detected.
- **_7.0.8.0_** Added AMD Software: Adrenalin Edition as an install option, ticked automatically when an AMD GPU is detected (including Radeon graphics built into Ryzen CPUs).
- **_7.0.8.0_** AMD Chipset Drivers download the latest version from AMD, with backup links if it can't be found, and install silently.
- **_7.0.8.0_** AMD Software: Adrenalin Edition uses AMD's auto-detect installer, so it picks the right driver for the graphics card. It's skipped if the download link can't be found.
- **_7.0.8.0_** AMD downloads now send the right headers so AMD's site allows them, and anything that isn't a real installer is rejected.
- **_7.0.8.0_** AMD options are skipped on ARM devices.
- **_7.0.8.0_** AMD GPU detection now only matches AMD graphics hardware, not AMD chipset devices.

**Version 7.0.7.0**

- **_7.0.7.0_** Added a backup Nvidia App download link to Downloads.json, so it can be updated without a new release.
- **_7.0.7.0_** Intel and AMD GPU detection now use the same vendor ID check, so they no longer give false matches on names like "Core" or "Xe".
- **_7.0.7.0_** The Nvidia App installer now downloads straight to disk instead of into memory.
- **_7.0.7.0_** A failed Nvidia App download no longer stops the rest of the install. It's marked as failed and the other apps carry on.
- **_7.0.7.0_** Nvidia App is only marked as installed if the installer finishes successfully.
- **_7.0.7.0_** Fixed Nvidia GPUs not being detected on laptops and fresh installs without an Nvidia driver. Detection now uses PCI vendor IDs instead of adapter names.
- **_7.0.7.0_** Fixed "Could not find Nvidia App download link". The installer now looks like a browser to Nvidia's site and checks several Nvidia pages for the link.

**Version 7.0.6.3 / 7.0.6.2 / 7.0.6.1 / 7.0.6.0**

- **_7.0.6.3_** Winget now puts two files on the Desktop, both .lock files, so the installer deletes them afterwards.
- **_7.0.6.2_** Added Steam and Discord to taskbar if installed.
- **_7.0.6.1_** Tweaked dialog during Microsoft Office 2024 install.
- **_7.0.6.1_** The Office installer is now silent.
- **_7.0.6.1_** Fixed Outlook not being placed on the desktop and taskbar due to it being called "Outlook (classic)".
- **_7.0.6.0_** Added Microsoft Office 2024 Pro Plus as an install option (requires product key).
- **_7.0.6.0_** If Microsoft Office 2024 is selected it skips LibreOffice (if ticked) and uninstalls LibreOffice if it's already installed.
- **_7.0.6.0_** If Microsoft Office 2024 is installed it will place desktop and taskbar icons.

**Version 7.0.5.0**

- **_7.0.5.0_** Added ARM64 support. Apps that now have a native ARM64 version will install that rather than the x64 version. Not all currently do, so they will still install the x64 version which runs under emulation on Windows 11 anyway.
- **_7.0.5.0_** Removed Bing Wallpapers fom winget as it wasn't setting the wallpaper by default which defeats the purpose.

**Version 7.0.4.2 / 7.0.4.1 / 7.0.4.0**

- **_7.0.4.2_** Changed Chandler's Ford's hours.
- **_7.0.4.1_** Corrected cursor size from 20 to 32 as it's being set in decimal not hex.
- **_7.0.4.0_** If the power box is not checked the installer will now set the screen and sleep timeout back to Windows 11 defaults rather 10 and 20 minutes respectively.

**Version 7.0.3.1 / 7.0.3.0**

- **_7.0.3.1_** Corrected registry key used to change cursor size.
- **_7.0.3.0_** Now resets the cursor size to the default 20, as someone keeps making cursors massive.

**Version 7.0.2.1 / 7.0.2.0**

- **_7.0.2.1_** Changed Romsey opening hours on Saturdays to prepare for upcoming change.
- **_7.0.2.0_** Added a per-event text colour so button and title text stays readable against lighter holiday themes — fixes washed-out white text on Pluto's Birthday, Valentine's Day, Duck Day, Dachshund Day, Pancake Day, and birthdays.
- **_7.0.2.0_** Gave Beta builds their own orange colour scheme (background gradient, buttons, and title) matched to the Beta logo, instead of the default blue/purple.
- **_7.0.2.0_** Beta builds now skip seasonal/holiday theming entirely, so Beta branding and holiday colours never clash.
- **_7.0.2.0_** Seasonal events can now update the window title too (e.g. "Merry Christmas!"), not just the install log.

**Version 7.0.1.4 / 7.0.1.3 / 7.0.1.2 / 7.0.1.1 / 7.0.1.0**

- **_7.0.1.4_** Fixed "Last updated on" showing today's date instead of the actual build date — it was reading the exe's filesystem timestamp, which resets whenever the file is downloaded. Now the build date is baked at compile time via AssemblyUpdateDateAttribute.
- **_7.0.1.3_** File Explorer will now open to "This PC" by default on Windows 11 too, not just Windows 10.
- **_7.0.1.2_** Made values nullable.
- **_7.0.1.1_** Version number correction.
- **_7.0.1.0_** Added a seperate Beta launcher with auto update just like the release launcher for easier maintenance.
- **_7.0.1.0_** Added Beta branding to all beta builds to make them easier to identify.
- **_7.0.1.0_** Removed Firefox's new auto-start with Windows feature as that's just annoying.

**Version 7.0.0.0 - The .NET 8 / Avalonia Update**

- **_7.0.0.0_** Added a dropdown to manually override which shop's OEM info gets installed, separate from the automatic IP-based location check — the automatic check still decides whether the password prompt is needed, the dropdown only affects which shop's info gets written.
- **_7.0.0.0_** Added a label next to Location that tells you the OS the installer is being run on.
- **_7.0.0.0_** Migrated the whole installer from .NET Framework 4.8 to .NET 8.
- **_7.0.0.0_** Dropped support for Windows 7, 8, and 8.1 — .NET 8 doesn't run on them at all.
- **_7.0.0.0_** Rewritten the entire GUI from WinForms to Avalonia.
- **_7.0.0.0_** The build date will now automatically be set whenever the installer is built.

</details>

<details markdown="1">
<summary><strong>Version 6.x - The C# Rewrite</strong></summary>

**Version 6.9.0.1 / 6.9.0.0 - The Winget Update**

- **_6.9.0.1_** Fixed hang caused by winget first-time run.
- **_6.9.0.0_** Added winget as the first attempt for Chrome, Firefox, Thunderbird, LibreOffice, AnyDesk, Discord, Steam, VLC, and Bing Wallpaper — falls back automatically to the existing direct-download method if winget is unavailable or the install can't be verified.
- **_6.9.0.0_** Nvidia App and BitDefender are unaffected and continue to use their existing install methods only.
- **_6.9.0.0_** winget installs are independently verified afterward via winget list rather than trusting its exit code, since winget's exit codes are unreliable.
- **_6.9.0.0_** All required unattended-install flags are set (--accept-package-agreements, --accept-source-agreements, --disable-interactivity), so first-run license/source prompts can't hang the install on a fresh machine.

**Version 6.8.0.0 - The Class Update 2**

- **_6.8.0.0_** Added download retry (up to 3 attempts with backoff) for app installers, so a flaky connection no longer fails the whole install outright.
- **_6.8.0.0_** Added an end-of-run summary showing what succeeded, what was skipped, and what failed.
- **_6.8.0.0_** Added persistent install logging to disk (%LocalAppData%\ComputerRepairCentre\Logs) so a completed run can be reviewed after the fact.
- **_6.8.0.0_** Taskbar layout applies cleanly on next reboot/sign-in with no visible console window, and cleans up after itself automatically.
- **_6.8.0.0_** Centralised Computer Repair Centre OEM info into a single shared method — shop logo and manufacturer name no longer duplicated per location.
- **_6.8.0.0_** Moved PasswordHashes, LocationHashes, DownloadUrls, FileDeletionHelper, and PasswordForm out of the main form file into their own classes under Models/ and UI/.
- **_6.8.0.0_** Fixed AnyDesk detection incorrectly reporting as not installed, causing unnecessary reinstalls.
- **_6.8.0.0_** Removed a redundant LibreOffice version check that ran on startup and blocked the UI.

**Version 6.7.4.3 / 6.7.4.2 / 6.7.4.1 / 6.7.4.0**

- **_6.7.4.3_** Taskbar XML file is removed after first reboot to prevent constant app pinning.
- **_6.7.4.2_** If LibreOffice is installed Desktop icons will be created for Writer and Calc.
- **_6.7.4.1_** Added File Explorer to taskbar pinning.
- **_6.7.4.0_** Added "Pin apps to taskbar" option — dynamically pins Chrome, Firefox, Thunderbird, and LibreOffice Writer/Calc based on what was actually installed, replacing the default Windows/Edge pins.
- **_6.7.4.0_** Removed old icon files no longer being used.

**Version 6.7.3.0**

- **_6.7.3.0_** Removed HP Hotkey Support as its no longer used.

**Version 6.7.2.0**

- **_6.7.2.0_** When refurb is selected, the power button function will be set to shutdown rather than sleep.

**Version 6.7.1.2 / 6.7.1.1 / 6.7.1.0**

- **_6.7.1.2_** Renamed Launcher exe.
- **_6.7.1.1_** Made the powercfg commands silent.
- **_6.7.1.0_** Added Custura.
- **_6.7.1.0_** Added an auto-update feature to the launcher so it will update itself when a new version is released.
- **_6.7.1.0_** Moved working directory from the root of C:/ to %localappdata%/ComputerRepairCentre.
- **_6.7.1.0_** Moved OEM information to C:\ProgramData\Computer Repair Centre\OEM\.

**Version 6.7.0.0 - The Sound/Class Update**

- **_6.7.0.0_** Moved most classes to their own files for easier editing and maintenance.
- **_6.7.0.0_** Reworked the sound system to allow for easier adding of new sounds and to allow for different sounds to be played on different events.
- **_6.7.0.0_** Moved from wav files to NAudio for smaller file sizes and better sound quality.
- **_6.7.0.0_** Reworked the way the installer checks for holidays and birthdays to allow for easier adding of new holidays and birthdays.

**Version 6.6.6.2 / 6.6.6.1 / 6.6.6.0**

- **_6.6.6.2_** Added /norestart to LibreOffice installer.
- **_6.6.6.1_** Moved the progress bar down sligtly as it was slightly misaligned with the buttons.
- **_6.6.6.0_** Reworked the font system.
- **_6.6.6.0_** Removed rounded buttons and progress bar, moved back to a square look. Square is back in fashion.

**Version 6.6.5.0**

- **_6.6.5.0_** Added May the 4th.

**Version 6.6.4.1 / 6.6.4.0**

- **_6.6.4.1_** Fixed a typo with the VLC path causing a crash.
- **_6.6.4.0_** Removed "Remove Windows AI & Copilot" as it's unreliable.
- **_6.6.4.0_** Removed Microsoft Office 2007, finally!

**Version 6.6.3.6 / 6.6.3.5 / 6.6.3.4 / 6.6.3.3 / 6.6.3.2 / 6.6.3.1 / 6.6.3.0**

- **_6.6.3.6_** Updated the way the installer gets the current LibreOffice version.
- **_6.6.3.5_** Fixed progress bar not completing.
- **_6.6.3.4_** Forgot to remove one instance of NanaZipExe in Microsoft Office 2007.
- **_6.6.3.3_** Moved NanaZip exe string out of the if statement, so it can be used across the installer.
- **_6.6.3.2_** Updated NanaZip exe name due to new version.
- **_6.6.3.1_** Small cleanup of code.
- **_6.6.3.1_** Tweaked GUI for neater layout.
- **_6.6.3.0_** Added custom rounded buttons.
- **_6.6.3.0_** Resized buttons for a more modern look.
- **_6.6.3.0_** Rewritten IP hash check with HttpClient instead of WebClient.
- **_6.6.3.0_** Moved password hash check to a json file for easier access.
- **_6.6.3.0_** Reworked the text box slightly to allow redrawing when GUI is resized.
- **_6.6.3.0_** Moved download URL's to a json to allow for easier changing of URL's if needed.
- **_6.6.3.0_** Removed shutdown button as it wasn't very useful.

**Version 6.6.2.0**

- **_6.6.2.0_** Added a fallback download for LibreOffice as their server is a bit flakey and the installer will sometimes hang if it cannot download the latest msi.

**Version 6.6.1.0**

- **_6.6.1.0_** Added gradient support to the rounded boxes.

**Version 6.6.0.0 - The Gradient Update**

- **_6.6.0.0_** Added gradient background.
- **_6.6.0.0_** Added a custom rounded progress bar with gradient support.
- **_6.6.0.0_** Changed RichTextBox to a label within a panel to allow transparency.
- **_6.6.0.0_** Made all objects transparent.
- **_6.6.0.0_** Reconfigured AppendText to support label and panel.
- **_6.6.0.0_** Moved the rounded group box to its own cs file.

**Version 6.5.4.1 / 6.5.4.0**

- **_6.5.4.1_** Corrected minor typo.
- **_6.5.4.0_** Restructured birthday control so its easier to add and remove.
- **_6.5.4.0_** Restructured holiday/event images so its easier to scale and simpler to add and remove.
- **_6.5.4.0_** Did someone say duck?

**Version 6.5.3.0**

- **_6.5.3.0_** Added a checkbox for aligning the taskbar to the left on Windows 11 like previous versions, instead of just doing it automatically. This box is checked by default.

**Version 6.5.2.0**

- **_6.5.2.0_** Slightly increased Install button size.
- **_6.5.2.0_** Removed taskbar pinning feature as it just wasn't reliable.

**Version 6.5.1.0**

- **_6.5.1.0_** Added test button for easier testing of new features.
- **_6.5.1.0_** The installer will now pin Google Chrome, Mozilla Firefox and Mozilla Thunderbird to the taskbar if installed.
- **_6.5.1.0_** If Google Chrome or Mozilla Firefox are installed then Microsoft Edge will be unpinned from the taskbar.

**Version 6.5.0.0**

- **_6.5.0.0_** Moved all URL's to my NextCloud as FTP was a pain.
- **_6.5.0.0_** Changed the way IP's are stored. They are now stored in a json file, hashed for security; this makes changing them a lot easier.
- **_6.5.0.0_** Moved location text to run rather than install.

**Version 6.4.8.0**

- **_6.4.8.0_** Added shutdown button.
- **_6.4.8.0_** Moved Version/Readme link to [professorshroom.com](https://professorshroom.com)

**Version 6.4.7.2 / 6.4.7.1 / 6.4.7.0**

- **_6.4.7.2_** Added a logic check to shutdown and restart check boxes so they both can't selected at the same time.
- **_6.4.7.2_** Fixed a few more lines missing emojis.
- **_6.4.7.1_** Added line to let you know that copilot is being removed.
- **_6.4.7.1_** Fixed a few lines missing emojis.
- **_6.4.7.0_** Copilot should now be removed with the rest of the Windows AI components.
- **_6.4.7.0_** Fixed Ubuntu font not applying to every line.

**Version 6.4.6.1 / 6.4.6.0**

- **_6.4.6.1_** Simplified adding text to text box.
- **_6.4.6.0_** Converted the main installer text box to a rich text box.

**Version 6.4.5.0**

- **_6.4.5.0_** Changed taskbar to align to the left in Windows 11.
- **_6.4.5.0_** Tried to fix font not setting in text box.

**Version 6.4.4.0**

- **_6.4.4.0_** Removal of Windows AI will now only run if the operating system is Windows 11.

**Version 6.4.3.1 / 6.4.3.0**

- **_6.4.3.1_** Corrected a font style for the installer text box.
- **_6.4.3.0_** Changed font.
- **_6.4.3.0_** Re-enabled remove Windows AI.

**Version 6.4.2.0**

- **_6.4.2.0_** Added shutdown button to shutdown computer when installation is complete.
- **_6.4.2.0_** Remade all icons along the bottom of the installer.

**Version 6.4.1.2 / 6.4.1.1 / 6.4.1.0**

- **_6.4.1.2_** Added New Year sound.
- **_6.4.1.1_** Added New Year colours and image.
- **_6.4.1.1_** Corrected version number.
- **_6.4.1.0_** Re-enabled Windows AI Removal.
- **_6.4.1.0_** Rewritten how the holiday themed image is drawn to reduce CPU usage and lag.

**Version 6.4.0.1 / 6.4.0.0**

- **_6.4.0.1_** Disabled Windows AI Removal temporarily to try and fix slow loading.
- **_6.4.0.0_** Added different icons for different national holidays, and Pluto's birthday.

**Version 6.3.1.0**

- **_6.3.1.0_** Added remove AI check box. When selected will remove all AI components from Windows 11.

**Version 6.3.0.0**

- **_6.3.0.0_** Updated all Computer Repair Centre icons.

**Version 6.2.2.0**

- **_6.2.2.0_** Added New Year check.

**Version 6.2.1.0**

- **_6.2.1.0_** Added Christmas songs.

**Version 6.2.0.1 / 6.2.0.0**

- **_6.2.0.1_** Fixed Nvidia silent install.
- **_6.2.0.0_** Slightly redesigned the GUI to make it a bit nicer and more organised.
- **_6.2.0.0_** Removed AMD check box as the way AMD design thier installer makes it impossible download and install silently. I might readd later, all the detection code is there still.

**Version 6.1.18.1 / 6.1.18.0**

- **_6.1.18.1_** Changed Nvidia downloader to match AMD.
- **_6.1.18.1_** Fixed AMD software URL.
- **_6.1.18.0_** Added Intel CPU and GPU checker just incase I want to add those in the future, if ARC becomes more mainstream.
- **_6.1.18.0_** Moved Windows version check to before you click install, like the hardware checks are.
- **_6.1.18.0_** Removed some unused flags.

**Version 6.1.17.0**

- **_6.1.17.0_** Added check box to empty the recycle bin on completion.
- **_6.1.17.0_** Added AMD hardware checker just like Nvidia.
- **_6.1.17.0_** Updated Nvidia icon.
- **_6.1.17.0_** Updated Office 2007 icon.

**Version 6.1.16.1 / 6.1.16.0**

- **_6.1.16.1_** I never updated app.manifest to include support OS', so I added Windows 10 and 11.
- **_6.1.16.1_** Removed click sound, as I don't like it.
- **_6.1.16.0_** Added custom update date attribute.
- **_6.1.16.0_** Fixed last updated line. It now shows the day the installer was updated rather than just the current day.

**Version 6.1.15.0**

- **_6.1.15.0_** Added a location check label.
- **_6.1.15.0_** Fixed sounds not playing correctly.

**Version 6.1.14.1 / 6.1.14.0**

- **_6.1.14.1_** Added multiple password support for IP check, this will allow temporary usaged by multiple different people if needed.
- **_6.1.14.0_** Added password protection if the installer is run from a different IP address from one of the listed safe IP's.
- **_6.1.14.0_** IP addresses are now encrypted.

**Version 6.1.13.0**

- **_6.1.13.0_** Added button click and hover sounds.

**Version 6.1.12.6 / 6.1.12.5 / 6.1.12.4 / 6.1.12.3 / 6.1.12.2 / 6.1.12.1 / 6.1.12.0**

- **_6.1.12.6_** Added a couple more world days.
- **_6.1.12.5_** Made the birthday sound quieter.
- **_6.1.12.4_** Fixed national Dachshund day date.
- **_6.1.12.3_** Added national Dachshund day.
- **_6.1.12.2_** Added automatically changing build date & version number.
- **_6.1.12.1_** Updated GitHub download URL's.
- **_6.1.12.0_** Updated launcher exe, changed download URL to crcinstaller.professorshroom.com to allow URL changes in the future.

**Version 6.1.11.2 / 6.1.11.1 / 6.1.11.0**

- **_6.1.11.2_** Fixed LibreOffice URL.
- **_6.1.11.1_** Fixed error causing all birthdays to display as Charlie.
- **_6.1.11.0_** Changed Google Chrome URL to Google's own latest enterprise download link.
- **_6.1.11.0_** Changed Mozilla Thunderbird URL to Mozilla's own latest download link.

**Version 6.1.10.0**

- **_6.1.10.0_** Added LibreOffice version checker with the same logic used for Nvidia App to download the latest version.
- **_6.1.10.0_** Changed Discord URL to Discord's own latest download link.
- **_6.1.10.0_** Changed Mozilla Firefox URL to Mozilla's own latest download link.

**Version 6.1.9.1 / 6.1.9.0**

- **_6.1.9.1_** Fixed typo with Nvidia App exe.
- **_6.1.9.0_** Installer will check if the computer has an Nvidia GPU and install the Nvidia App if it does. This can be disabled if the user wants.

**Version 6.1.8.5 / 6.1.8.4 / 6.1.8.3 / 6.1.8.2 / 6.1.8.1 / 6.1.8.0**

- **_6.1.8.5_** Updated Romsey IP as we now finally have a decent ISP.
- **_6.1.8.4_** Added national puffin day. We missed out this year, sad.
- **_6.1.8.3_** Fixed pancake day date.
- **_6.1.8.2_** Changed Google Chrome and NanaZip file names to make future updates easier.
- **_6.1.8.2_** Updated Google Chrome.
- **_6.1.8.2_** Updated VLC Media Player.
- **_6.1.8.1_** Fixed a typo in VLC Media Players installation.
- **_6.1.8.0_** Added VLC Media Player, for Adam.

**Version 6.1.7.1 / 6.1.7.0**

- **_6.1.7.1_** Added pancake day.
- **_6.1.7.1_** Changed some text in NanaZip to make it align better with other text.
- **_6.1.7.0_** Updated LibreOffice.
- **_6.1.7.0_** Updated Mozilla Firefox.
- **_6.1.7.0_** Updated Mozilla ThunderBird.
- **_6.1.7.0_** Updated NanaZip.
- **_6.1.7.0_** NanaZip now checks the installation folder dynamically which should allow NanaZip to update and not break the current scripts.

**Version 6.1.6.2 / 6.1.6.1 / 6.1.6.0**

- **_6.1.6.2_** Updated the icons I replaced yesterday, as they were too big.
- **_6.1.6.1_** Disabled automatic restart.
- **_6.1.6.1_** Replaced some icons.
- **_6.1.6.0_** Added Valentines day colours and also images for every holiday.

**Version 6.1.5.0**

- **_6.1.5.0_** Fixed Microsoft Office 2007 causing an error when extracting - will now compelte extraction to the Desktop as designed.

**Version 6.1.4.0**

- **_6.1.4.0_** Reverted to 6.1.2.8 as Office was not causing the crash.
- **_6.1.4.0_** Removed end task in the taskbar as that seemed to be causing issues, I may add it back in when I find out why.

**Version 6.1.3.0**

- **_6.1.3.0_** Microsoft Office 2007 will no longer extract, it will just copy to the Desktop.

**Version 6.1.2.8 / 6.1.2.7 / 6.1.2.6 / 6.1.2.5 / 6.1.2.4 / 6.1.2.3 / 6.1.2.2 / 6.1.2.1 / 6.1.2.0**

- **_6.1.2.8_** Removed LibreOffice XCD file as it was causing issue with LibreOffice opening.
- **_6.1.2.7_** Tried to fix the installer not being deleted on the Desktop.
- **_6.1.2.6_** Made file deleted async to avoid hanging on larger files like BitDefender.exe.
- **_6.1.2.6_** Removed auto arrange Desktop icons as I cannot get it to work, I don't think it's possible.
- **_6.1.2.5_** Added a check for the EXE version of AnyDesk too just incase it is already installed, no point having both.
- **_6.1.2.5_** Fixed BitDefender crash.
- **_6.1.2.4_** Fixed BitDefender URL being incorrect so not installing.
- **_6.1.2.4_** Fixed AnyDesk installation check, the MSI installer installs to a different location than the EXE for some reason.
- **_6.1.2.3_** Added line to state the last date the installer was updated.
- **_6.1.2.3_** Updated power icon.
- **_6.1.2.3_** Tried another fix for auto arrange Desktop icons.
- **_6.1.2.2_** Fixed a typo in the launcherPath causing the launcher not to delete on the Desktop.
- **_6.1.2.1_** Attempted to fix deleting the launcher on the Desktop.
- **_6.1.2.1_** Attempted to fix auto arrange Desktop icons.
- **_6.1.2.0_** Will now delete launcher file on the Desktop if it exists.
- **_6.1.2.0_** Attempted to auto arrange Desktop icons for a cleaner look, unsure if this will work, if it doesn't work I will remove it.

**Version 6.1.1.2 / 6.1.1.1 / 6.1.1.0**

- **_6.1.1.2_** Changed how the progress bar works to prevent crashes in the future.
- **_6.1.1.1_** Made NanaZip installation async.
- **_6.1.1.1_** Fixed crash caused by HP Hotkey Support progress bar.
- **_6.1.1.0_** Added HP Hotkey Support.

**Version 6.1.0.0**

- **_6.1.0.0_** Added AnyDesk, BitDefender, Discord, Mozilla Thunderbird, and Steam.
- **_6.1.0.0_** Added Microsoft Office 2007, which extracts to the Desktop only (it isn't installed).
- **_6.1.0.0_** Added NanaZip; it's optional via a checkbox, unless Microsoft Office 2007 is selected, in which case it's installed regardless of the tickbox state.
- **_6.1.0.0_** Added Bing Wallpapers.
- **_6.1.0.0_** Added an IP checker to detect where the installer is being run from, along with OEM information for Romsey, Chandlers Ford, and Highcliffe.
- **_6.1.0.0_** Added holiday messages and colours.
- **_6.1.0.0_** Added an option to disable sleep and screen timeout while on AC power.
- **_6.1.0.0_** Added a restart checkbox, left unticked by default.
- **_6.1.0.0_** First full release of version 6 — the entire installer has been rewritten in C#, carrying over the majority of features from the previous version.
- **_6.1.0.0_** LibreOffice installs now default file associations to Office 2007-2021 formats (docx, xlsx, etc.).
- **_6.1.0.0_** Ported over all the Windows 10 and Windows 11 registry tweaks from the previous installer.
- **_6.1.0.0_** Checks if Firefox is already installed before installing it and skips if so — the same check applies across the rest of the software.
- **_6.1.0.0_** Cleans up installation files once the install finishes.
- **_6.1.0.0_** Displays the version number in the readme.

</details>

<details markdown="1">
<summary><strong>Version 5.x - The Winget Update</strong></summary>

**Version 5.2024.11.03.0**

- **_5.2024.11.03.0_** Moved some scripts to scripts folder.
- **_5.2024.11.03.0_** Now sets LibreOffice default file type to Office 2007-2021 (docx, xlsx, etc.).

**Version 5.2024.11.02.4 / 5.2024.11.02.3 / 5.2024.11.02.2 / 5.2024.11.02.1 / 5.2024.11.02.0**

- **_5.2024.11.02.4_** Changed some icon paths as I accidentally left in some test paths.
- **_5.2024.11.02.3_** Added apps folder.
- **_5.2024.11.02.3_** Changed power times if not not run on a refurb.
- **_5.2024.11.02.2_** Fixed a couple of broken icons.
- **_5.2024.11.02.2_** Removed Teams as doesn't seem needed now.
- **_5.2024.11.02.1_** Fixed issue with folders not being created.
- **_5.2024.11.02.0_** Added BitDefender as the world is being silly about Kaspersky.
- **_5.2024.11.02.0_** Added subfolders to 'C:\Computer Repair Centre' to tidy up installation folder.
- **_5.2024.11.02.0_** Updated all the icons.
- **_5.2024.11.02.0_** Fixed Office 2007 URL typo.
- **_5.2024.11.02.0_** Removed Windows 7 games, as I don't think anyones ever used it.
- **_5.2024.11.02.0_** Removed TeamViewer.

**Version 5.2024.10.31.0**

- **_5.2024.10.31.0_** Made the check for Kaspersky more precise as if run on a system with Kapersky VPN or Kaspersky Password Manager it would skip the installation as it believed Kaspersky was already installed.
- **_5.2024.10.31.0_** Readded Microsoft Office 2007, but will extract to the Desktop. Old people.

**Version 5.2024.10.29.6 / 5.2024.10.29.5 / 5.2024.10.29.4 / 5.2024.10.29.3 / 5.2024.10.29.2 / 5.2024.10.29.1 / 5.2024.10.29.0**

- **_5.2024.10.29.6_** Changed Halloween sound effect as it's probably a bit over the top.
- **_5.2024.10.29.5_** Fixed elseIf command downloading correct sound file.
- **_5.2024.10.29.4_** Forgot date in download section.
- **_5.2024.10.29.3_** Reorganised some lines of code.
- **_5.2024.10.29.2_** Forgot to add sync hash to second part of the download code.
- **_5.2024.10.29.1_** Added sync hash for holidays during download section.
- **_5.2024.10.29.0_** Corrected typo that stopped the sound from changing on holidays.

**Version 5.2024.10.23.1 / 5.2024.10.23.0**

- **_5.2024.10.23.1_** Fixed some typos that have been in the readme for a loooooong time.
- **_5.2024.10.23.0_** Removed iTunes as it's no longer supported.

**Version 5.2024.10.12.0**

- **_5.2024.10.12.0_** Added birthday colours and sound.

**Version 5.2024.10.11.0**

- **_5.2024.10.11.0_** Reduced Halloween to 3 days.
- **_5.2024.10.11.0_** Changed Christmas colours to red and white.

**Version 5.2024.10.10.0**

- **_5.2024.10.10.0_** Added completed sound effect once installer is finished.
- **_5.2024.10.10.0_** Added task end button to taskbar in Windows 11.

**Version 5.2024.10.07.3 / 5.2024.10.07.2 / 5.2024.10.07.1 / 5.2024.10.07.0**

- **_5.2024.10.07.3_** Renamed LibreOffice installation file.
- **_5.2024.10.07.2_** Fixed NanaZip as they changed the exe name.
- **_5.2024.10.07.1_** Updated NanaZip.
- **_5.2024.10.07.1_** Updated version number on installer exe.
- **_5.2024.10.07.1_** Updated LibreOffice msi to newer version.
- **_5.2024.10.07.1_** Removed all old Office assets.
- **_5.2024.10.07.0_** Removed Office 2007 and moved CF to LibreOffice.

**Version 5.2024.08.09.0**

- **_5.2024.08.09.0_** Changed website URL's and opening hours in OEM info.

**Version 5.2024.05.09.0**

- **_5.2024.05.09.0_** Will now disable automatic device encryption is run on Windows 11.

**Version 5.2024.05.03.1 / 5.2024.05.03.0**

- **_5.2024.05.03.1_** Dropped a }.
- **_5.2024.05.03.0_** Removed LibreOffice winget install as it keeps hanging.

**Version 5.2024.05.02.1 / 5.2024.05.02.0**

- **_5.2024.05.02.1_** Removed line that causes installing Winget to hang.
- **_5.2024.05.02.0_** Winget installation will now run twice, it seems on some machines it isn't installing correctly.

**Version 5.2024.04.20.0**

- **_5.2024.04.20.0_** Removed dash from disabling sleep on AC power.

**Version 5.2024.04.15.0**

- **_5.2024.04.15.0_** Added manual check for IP in CF and Romsey if the hardlinks aren't working.
- **_5.2024.04.15.0_** Updated Chandlers Ford IP.

**Version 5.2024.04.02.0**

- **_5.2024.04.02.0_** Moved the screen and sleep pause to before downloading the prerequisites.

**Version 5.2024.03.25.2 / 5.2024.03.25.1 / 5.2024.03.25.0**

- **_5.2024.03.25.2_** If run in Chandlers Ford then the taskbar will not be moved to the left on Windows 11.
- **_5.2024.03.25.1_** Changed winget installation command.
- **_5.2024.03.25.0_** The reason for recent hanging is somehow the installer is downloading old files despite not even being listed, so I've removed them to see if that helps.

**Version 5.2024.03.23.0**

- **_5.2024.03.23.0_** Tried to fix hanging on winget installation.
- **_5.2024.03.23.0_** Updated NanaZip.
- **_5.2024.03.23.0_** Updated Winget.

**Version 5.2024.03.22.0**

- **_5.2024.03.22.0_** Updated LibreOffice on the server as the link no longer exists on their site. Tried to fix occasional hanging.

**Version 5.2024.02.29.0**

- **_5.2024.02.29.0_** If run on Windows 11 the taskbar will be aligned to the left like in Windows 10.

**Version 5.2024.02.7.0**

- **_5.2024.02.7.0_** Tried to fix Google Chrome installation from failing on the first attempt.

**Version 5.2024.01.20.0**

- **_5.2024.01.20.0_** Forget to add download for the refurb icon.

**Version 5.2024.01.19.1 / 5.2024.01.19.0**

- **_5.2024.01.19.1_** Added refurb icon.
- **_5.2024.01.19.0_** Added refurb box so not all devices are set to never sleep.

**Version 5.2024.01.13.0**

- **_5.2024.01.13.0_** Removed old apps from initial download.

**Version 5.2024.01.03.3 / 5.2024.01.03.2 / 5.2024.01.03.1 / 5.2024.01.03.0**

- **_5.2024.01.03.3_** I accidentally removed winget so I've readded it.
- **_5.2024.01.03.2_** Forgot to change NanaZip URL.
- **_5.2024.01.03.1_** Fixed typos.
- **_5.2024.01.03.0_** Moved all the apps to our server instead of git.

**Version 5.2024.01.02.1 / 5.2024.01.02.0**

- **_5.2024.01.02.1_** Forgot quotations around URLs.
- **_5.2024.01.02.0_** Moved app downloads to during the install rather than before to speed up initial download.

**Version 5.2023.11.03.0**

- **_5.2023.11.03.0_** Any log files will be removed before creating a new one just incase the installer is run more than once. Correctly this time.

**Version 5.2023.10.27.0**

- **_5.2023.10.27.0_** Buttons weren't Halloweeny enough.

**Version 5.2023.10.20.2 / 5.2023.10.20.1 / 5.2023.10.20.0**

- **_5.2023.10.20.2_** Any log files will be removed before creating a new one just incase the installer is run more than once.
- **_5.2023.10.20.1_** Once all files are cleaned up a log file will be create in C:\Computer Repair Centre\ with the installation date.
- **_5.2023.10.20.0_** Removed unzip of cleanupo files as they're no longer zipped.

**Version 5.2023.10.19.2 / 5.2023.10.19.1 / 5.2023.10.19.0**

- **_5.2023.10.19.2_** Tidied up the script that deletes files after installation so you don't get an error if Office 2007 wasn't installed.
- **_5.2023.10.19.1_** Forgot to remove Bing files unzip during NanaZip installation.
- **_5.2023.10.19.0_** Removed all of the old Bing Wallpaper installation files as the new method seems to work fine.

**Version 5.2023.10.18.2 / 5.2023.10.18.1 / 5.2023.10.18.0**

- **_5.2023.10.18.2_** Forgot to actually add it.
- **_5.2023.10.18.1_** Testing out new Bing Wallpapers installation method.
- **_5.2023.10.18.0_** Fixed dark mode not activating when selected.

**Version 5.2023.10.16.1 / 5.2023.10.16.0**

- **_5.2023.10.16.1_** Moved app to our server.
- **_5.2023.10.16.0_** Updated winget to see if that fixes recent winget issues.

**Version 5.2023.10.12.1 / 5.2023.10.12.0**

- **_5.2023.10.12.1_** Also added backup for VLC Media Player.
- **_5.2023.10.12.0_** Added backup installers of Google Chrome, Mozilla Firefox & LibreOffice due to issues with winget.

**Version 5.2023.10.09.0**

- **_5.2023.10.09.0_** Update winget ID as it was changed in the latest update.

**Version 5.2023.10.03.1 / 5.2023.10.03.0**

- **_5.2023.10.03.1_** Stopped the installer being orange for the whole of October.
- **_5.2023.10.03.0_** Added more Christmas songs.
- **_5.2023.10.03.0_** Increased Halloween to a week before Halloween.

**Version 5.2023.09.18.2 / 5.2023.09.18.1 / 5.2023.09.18.0**

- **_5.2023.09.18.2_** Fixed missing icons.
- **_5.2023.09.18.1_** Updated Discord icon.
- **_5.2023.09.18.1_** Reorganised assets folder.
- **_5.2023.09.18.0_** Added version to bottom of the main window.
- **_5.2023.09.18.0_** Added view changelog button at the bottom of the main window.

**Version 5.2023.09.11.2 / 5.2023.09.11.1 / 5.2023.09.11.0**

- **_5.2023.09.11.2_** Changed VLC to only install on Windows 10.
- **_5.2023.09.11.2_** Fixed Discord icon.
- **_5.2023.09.11.1_** Added some missing progress bar additions.
- **_5.2023.09.11.0_** Added Discord.
- **_5.2023.09.11.0_** Added Steam.
- **_5.2023.09.11.0_** Kaspersky will no longer be installed in Romsey or Highcliffe due to no longer having the option for a trial.

**Version 5.2023.07.21.2 / 5.2023.07.21.1 / 5.2023.07.21.0**

- **_5.2023.07.21.2_** Forgot to add --install switch so AnyDesk just opened.
- **_5.2023.07.21.1_** Moved '
- **_5.2023.07.21.0_** Changed to AnyDesk EXE instead of MSI.

**Version 5.2023.07.20.2 / 5.2023.07.20.1 / 5.2023.07.20.0**

- **_5.2023.07.20.2_** Changed AnyDesk MSI location to the AnyDesk site so it's always up to date.
- **_5.2023.07.20.1_** Changed AnyDesk installer to an MSI as the winget installer is frequently broken.
- **_5.2023.07.20.1_** Removed TeamViewer check from AnyDesk install as it's no longer relevant.
- **_5.2023.07.20.0_** Added check for Microsoft Office 2007 and added loop breaks for both Office and Kaspersky after 5 minutes.

**Version 5.2023.07.18.1 / 5.2023.07.18.0**

- **_5.2023.07.18.1_** Added waits after every file extraction and added 5 minute wait to Office 2007 install.
- **_5.2023.07.18.0_** Fixed typo in NanaZip path and added Geeth's birthday.

**Version 5.2023.07.17.1 / 5.2023.07.17.0**

- **_5.2023.07.17.1_** If Windows 7 games are installed then icons will be put on the Desktop for the games.
- **_5.2023.07.17.0_** Replaced 7-zip with NanaZip.

**Version 5.2023.04.29.0**

- **_5.2023.04.29.0_** If AnyDesk is selected then TeamViewer will also be removed so this can run on already installed machines to switch to AnyDesk.

**Version 5.2023.04.21.0**

- **_5.2023.04.21.0_** Added AnyDesk and disabled TeamViewer from being selected by default.

**Version 5.2023.03.10.0**

- **_5.2023.03.10.0_** The installer will now update the Windows Store for Windows 11 as well as 10 because Adam is forgetful.

**Version 5.2023.02.16.0**

- **_5.2023.02.16.0_** Changed restart box icon as I don't think anyone knew what it was for.
- **_5.2023.02.16.0_** Changed this years Christmas song.

**Version 5.2023.01.31.0**

- **_5.2023.01.31.0_** Added Kaspersky Standard to installer as a proper install.

**Version 5.2023.01.30.3 / 5.2023.01.30.2 / 5.2023.01.30.1 / 5.2023.01.30.0**

- **_5.2023.01.30.3_** Removed fix attempt 1 files.
- **_5.2023.01.30.2_** That fixe worked so tied up check boxes and removed check box for sleep mode as who cares about carbon emissions.
- **_5.2023.01.30.1_** That fix didn't work, fix attempt number 2.
- **_5.2023.01.30.0_** Attemped to fix AC power sleep.

**Version 5.2023.01.24.4 / 5.2023.01.24.3 / 5.2023.01.24.2 / 5.2023.01.24.1 / 5.2023.01.24.0**

- **_5.2023.01.24.4_** Attempted to fix TeamViewer not installing.
- **_5.2023.01.24.3_** Amended force command.
- **_5.2023.01.24.2_** Correct deleteFiles.ps1
- **_5.2023.01.24.1_** If run on Windows 10 it will now update the Windows Store before installing Winget.
- **_5.2023.01.24.0_** Added force command if a program fails to install on the retry.

**Version 5.2023.01.23.9 / 5.2023.01.23.8 / 5.2023.01.23.7 / 5.2023.01.23.6 / 5.2023.01.23.5 / 5.2023.01.23.4 / 5.2023.01.23.3 / 5.2023.01.23.2 / 5.2023.01.23.1 / 5.2023.01.23.0**

- **_5.2023.01.23.9_** Fixed typo in kaspersky download URL. It's too cold to type tonight.
- **_5.2023.01.23.8_** Forgot to add Kaspersky move command.
- **_5.2023.01.23.7_** Added Kaspersky Standard exe temporarily until I figure out how to enable a silent install. This must be run manually after the install is complete.
- **_5.2023.01.23.7_** Updated deleteFiles.ps1.
- **_5.2023.01.23.7_** Re-enabled Kaspersky.
- **_5.2023.01.23.6_** Corrected typo stopping winget package from downloading.
- **_5.2023.01.23.5_** Fixed issue with Microsoft .NET Windows Desktop Runtime 3.1.
- **_5.2023.01.23.4_** Added Microsoft .NET Windows Desktop Runtime 3.1.
- **_5.2023.01.23.4_** If run on Windows 10 it will install winget and the prerequisites.
- **_5.2023.01.23.4_** Fixed hanging issue.
- **_5.2023.01.23.3_** Cleaned up checkboxes.
- **_5.2023.01.23.3_** Removed Microsoft .NET Windows Desktop Runtime 3.1.
- **_5.2023.01.23.2_** Changed the way winget installs.
- **_5.2023.01.23.1_** Added winget installation for Windows 10.
- **_5.2023.01.23.0_** Moved from chocolatey from to winget.
- **_5.2023.01.23.0_** Disabled Kaspersky for now until I can work out a silent install.
- **_5.2023.01.23.0_** Removed Microsoft Office 2019 and 2021.
- **_5.2023.01.23.0_** Removed HashTab.
- **_5.2023.01.23.0_** Removed uBlock Origin.

</details>

<details markdown="1">
<summary><strong>Version 4.x - The Dark Update</strong></summary>

**Version 4.2022.12.19.0**

- **_4.2022.12.19.0_** Updated copyright.
- **_4.2022.12.19.0_** Made light mode default in Chandlers Ford as Adam is old.

**Version 4.2022.12.02.4 / 4.2022.12.02.3 / 4.2022.12.02.2 / 4.2022.12.02.1 / 4.2022.12.02.0**

- **_4.2022.12.02.4_** Added sleep after Christmas message.
- **_4.2022.12.02.3_** Removed Callum :(
- **_4.2022.12.02.2_** Remove misplaced number causing crashes.
- **_4.2022.12.02.1_** Corrected date.
- **_4.2022.12.02.0_** Fixed Christmas message.

**Version 4.2022.10.31.3 / 4.2022.10.31.2 / 4.2022.10.31.1 / 4.2022.10.31.0**

- **_4.2022.10.31.3_** Fixed Halloween message not showing up.
- **_4.2022.10.31.2_** Added Christmas colours and message for December.
- **_4.2022.10.31.1_** Added Halloween colours.
- **_4.2022.10.31.0_** No longer sets "This PC" as default as the new Windows 11 home mode does the same thing.

**Version 4.2022.10.17.1 / 4.2022.10.17.0**

- **_4.2022.10.17.1_** Fixed missing ".
- **_4.2022.10.17.0_** Reverted Office 2021 back to one file as issue wasn't with installer it was with download site cert.

**Version 4.2022.10.15.2 / 4.2022.10.15.1 / 4.2022.10.15.0**

- **_4.2022.10.15.2_** Fixed Office path typo.
- **_4.2022.10.15.1_** Added progress steps for each part of Office 2021.
- **_4.2022.10.15.1_** Fixed Office 2021 download error.
- **_4.2022.10.15.0_** Added Office 2021 folder to the cleanup script.
- **_4.2022.10.15.0_** Split Office 2021 into 3 zips as it's so big.

**Version 4.2022.10.11.0**

- **_4.2022.10.11.0_** Updated domains for IP check.

**Version 4.2022.10.05.0**

- **_4.2022.10.05.0_** Added Office 2021.
- **_4.2022.10.05.0_** Stopped Office 2019 from installing on Windows 11.

**Version 4.2022.09.24.0**

- **_4.2022.09.24.0_** Added Highcliffe phone number.

**Version 4.2022.09.17.0**

- **_4.2022.09.17.0_** Attempted to fix monitor and standby timeouts not changing.

**Version 4.2022.09.14.0**

- **_4.2022.09.14.0_** Added known Highcliffe details, still awaiting phone number.

**Version 4.2022.09.10.4 / 4.2022.09.10.3 / 4.2022.09.10.2 / 4.2022.09.10.1 / 4.2022.09.10.0**

- **_4.2022.09.10.4_** Installer will now wait for the HP install.cmd to finish before continuing.
- **_4.2022.09.10.3_** Moved } that was in the wrong place stopping the HP software from installing.
- **_4.2022.09.10.2_** Changed the order in which sleep will change timeout modes to make sure they're set correctly.
- **_4.2022.09.10.1_** Fixed two conflicting arguments.
- **_4.2022.09.10.0_** Fixed not setting HP EliteBook status correctly.

**Version 4.2022.09.09.0**

- **_4.2022.09.09.0_** Added HP Hotkey Support for HP EliteBooks as Steve can't install it.

**Version 4.2022.09.07.1 / 4.2022.09.07.0**

- **_4.2022.09.07.1_** Installer will now sing happy birthday.
- **_4.2022.09.07.0_** Added Highcliffe.
- **_4.2022.09.07.0_** Added Callum's birthday.
- **_4.2022.09.07.0_** Improved way of getting the IP.

**Version 4.2022.08.04.0**

- **_4.2022.08.04.0_** Moved Office 2007 & Kaspersky files to BRM/FFITR domain for faster download speeds.

**Version 4.2022.07.21.2 / 4.2022.07.21.1 / 4.2022.07.21.0**

- **_4.2022.07.21.2_** Fixed typo.
- **_4.2022.07.21.1_** Will now uninstall Kaspersky VPN & Secure Connection after checking if install has complete to make sure it removes just in case the install fails for any reason.
- **_4.2022.07.21.0_** Added "Reset chocolatey" button to remove previous installations of chocolatey if needed.

**Version 4.2022.07.18.2 / 4.2022.07.18.1 / 4.2022.07.18.0**

- **_4.2022.07.18.2_** Only downloads Windows 7 Games if it is selected to speed up loading the program.
- **_4.2022.07.18.1_** Fixed Windows 7 Games check box from overlapping with Zoom.
- **_4.2022.07.18.0_** Added Windows 7 Games as an install option.

**Version 4.2022.07.08.2 / 4.2022.07.08.1 / 4.2022.07.08.0**

- **_4.2022.07.08.2_** Fixed iTunes icon.
- **_4.2022.07.08.1_** Added birthday messages.
- **_4.2022.07.08.1_** Changed all checkboxes to images rather than text.
- **_4.2022.07.08.0_** Fixed typo causing buttons to be blank.

**Version 4.2022.07.07.1 / 4.2022.07.07.0**

- **_4.2022.07.07.1_** Added dark mode.
- **_4.2022.07.07.1_** Added check boxes for all branches that can be checked and unchecked if ever needed.
- **_4.2022.07.07.1_** Added Highcliffe location but disabled until branch is opened.
- **_4.2022.07.07.1_** Modernised the GUI slightly.
- **_4.2022.07.07.0_** Updated EXE to run first time every time.

</details>

<details markdown="1">
<summary><strong>Version 3.x - The NorthPoint Update</strong></summary>

**Version 3.2022.07.02.5 / 3.2022.07.02.4 / 3.2022.07.02.3 / 3.2022.07.02.2 / 3.2022.07.02.1 / 3.2022.07.02.0**

- **_3.2022.07.02.5_** Corrected progress bar.
- **_3.2022.07.02.4_** Will now close Office 2019 installer once it has completed the install.
- **_3.2022.07.02.3_** Added last updated line when installer is run.
- **_3.2022.07.02.2_** Stopped the installer from deleting choco on every run.
- **_3.2022.07.02.2_** Will now remove CRC Installer x64.exe from Desktop on reboot.
- **_3.2022.07.02.1_** Fixed Word path error.
- **_3.2022.07.02.0_** Fixed issue with installer not checking for already installed programs & fixed Office 2019 activation issue.

**Version 3.2022.07.01.0**

- **_3.2022.07.01.0_** Added Desktop icons for Office 2007 and 2019 installs.
- **_3.2022.07.01.0_** The installer will now check if a program is already installed before running the install command to speed up the installs on machines it has been run on previously.
- **_3.2022.07.01.0_** Cleaned up Office 2019 install.
- **_3.2022.07.01.0_** Attemped to fix progress bar but it might need some further tweaks to get the progress point correct.

**Version 3.2022.05.22.0**

- **_3.2022.05.22.0_** Updated IP checker to check for Romsey IP instead of Chandler's Ford as the IP doesn't have to be update periodically.

**Version 3.2022.05.19.1 / 3.2022.05.19.0**

- **_3.2022.05.19.1_** Fixed darkmode overriding wallpaper selection.
- **_3.2022.05.19.0_** Enabled dark mode by default.

**Version 3.2022.05.07.0**

- **_3.2022.05.07.0_** Updated Kaspersky.
- **_3.2022.05.07.0_** Updated download link for Kaspersky.
- **_3.2022.05.07.0_** Updated the readme to include new features I previously forgot to add.
- **_3.2022.05.07.0_** Corrected some typos.
- **_3.2022.05.07.0_** uBlock Origin is now disabled by default due to some customer complaints about removing it.
- **_3.2022.05.07.0_** Removed taskbar pin as this currently doesn't work on Windows 11.

**Version 3.2021.12.13.1 / 3.2021.12.13.0**

- **_3.2021.12.13.1_** Fixed progress bar.
- **_3.2021.12.13.0_** Will now remove old installations of Chocolatey to prevent issues with programs not installing correctly if there is a crash or other issues.

**Version 3.2021.10.26.0**

- **_3.2021.10.26.0_** Added HashTab to prerequisites for convenience.

**Version 3.2021.10.25.0**

- **_3.2021.10.25.0_** Added 4K support to Bing Wallpapers.
- **_3.2021.10.25.0_** Changed version format to keep track of when it was updated easier.

**Version 3.10.12.9 / 3.10.12.8 / 3.10.12.7 / 3.10.12.6 / 3.10.12.5 / 3.10.12.4 / 3.10.12.3 / 3.10.12.2 / 3.10.12.1 / 3.10.12.0**

- **_3.10.12.9_** Fixed typo causing 2 Bing wallpaper tasks.
- **_3.10.12.8_** Changed Bing wallpaper to run at 1PM everyday and at every logon.
- **_3.10.12.8_** Corrected progress bar on installer.
- **_3.10.12.7_** Changed all unzipping commands to overrite to avoid any future problems.
- **_3.10.12.6_** Stopped installer from hanging on extracting zip files. I really hope this is the last one because this is boring now.
- **_3.10.12.5_** Changed how Bing wallpapers downloads files.
- **_3.10.12.4_** Fixed spelling error.
- **_3.10.12.3_** Fixed zipped files not extracting in time.
- **_3.10.12.2_** Fixed Bing wallpapers not downloading.
- **_3.10.12.1_** Bing wallpapers now saves the files it's own folder to keep things tidy.
- **_3.10.12.0_** Made some changes to Bing Wallpaper so it now saves the file with the date in the name so the user can keep wallpapers they like.
- **_3.10.12.0_** Zipped up the Bing Wallpaper files to stop files from failing from downloading.

**Version 3.10.11.2 / 3.10.11.1 / 3.10.11.0**

- **_3.10.11.2_** Updated Choco.
- **_3.10.11.1_** Fixed issue with Teams being installed with TeamViewer.
- **_3.10.11.0_** Added MalwareBytes as install option.
- **_3.10.11.0_** Fixed Teams icon.

**Version 3.10.10.0**

- **_3.10.10.0_** Added initial support for Windows 11.
- **_3.10.10.0_** Added Teams as an install option.
- **_3.10.10.0_** Added Windows 11 tweaks to match Windows 10. More to come later on release.
- **_3.10.10.0_** Installer will now check software MD5 checksums before installation.
- **_3.10.10.0_** Installer now installs Microsoft Visual C++ Redistributable as part of the prerequisites.
- **_3.10.10.0_** Fixed Kaspersky mailing list issue.
- **_3.10.10.0_** Removed some Windows 10 tweaks to make it run nicer for the end user.

**Version 3.10.9.0**

- **_3.10.9.0_** Updated Kaspersky Internet Security.

**Version 3.10.8.2 / 3.10.8.1 / 3.10.8.0**

- **_3.10.8.2_** Fixed text for reboot message going off the screen.
- **_3.10.8.1_** Added a message to indicate that the machine is recognised as a refurb unit.
- **_3.10.8.0_** The refurb and reboot box will now be ticked if the installer is run on a HP EliteBook as these are common refurb units.

**Version 3.10.7.1 / 3.10.7.0**

- **_3.10.7.1_** Updated Romsey hours.
- **_3.10.7.0_** The installer now disables the weather taskbar widget.

**Version 3.10.6.0**

- **_3.10.6.0_** Bing Wallpapers task will now run at 1AM incase user leaves the device on and will run at earliest opportunity if not.

**Version 3.10.5.0**

- **_3.10.5.0_** Installer will now delete leftover files on next startup.

**Version 3.10.4.1 / 3.10.4.0**

- **_3.10.4.1_** Fixed typo stopping Bing Wallpapers from working.
- **_3.10.4.0_** Reverted Bing Wallapers to save into the Picture folder.
- **_3.10.4.0_** Fixed issue with user selected wallpapers.

**Version 3.10.3.0**

- **_3.10.3.0_** Bing Wallpapers now saves the C Drive instead of the Pictures folder to allow slideslow mode.
- **_3.10.3.0_** Bing Wallpapers will no longer override user selected wallpapers.

**Version 3.10.2.0**

- **_3.10.2.0_** Installer will now remove Kaspersky VPN after installing Kaspersky Internet Security.

**Version 3.10.1.4 / 3.10.1.3 / 3.10.1.2 / 3.10.1.1 / 3.10.1.0**

- **_3.10.1.4_** Stopped a Powershell window from appearing during the Bing wallpaper task.
- **_3.10.1.3_** Fixed Zoom interfering with Bing wallpapers.
- **_3.10.1.2_** Fixed Kaspersky Internet Security icon.
- **_3.10.1.1_** Fixed Kaspersky Internet Security URL issue.
- **_3.10.1.0_** Updated Kaspersky Internet Security 2021 to 21.3.10.391.

**Version 3.10.0.1 / 3.10.0.0**

- **_3.10.0.1_** Stopped Zoom from being checked by default.
- **_3.10.0.0_** Added Zoom to installer options.
- **_3.10.0.0_** If the user selects Kaspersky Internet Security they are now notified that the system requires a reboot.
- **_3.10.0.0_** Updated Kaspersky Internet Security to 2021.
- **_3.10.0.0_** Licensed under Mozilla Public License 2.0.

**Version 3.9.0.2 / 3.9.0.1 / 3.9.0.0**

- **_3.9.0.2_** Fixed Bing Wallpaper resetting task every time it runs.
- **_3.9.0.1_** Fixed issue with Bing wallpaper task not knowing what app to use.
- **_3.9.0.0_** Updated Chandler's Ford IP address.
- **_3.9.0.0_** Wallpaper option has been replaced with the option to install Bing wallpaper that will grab a new wallpaper everyday.
- **_3.9.0.0_** Removed custom wallpaper and theme installation.
- **_3.9.0.0_** Removed wallpaper support on Windows 7.

**Version 3.8.1.1 / 3.8.1.0**

- **_3.8.1.1_** Removed Visual C++ Runtimes temporarily.
- **_3.8.1.0_** Added a box to disable sleep mode on AC power.
- **_3.8.1.0_** Installer will now instal various Visual C++ Runtimes as part of the prerequisites.

**Version 3.8.0.0**

- **_3.8.0.0_** Added a reboot box that if checked will reboot the computer once the installer has finished, with a 30 second delay so the user can cancel if required.
- **_3.8.0.0_** Added a countdown timer to the reboot button if a reboot is pending to show user how much time they have until the compuer is rebooted.

**Version 3.7.2.1 / 3.7.2.0**

- **_3.7.2.1_** Removed quotation marks causing crashes from previous update.
- **_3.7.2.0_** Installer will now notify you if the system needs a reboot.

**Version 3.7.1.3 / 3.7.1.2 / 3.7.1.1 / 3.7.1.0**

- **_3.7.1.3_** Fixed typo causing Microsoft Office 2007 to not install.
- **_3.7.1.2_** Changed how Microsoft Office activates to hopefully prevent Windows Defender disabling it.
- **_3.7.1.1_** Fixed Microsoft Office 2019 activation bug.
- **_3.7.1.0_** Microsoft Office 2019 should now automatically activate.

**Version 3.7.0.2 / 3.7.0.1 / 3.7.0.0**

- **_3.7.0.2_** Added Microsoft Office 2007 icon.
- **_3.7.0.1_** Microsoft Office 2007 will be auto selected in Chandler's Ford.
- **_3.7.0.0_** Added Microsoft Office 2007 which will automatically activate.

**Version 3.6.2.0**

- **_3.6.2.0_** Microsoft Office 2019 should now automatically activate.

**Version 3.6.1.0**

- **_3.6.1.0_** Updated multiple icons.

**Version 3.6.0.2 / 3.6.0.1 / 3.6.0.0**

- **_3.6.0.2_** Fixed Microsoft Office icon.
- **_3.6.0.1_** Fixed crashing issue.
- **_3.6.0.0_** Updated for 2021, added option to install Microsoft Office 2019 Volume License and changed Chandler's Ford IP.

**Version 3.5.5.0**

- **_3.5.5.0_** Installer now enables the Action Centre and toast notifications.

**Version 3.5.4.2 / 3.5.4.1 / 3.5.4.0**

- **_3.5.4.2_** Google Chrome is now pinned again.
- **_3.5.4.1_** Fixed link location for Kaspersky.
- **_3.5.4.0_** Updated Kaspersky.

**Version 3.5.3.2 / 3.5.3.1 / 3.5.3.0**

- **_3.5.3.2_** Installer now leaves Cortana search bar in the taskbar. Again. Because of old people.
- **_3.5.3.1_** Fixed issue with Kaspersky not downloading.
- **_3.5.3.0_** Installer now leaves Cortana search bar in the taskbar.

**Version 3.5.2.0**

- **_3.5.2.0_** Added more wallpapers so installer with now randomly pick between two different wallpapers sets. Can easily add more in the future.

**Version 3.5.1.0**

- **_3.5.1.0_** Added Chocolatey to the prerequisites and stopped disabling monitor timeout on Windows 10 as it wasn't working.

**Version 3.5.0.4 / 3.5.0.3 / 3.5.0.2 / 3.5.0.1 / 3.5.0.0**

- **_3.5.0.4_** Fixed issue with default broswer sometimes not settings correctly.
- **_3.5.0.3_** Updated download URLs from legacy to current.
- **_3.5.0.2_** Installer now installs Microsoft .NET 3.5 and .NET 4.6.2 as a prerequisite.
- **_3.5.0.1_** When installing prerequisites the installer will now show what is being installed.
- **_3.5.0.0_** Default browser will change to Google Chrome if installed, Mozilla Firefox if installed or Mozilla Firefox is both Chrome and Firefox are installed.
- **_3.5.0.0_** Removed most of the support for Windows 7, no future features will come to 7 but programs will continue to install and wallpapers will continue to be set.
- **_3.5.0.0_** Removed official support for Windows 8 & 8.1 but basic programs will continue to install.

**Version 3.4.1.1 / 3.4.1.0**

- **_3.4.1.1_** Fixed bug causing installer to hang.
- **_3.4.1.0_** Re-enabled taskbar pinning for Windows 10.

**Version 3.4.0.1 / 3.4.0.0**

- **_3.4.0.1_** Fixed missing token.
- **_3.4.0.0_** Installer can now enable the set theme in light and dark mode depending on the dark mode selection.

**Version 3.3.5.3 / 3.3.5.2 / 3.3.5.1 / 3.3.5.0**

- **_3.3.5.3_** Updated Chandler's Ford IP.
- **_3.3.5.2_** Fixed another issue with light mode. Take the hint old people.
- **_3.3.5.1_** Fixed issue with dark mode being enabled even with box not ticked. Because old people.
- **_3.3.5.1_** Fixed issue with installer only working on second launch, it should now work on first launch.
- **_3.3.5.0_** Disabled Windows dark mode by default because old people and updated Chandler's Ford IP.

**Version 3.3.4.0**

- **_3.3.4.0_** Updated Firefox logo.

**Version 3.3.3.1 / 3.3.3.0**

- **_3.3.3.1_** Added in last update date to information box.
- **_3.3.3.0_** Updated Kaspersky Internet Security to 2020.

**Version 3.3.2.0**

- **_3.3.2.0_** Fixed issue with LibreOffice not installing correctly.

**Version 3.3.1.2 / 3.3.1.1 / 3.3.1.0**

- **_3.3.1.2_** Fixed checksum issues.
- **_3.3.1.1_** Removed birthday messages.
- **_3.3.1.0_** Enabled VLC by default.

**Version 3.3.0.0**

- **_3.3.0.0_** Temporarily disabled taskbar pining until a new solution is found for Windows 1903.
- **_3.3.0.0_** Moved night mode to its own check box so it can be disabled. Fixed theme for Windows 1903.
- **_3.3.0.0_** Fixed Google Chrome and Mozilla Firefox uBlock Origin installs with the new version of Windows 1903.

**Version 3.2.2.2 / 3.2.2.1 / 3.2.2.0**

- **_3.2.2.2_** Removed old installer leftover files and cleaned up sleep functions.
- **_3.2.2.1_** Removed left over code.
- **_3.2.2.0_** Added close button.
- **_3.2.2.0_** Birthday feature now says the name of whose birthday it is.

**Version 3.2.1.0**

- **_3.2.1.0_** Added birthday easter egg.

**Version 3.2.0.2 / 3.2.0.1 / 3.2.0.0**

- **_3.2.0.2_** Fixed wallpapers not downloading.
- **_3.2.0.1_** Fixed Computer Repair Centre icon not downloading.
- **_3.2.0.0_** Rewritten the executable in C++ so Windows Defender and other anti-virus software won't delete it. Added in loading form while the files download.

**Version 3.1.0.0**

- **_3.1.0.0_** The installer is now multithreaded so the GUI uses one thread and the script uses another. This speeds it up and also stops the GUI from freezing while the script is in progress. Also added am adaptive progress bar to show much progress is left.

**Version 3.0.9.11 / 3.0.9.10 / 3.0.9.9**

- **_3.0.9.11_** Fixed progress box not auto-scrolling.
- **_3.0.9.10_** Fixed crashing issue.
- **_3.0.9.9_** Added features from 3.0.9.8.

**Revert to 3.0.9.7**

- Reverted due to mass rename of "Checked".

**Version 3.0.9.8 / 3.0.9.7 / 3.0.9.6 / 3.0.9.5 / 3.0.9.4 / 3.0.9.3 / 3.0.9.2 / 3.0.9.1 / 3.0.9.0**

- **_3.0.9.8_** Fixed some typos and added in some features for Windows 8.x.
- **_3.0.9.7_** Reverted to 3.0.8.0 pinning.
- **_3.0.9.6_** Changed taskbar pinning to a VBS script.
- **_3.0.9.5_** Reverted to old way of pinning taskbar icons and re-renabled Cortana search bar for Chandler's Ford.
- **_3.0.9.4_** Updated OEM logo.
- **_3.0.9.3_** Fixed dark mode.
- **_3.0.9.2_** Removed most of the build in Windows 10 tracking features.
- **_3.0.9.1_** Fixed crashing issue.
- **_3.0.9.0_** Added XML file to replace taskbar pinning on Windows 10.

**Version 3.0.8.5 / 3.0.8.4 / 3.0.8.3 / 3.0.8.2 / 3.0.8.1 / 3.0.8.0**

- **_3.0.8.5_** Removed auto-arranging Desktop icons due to locking issue.
- **_3.0.8.4_** Fixed crashing issue.
- **_3.0.8.3_** Installer cleans up files before downloading new files.
- **_3.0.8.2_** Added auto-arranging Desktop, now removed Kaspersky Safe Money icon from the Desktop and updated taskbar pinning for Windows 8 and 8.1.
- **_3.0.8.1_** Fixed formatting issue and changed icon.
- **_3.0.8.0_** Added dark mode for Windows 10, added more wallpapers, added option to disable taskbar repin and fixed pinning icons on Windows 7.

**Version 3.0.7.4 / 3.0.7.3 / 3.0.7.2 / 3.0.7.1 / 3.0.7.0**

- **_3.0.7.4_** Replaced taskbar pin with better PowerShell script.
- **_3.0.7.3_** Fixed paths.
- **_3.0.7.2_** Fixed error with exe.
- **_3.0.7.1_** Fixed crashing error.
- **_3.0.7.0_** Fixed wallpaper icon not downloading and updated host address.

**Version 3.0.6.3 / 3.0.6.2 / 3.0.6.1 / 3.0.6.0**

- **_3.0.6.3_** Improved tashbar pinning.
- **_3.0.6.2_** Fixed system pin and added Josh's birthday.
- **_3.0.6.1_** Updated Kaspersky.
- **_3.0.6.0_** Updated UI and moved from Kaspersky 2018 to 2019.

**Version 3.0.5.4 / 3.0.5.3 / 3.0.5.2 / 3.0.5.1 / 3.0.5.0**

- **_3.0.5.4_** Adding auto-arranging Desktop icons.
- **_3.0.5.3_** Fixed issue with pin to taskbar not working.
- **_3.0.5.2_** Updated URL in executable.
- **_3.0.5.1_** Fixed URL.
- **_3.0.5.0_** Moved to self hosted GitLab to avoid download issues.

**Version 3.0.4.2 / 3.0.4.1 / 3.0.4.0**

- **_3.0.4.2_** Improved the way uBlock Origin is installed on Firefox.
- **_3.0.4.1_** Fixed problem with uBlock Origin icon.
- **_3.0.4.0_** Added option for uBlock Origin to be installed on Mozilla Firefox and Google Chrome.
- **_3.0.4.0_** Updated UI and made interface smaller.

**Version 3.0.3.0**

- **_3.0.3.0_** Added Skype as install option.

**Version 3.0.2.2 / 3.0.2.1 / 3.0.2.0**

- **_3.0.2.2_** Fixed issue with Kaspersky Internet Security 2018.
- **_3.0.2.1_** Removed progress bar due to invisible issues and added console that minimises on open.
- **_3.0.2.0_** Added loading bar during file downloads and reverted to Kaspersky Internet Security 2018 due to Windows 10 issues.

**Version 3.0.1.1 / 3.0.1.0**

- **_3.0.1.1_** Removes Safe Money icon from Desktop.
- **_3.0.1.0_** Improved the cleanup process after installation and fixing locking up issue.

**Version 3.0.0.1 / 3.0.0.0**

- **_3.0.0.1_** Removed testing bug and changed downloading so it now only downloads files if necessary.
- **_3.0.0.0_** Renamed to NorthPoint Installer and moved to GitLab. Modernised the GUI and improved performace.

</details>

<details markdown="1">
<summary><strong>Version 2.x - The Windows Defender Fix</strong></summary>

**Version 2.6.0**

- **_2.6.0_** Now unistalls Kaspersky Secure Connection after installing Kaspersky Internet Security 2019.

**Version 2.5.2 / 2.5.1 / 2.5.0**

- **_2.5.2_** Fixed IP issue with Chandlers Ford.
- **_2.5.1_** LibreOffice will be checked if run from Romsey and unchecked if run from Chandlers Ford.
- **_2.5.0_** Added Mozilla Thunderbird and iTunes. Set LibreOffice to be ticked by default.

**Version 2.4.2 / 2.4.1 / 2.4.0**

- **_2.4.2_** Updated Kaspersky Internet Security to 2019.
- **_2.4.1_** Will now auto-arranges Desktop icons after the installer has finished.
- **_2.4.0_** Deletes "Microsoft Edge" icon from the Desktop in the new April 2018 update of Windows 10.

**Version 2.3.1 / 2.3.0**

- **_2.3.1_** Now disables standby and monitor timeout when plugged in.
- **_2.3.0_** Added "close.ps1" to remove all unnecessary files after installation is complete.

**Version 2.2.4 / 2.2.3 / 2.2.2 / 2.2.1 / 2.2.0**

- **_2.2.4_** Fixed issue with wallpapers hanging if folder already exists.
- **_2.2.3_** Cleaned up spacing in code.
- **_2.2.2_** Fixed birthday Easter egg.
- **_2.2.1_** Removed orphan code.
- **_2.2.0_** Cleaned up code, changed requisites and added more wallpapers.

**Version 2.1.2 / 2.1.1 / 2.1.0**

- **_2.1.2_** Added random wallpaper to checkboxes so you now have choice.
- **_2.1.1_** Added "close.ps1" script that forces a restart of the computer.
- **_2.1.0_** Added feature that sets random wallpaper per machine.

**Version 2.0.3 / 2.0.2 / 2.0.1 / 2.0.0**

- **_2.0.3_** Fixed problem with execution policy not changing.
- **_2.0.2_** Executable now sets execution policy and fixed issue with Kaspersky Internet Kaspersky.
- **_2.0.1_** Added Kaspersky Internet Security 2018 & changed spacing for icons.
- **_2.0.0_** Rewritten executable to work with Windows Defender and download quicker. Removed log file, Apache OpenOffice & WPSOffice.

</details>

<details markdown="1">
<summary><strong>Version 1.x - The Original Release (BRM / CRC Installer)</strong></summary>

**Version 1.12.1 / 1.12.0**

- **_1.12.1_** Fixed crashing issue.
- **_1.12.0_** Added a lot more Windows 10 Tweaks.

**Version 1.11.4 / 1.11.3 / 1.11.2 / 1.11.1 / 1.11.0**

- **_1.11.4_** No longer installs LibreOffice by defualt and added the new Mozilla Firefox Quantum.
- **_1.11.3_** Removed the moving of Windows.Old folders due to permissions issue.
- **_1.11.2_** Added sleep after moving previous "Users" folder.
- **_1.11.1_** Fixed previous "Users" folder not being renamed.
- **_1.11.0_** Installer will check if the programs have installed successfully and notify you of any failures.

**Version 1.10.1 / 1.10.0**

- **_1.10.1_** Now checks for up to 5 previous Windows installations instead of 1.
- **_1.10.0_** Checks for previous Windows installation and then moves old documents to the desktop if it finds any.

**Version 1.9.1 / 1.9.0**

- **_1.9.1_** Installer now tells you local info in text box.
- **_1.9.0_** Added Apache OpenOffice and WPS Office as install options.

**Version 1.8.7 / 1.8.6 / 1.8.5 / 1.8.4 / 1.8.3 / 1.8.2 / 1.8.1 / 1.8.0**

- **_1.8.7_** Fixed an issue where it should be checking IP instead of SSID.
- **_1.8.6_** Replaced SSID check with public IP check so it now works on towers as well as laptops and rearranged installation process.
- **_1.8.5_** Moved location check to run immediately after "Install" is pressed.
- **_1.8.4_** Added form that lets you select your location if it can't find it.
- **_1.8.3_** Added feature to find IP and then install the correct OEM information if Wi-Fi is nto available.
- **_1.8.2_** Fixed crashing issue with Wi-Fi searching.
- **_1.8.1_** Improved taskbar pinning on Windows 7, 8, and 8.1. Reintroduced taskbar pinning for Windows 10.
- **_1.8.0_** Added feature that auto detects current Wi-Fi network, eliminating the need for multiple installers.

**Version 1.7.5 / 1.7.4 / 1.7.3 / 1.7.2 / 1.7.1 / 1.7.0**

- **_1.7.5_** Removed commands that disable some telememtary and Cortana.
- **_1.7.4_** Fixed incorrect wording when installing Mozilla Firefox.
- **_1.7.3_** Fixed command prompt not going invisible on Romsey installer and changed wording for installation.
- **_1.7.2_** Changed directory for icon file.
- **_1.7.1_** Updated exe to include icon and loading animation.
- **_1.7.0_** Added loading form so you know the program is loading.

**Version 1.6.0**

- **_1.6.0_** Made command line invisible for sleaker look.

**Version 1.5.6 / 1.5.5 / 1.5.4 / 1.5.3 / 1.5.2 / 1.5.1 / 1.5.0**

- **_1.5.6_** Fixed crashing issue on Windows 7.
- **_1.5.5_** Fixed problem with Kaspersky and TeamViewer not installing.
- **_1.5.4_** Fixed crashing problem.
- **_1.5.3_** Fixed issue with Documents folder.
- **_1.5.2_** Fixed file cleanup on completion.
- **_1.5.1_** Removed extra lines for downloading files.
- **_1.5.0_** Temporarily removed automatically setting taskbar icons in Windows 10 due to issue and added KIS Chocolatey package.

**Version 1.4.1 / 1.4.0**

- **_1.4.1_** Fixed OEM website HTTPS information.
- **_1.4.0_** Added autoscrolling feature to list box and reduced size of install window.

**Version 1.3.0**

- **_1.3.0_** Renamed to CRC Installer and added new Romsey version.

**Version 1.2.1 / 1.2.0**

- **_1.2.1_** Fixed issue with Google Chrome checksums.
- **_1.2.0_** Replaced text with icon of program for cleaner look.

**Version 1.1.3 / 1.1.2 / 1.1.1 / 1.1.0**

- **_1.1.3_** Fixed crashing issue with icon file.
- **_1.1.2_** Removed exit button and will now close 15 seconds after the install has finished.
- **_1.1.1_** Fixed issue with downloading CleanCF.ps1.
- **_1.1.0_** Programs now install in alphabetical order and added an exit button than cleans up temporary files.

</details>
