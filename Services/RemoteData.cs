using System;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using PlutoPoint_Installer.Models;

// Copyright © Charlie Howard 2016-2026 All rights reserved

namespace PlutoPoint_Installer.Services
{
    public static class RemoteData
    {
        private const string BaseUrl = "https://raw.githubusercontent.com/ProfessorShroom/PlutoPoint-Installer/refs/heads/main/Data/";

        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

        private static readonly string[] IpServices =
        {
            "https://api.ipify.org",
            "https://ipv4.icanhazip.com",
            "https://ifconfig.me/ip",
            "https://checkip.amazonaws.com"
        };

        public static Task<DownloadUrls?> GetDownloadUrlsAsync(Action<string> log) => LoadAsync<DownloadUrls>("Downloads.json", "URLs", log);

        public static Task<PasswordHashes?> GetPasswordHashesAsync(Action<string> log) => LoadAsync<PasswordHashes>("PasswordsV2.json", "hashes", log);

        public static async Task<Shop> DetectShopAsync(Action<string> log)
        {
            Task<string?> ipTask = GetPublicIpAsync();
            Task<LocationHashes?> hashesTask = LoadAsync<LocationHashes>("IPsV2.json", "hashes", log);
            await Task.WhenAll(ipTask, hashesTask);
            string? ip = ipTask.Result;
            if (ip == null)
            {
                log("⚠️ Couldn't get this computer's public IP address.");
                return Shop.Unknown;
            }
            LocationHashes? hashes = hashesTask.Result;
            return hashes == null ? Shop.Unknown : await Task.Run(() => MatchShop(ip, hashes));
        }

        public static Shop MatchShop(string ip, LocationHashes hashes)
        {
            var candidates = new[]
            {
                (Shop: Shop.Romsey, Hash: hashes.romsey),
                (Shop: Shop.ChandlersFord, Hash: hashes.chandlersFord),
                (Shop: Shop.Highcliffe, Hash: hashes.highcliffe)
            };
            var matched = new bool[candidates.Length];
            Parallel.For(0, candidates.Length, i => matched[i] = SecretHasher.Verify(ip, candidates[i].Hash));
            int index = Array.IndexOf(matched, true);
            return index < 0 ? Shop.Unknown : candidates[index].Shop;
        }

        public static Task<bool> IsPasswordAllowedAsync(string password, PasswordHashes hashes) =>
            Task.Run(() => hashes.allowedHashes.AsParallel().Any(hash => SecretHasher.Verify(password, hash)));

        private static async Task<T?> LoadAsync<T>(string file, string what, Action<string> log) where T : class
        {
            try
            {
                using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(30));
                string json = await Downloader.Http.GetStringAsync(BaseUrl + file, timeout.Token);
                return JsonSerializer.Deserialize<T>(json, JsonOptions);
            }
            catch (Exception ex)
            {
                log($"❌ Failed to load {what}: {ex.Message}");
                return null;
            }
        }

        private static async Task<string?> GetPublicIpAsync()
        {
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
            var pending = IpServices.Select(service => FetchIpAsync(service, timeout.Token)).ToList();
            while (pending.Count > 0)
            {
                Task<string?> done = await Task.WhenAny(pending);
                pending.Remove(done);
                string? ip = await done;
                if (ip != null)
                {
                    timeout.Cancel();
                    return ip;
                }
            }
            return null;
        }

        private static async Task<string?> FetchIpAsync(string service, CancellationToken token)
        {
            try
            {
                string ip = (await Downloader.Http.GetStringAsync(service, token)).Trim();
                return IPAddress.TryParse(ip, out IPAddress? address) && address.AddressFamily == AddressFamily.InterNetwork ? ip : null;
            }
            catch
            {
                return null;
            }
        }
    }
}
