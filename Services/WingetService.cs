using System;
using System.Threading;
using System.Threading.Tasks;

// Copyright © Charlie Howard 2016-2026 All rights reserved

namespace PlutoPoint_Installer.Services
{
    public sealed class WingetService
    {
        private static readonly TimeSpan InstallTimeout = TimeSpan.FromMinutes(10);

        private readonly Action<string> _log;
        private Task<bool>? _availability;

        public WingetService(Action<string> log) => _log = log;

        public bool? Available => _availability is { IsCompletedSuccessfully: true } task ? task.Result : null;

        public Task<bool> IsAvailableAsync() => _availability ??= CheckAvailableAsync();

        private async Task<bool> CheckAvailableAsync()
        {
            var version = await ProcessRunner.CaptureAsync("winget", "--version", TimeSpan.FromSeconds(5)).ConfigureAwait(false);
            bool available = version.ExitCode == 0;
            if (available)
            {
                var warmup = await ProcessRunner.CaptureAsync("winget", "list --accept-source-agreements --accept-package-agreements", TimeSpan.FromSeconds(60)).ConfigureAwait(false);
                if (warmup.ExitCode == null)
                {
                    _log("⚠️ winget did not finish accepting source agreements (first-run initialisation), using direct downloads for everything.");
                    return false;
                }
            }
            if (!available)
                _log("⚠️ winget is not available on this machine (or not accessible from this context); using direct downloads for everything.");
            return available;
        }

        public async Task<bool> IsInstalledAsync(string packageId)
        {
            var result = await ProcessRunner.CaptureAsync("winget", $"list -e --id \"{packageId}\" --accept-source-agreements", TimeSpan.FromSeconds(15));
            return result.ExitCode != null && result.Output.Contains(packageId, StringComparison.OrdinalIgnoreCase);
        }

        public async Task<bool> TryInstallAsync(string packageId, string label, Func<bool>? isInstalled, CancellationToken kill)
        {
            if (!await IsAvailableAsync())
                return false;
            _log($"🔄 Attempting winget install of {label}...");
            InstallerResult result = await ProcessRunner.RunInstallerAsync("winget",
                $"install -e --id \"{packageId}\" --silent --disable-interactivity --accept-package-agreements --accept-source-agreements",
                InstallTimeout, _log, kill: kill);
            kill.ThrowIfCancellationRequested();
            if (result.End == InstallerEnd.TimedOut)
            {
                _log($"⚠️ winget install of {label} timed out after {InstallTimeout.TotalMinutes:0} minutes and was terminated, falling back to direct download.");
                return false;
            }
            bool confirmed = (isInstalled != null && await Task.Run(isInstalled)) || await IsInstalledAsync(packageId);
            _log(confirmed
                ? $"✅ {label} installed via winget."
                : $"⚠️ winget install of {label} could not be verified, falling back to direct download.");
            return confirmed;
        }
    }
}
