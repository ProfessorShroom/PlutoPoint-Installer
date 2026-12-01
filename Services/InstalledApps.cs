using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.Win32;

// Copyright © Charlie Howard 2016-2026 All rights reserved

namespace PlutoPoint_Installer.Services
{
    public static class InstalledApps
    {
        public static bool IsOfficeInstalled() =>
            File.Exists(@"C:\Program Files\Microsoft Office\root\Office16\WINWORD.EXE")
            || File.Exists(@"C:\Program Files (x86)\Microsoft Office\root\Office16\WINWORD.EXE");

        private readonly record struct UninstallEntry(RegistryHive Hive, string KeyName, string DisplayName);

        private static readonly object SnapshotLock = new object();
        private static List<UninstallEntry>? _snapshot;

        public static void Invalidate()
        {
            lock (SnapshotLock)
                _snapshot = null;
        }

        private static List<UninstallEntry> Snapshot()
        {
            lock (SnapshotLock)
                return _snapshot ??= ReadUninstallEntries();
        }

        private static List<UninstallEntry> ReadUninstallEntries()
        {
            var entries = new List<UninstallEntry>();
            var locations = new[]
            {
                (RegistryHive.LocalMachine, RegistryView.Registry64),
                (RegistryHive.LocalMachine, RegistryView.Registry32),
                (RegistryHive.CurrentUser, RegistryView.Default)
            };
            foreach (var (hive, view) in locations)
            {
                try
                {
                    using RegistryKey baseKey = RegistryKey.OpenBaseKey(hive, view);
                    using RegistryKey? uninstall = baseKey.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall");
                    if (uninstall == null)
                        continue;
                    foreach (string keyName in uninstall.GetSubKeyNames())
                    {
                        try
                        {
                            using RegistryKey? entry = uninstall.OpenSubKey(keyName);
                            if (entry?.GetValue("DisplayName") is string name)
                                entries.Add(new UninstallEntry(hive, keyName, name));
                        }
                        catch
                        {
                        }
                    }
                }
                catch
                {
                }
            }
            return entries;
        }

        public static bool IsListed(Func<string, bool> matches) => Snapshot().Any(e => matches(e.DisplayName));

        public static bool IsNanaZipInstalled()
        {
            try
            {
                using RegistryKey? packages = Registry.CurrentUser.OpenSubKey(
                    @"Software\Classes\Local Settings\Software\Microsoft\Windows\CurrentVersion\AppModel\Repository\Packages");
                return packages != null && packages.GetSubKeyNames().Any(n => n.Contains("NanaZip", StringComparison.OrdinalIgnoreCase));
            }
            catch
            {
                return false;
            }
        }

        public static List<(string Name, string ProductCode)> FindLibreOfficeProducts()
        {
            var found = new List<(string Name, string ProductCode)>();
            foreach (UninstallEntry entry in Snapshot())
            {
                if (entry.Hive == RegistryHive.LocalMachine
                    && entry.KeyName.StartsWith("{")
                    && entry.DisplayName.StartsWith("LibreOffice", StringComparison.OrdinalIgnoreCase)
                    && !found.Any(f => f.ProductCode == entry.KeyName))
                    found.Add((entry.DisplayName, entry.KeyName));
            }
            return found.OrderBy(f => f.Name.Contains("Pack", StringComparison.OrdinalIgnoreCase) ? 0 : 1).ToList();
        }

        public static bool IsAmdChipsetInstalled() => IsListed(IsAmdChipsetName);

        public static bool IsAmdAdrenalinInstalled() =>
            File.Exists(@"C:\Program Files\AMD\CNext\CNext\RadeonSoftware.exe") || IsListed(IsAmdAdrenalinName);

        public static bool IsNvidiaAppInstalled() =>
            File.Exists(@"C:\Program Files\NVIDIA Corporation\NVIDIA App\CEF\NVIDIA App.exe") || IsListed(IsNvidiaAppName);

        public static bool IsAmdChipsetName(string name) =>
            name.StartsWith("AMD Chipset Software", StringComparison.OrdinalIgnoreCase);

        public static bool IsAmdAdrenalinName(string name) =>
            name.Equals("AMD Software", StringComparison.OrdinalIgnoreCase) ||
            name.StartsWith("AMD Software: Adrenalin Edition", StringComparison.OrdinalIgnoreCase);

        public static bool IsNvidiaAppName(string name) =>
            Regex.IsMatch(name, @"^NVIDIA App( v?\d[\d.]*)?$", RegexOptions.IgnoreCase);
    }
}
