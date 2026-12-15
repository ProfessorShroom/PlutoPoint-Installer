using System.IO;

// Copyright © Charlie Howard 2016-2026 All rights reserved

namespace PlutoPoint_Installer.Services
{
    public static class InstallerCommand
    {
        public static (string FileName, string Arguments) For(string installerPath, string arguments) =>
            Path.GetExtension(installerPath).ToLowerInvariant() switch
            {
                ".msi" => ("msiexec", $"/package \"{installerPath}\" /passive /norestart {arguments}".TrimEnd()),
                ".msixbundle" => ("powershell", $"-NoProfile -NonInteractive -Command Add-AppxPackage -Path '{installerPath.Replace("'", "''")}'"),
                ".ps1" => ("powershell", $"-NoProfile -NonInteractive -ExecutionPolicy Bypass -File \"{installerPath}\" {arguments}".TrimEnd()),
                _ => (installerPath, arguments)
            };
    }
}
