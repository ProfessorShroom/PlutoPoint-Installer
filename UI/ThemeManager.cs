using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using PlutoPoint_Installer.Models;
using PlutoPoint_Installer.Utilities;
using PlutoPoint_Installer.Views;

// Copyright © Charlie Howard 2016-2026 All rights reserved

namespace PlutoPoint_Installer.UI
{
    public class ThemeManager
    {
        private readonly List<InstallerEvent> _events = new List<InstallerEvent>();

        private static Bitmap LoadImage(string name) =>
            new Bitmap(AssetLoader.Open(new Uri($"avares://Computer Repair Centre Installer/Resources/images/{name}.png")));

        private static WindowIcon LoadIcon(string name) =>
            new WindowIcon(AssetLoader.Open(new Uri($"avares://Computer Repair Centre Installer/Resources/icons/{name}.ico")));

        public ThemeManager()
        {
            // Pancake Day
            _events.Add(new InstallerEvent
            {
                Name = "Pancake Day",
                IsActiveToday = (date) => date.Date == GetShroveTuesday(date.Year),
                GradientTop = Color.FromArgb(255, 242, 200, 150),
                GradientBottom = Color.FromArgb(255, 205, 145, 95),
                LogColor = Color.FromArgb(255, 95, 55, 25),
                Messages = new List<string> { "", "🥞 It's Pancake Day!", "Don't forget to have some pancakes you fat bastard!", "" },
                OverlayImage = "pancake",
                TitleSuffix = "Pancake Day!",
                TextColor = Color.FromArgb(255, 95, 55, 25),
                AccentStart = Color.FromArgb(255, 194, 65, 12),
                AccentEnd = Color.FromArgb(255, 234, 138, 0)
            });

            var fixedEvents = new[]
            {
                new {
                    Name = "New Year",
                    Title = (string?)"Happy New Year!",
                    M = 12, D = 31, M2 = 1, D2 = 5,
                    Top = Color.FromArgb(255, 255, 210, 90), Bot = Color.FromArgb(255, 198, 140, 35), Log = Color.FromArgb(255, 90, 65, 15),
                    Text = Color.FromArgb(255, 90, 65, 15),
                    AccentA = Color.FromArgb(255, 74, 20, 140), AccentB = Color.FromArgb(255, 173, 20, 87),
                    Sound = (Action?)AudioEffects.PlayCompleteNewYearsChime,
                    Msg = new List<string> { "", "🎉 Happy New Year!", "" },
                    Img = "newyear", Icon = (string?)null, Rot = 0f, Egg = (string?)null
                },
                new {
                    Name = "Christmas",
                    Title = (string?)"Merry Christmas!",
                    M = 12, D = 1, M2 = 12, D2 = 31,
                    Top = Color.FromArgb(255, 18, 110, 58), Bot = Color.FromArgb(255, 120, 18, 32), Log = Colors.White,
                    Text = Colors.White,
                    AccentA = Color.FromArgb(255, 255, 90, 90), AccentB = Color.FromArgb(255, 255, 215, 0),
                    Sound = (Action?)AudioEffects.PlayCompleteChristmasChime,
                    Msg = new List<string> { "", "🎄 Merry Christmas!", "" },
                    Img = "christmas", Icon = (string?)"computerRepairCentreIconChristmas", Rot = 0f, Egg = (string?)"easterEggs/christmasAtWork.jpg"
                },
                new {
                    Name = "Halloween",
                    Title = (string?)"Happy Halloween!",
                    M = 10, D = 24, M2 = 10, D2 = 31,
                    Top = Color.FromArgb(255, 35, 35, 35), Bot = Color.FromArgb(255, 120, 45, 0), Log = Colors.White,
                    Text = Colors.White,
                    AccentA = Color.FromArgb(255, 255, 122, 0), AccentB = Color.FromArgb(255, 255, 179, 71),
                    Sound = (Action?)AudioEffects.PlayCompleteHalloweenChime,
                    Msg = new List<string> { "", "🎃 Boo! Happy Halloween!", "" },
                    Img = "pumpkin", Icon = (string?)"computerRepairCentreIconHalloween", Rot = 0f, Egg = (string?)null
                },
                new {
                    Name = "Valentines",
                    Title = (string?)"Happy Valentine's Day!",
                    M = 2, D = 14, M2 = 2, D2 = 14,
                    Top = Color.FromArgb(255, 245, 215, 225), Bot = Color.FromArgb(255, 214, 150, 175), Log = Color.FromArgb(255, 135, 20, 50),
                    Text = Color.FromArgb(255, 135, 20, 50),
                    AccentA = Color.FromArgb(255, 176, 16, 58), AccentB = Color.FromArgb(255, 224, 36, 94),
                    Sound = (Action?)AudioEffects.PlayCompleteValentinesChime,
                    Msg = new List<string> { "", "❤️ Happy Valentines Day!", "" },
                    Img = "heart", Icon = (string?)"computerRepairCentreIconValentines", Rot = 30f, Egg = (string?)null
                },
                new {
                    Name = "Puffin Day",
                    Title = (string?)"World P̶e̶l̶i̶c̶a̶n̶ Puffin Day!",
                    M = 4, D = 14, M2 = 4, D2 = 14,
                    Top = Color.FromArgb(255, 35, 45, 70), Bot = Color.FromArgb(255, 90, 125, 160), Log = Colors.White,
                    Text = Colors.White,
                    AccentA = Color.FromArgb(255, 255, 106, 19), AccentB = Color.FromArgb(255, 255, 176, 0),
                    Sound = (Action?)null,
                    Msg = new List<string> { "", "🐧 Today is World Puffin day!", "" },
                    Img = "puffin", Icon = (string?)"computerRepairCentreIconPuffin", Rot = 0f, Egg = (string?)null
                },
                new {
                    Name = "Duck Day",
                    Title = (string?)"National Duck Day!",
                    M = 4, D = 4, M2 = 4, D2 = 4,
                    Top = Color.FromArgb(255, 215, 185, 125), Bot = Color.FromArgb(255, 150, 120, 78), Log = Color.FromArgb(255, 76, 94, 64),
                    Text = Color.FromArgb(255, 76, 94, 64),
                    AccentA = Color.FromArgb(255, 0, 105, 92), AccentB = Color.FromArgb(255, 21, 101, 192),
                    Sound = (Action?)null,
                    Msg = new List<string> { "", "🦆 Today is National Duck day!", "Did someone say duck?", "" },
                    Img = "duck", Icon = (string?)null, Rot = 0f, Egg = (string?)null
                },
                new {
                    Name = "Dachshund Day",
                    Title = (string?)"National Dachshund Day!",
                    M = 6, D = 21, M2 = 6, D2 = 21,
                    Top = Color.FromArgb(255, 245, 228, 212), Bot = Color.FromArgb(255, 205, 170, 138), Log = Color.FromArgb(255, 110, 72, 45),
                    Text = Color.FromArgb(255, 110, 72, 45),
                    AccentA = Color.FromArgb(255, 198, 40, 40), AccentB = Color.FromArgb(255, 224, 155, 0),
                    Sound = (Action?)null,
                    Msg = new List<string> { "", "🌭 Today is National Dachshund day!", "" },
                    Img = "pluto", Icon = (string?)"plutoLogo", Rot = 0f, Egg = (string?)null
                },
                new {
                    Name = "Pluto Day",
                    Title = (string?)null,
                    M = 3, D = 12, M2 = 3, D2 = 12,
                    Top = Color.FromArgb(255, 242, 225, 210), Bot = Color.FromArgb(255, 182, 132, 92), Log = Color.FromArgb(255, 108, 72, 48),
                    Text = Color.FromArgb(255, 108, 72, 48),
                    AccentA = Color.FromArgb(255, 106, 27, 154), AccentB = Color.FromArgb(255, 216, 27, 96),
                    Sound = (Action?)null,
                    Msg = new List<string> { "", "🪐🌭🎂 Today is Pluto's Birthday!", "" },
                    Img = "pluto", Icon = (string?)"plutoLogo", Rot = 0f, Egg = (string?)null
                },
                new {
                    Name = "Hippo Day",
                    Title = (string?)"World Hippo Day!",
                    M = 2, D = 15, M2 = 2, D2 = 15,
                    Top = Color.FromArgb(255, 98, 98, 105), Bot = Color.FromArgb(255, 58, 58, 64), Log = Colors.White,
                    Text = Colors.White,
                    AccentA = Color.FromArgb(255, 248, 165, 194), AccentB = Color.FromArgb(255, 214, 162, 232),
                    Sound = (Action?)null,
                    Msg = new List<string> { "", "🦛 Today is World Hippo day!", "Don't get too excited Steve", "" },
                    Img = "hippo", Icon = (string?)null, Rot = 0f, Egg = (string?)null
                },
                new {
                    Name = "Rhino Day",
                    Title = (string?)"World Rhino Day!",
                    M = 9, D = 22, M2 = 9, D2 = 22,
                    Top = Color.FromArgb(255, 110, 110, 115), Bot = Color.FromArgb(255, 62, 62, 68), Log = Colors.White,
                    Text = Colors.White,
                    AccentA = Color.FromArgb(255, 255, 183, 77), AccentB = Color.FromArgb(255, 255, 138, 101),
                    Sound = (Action?)null,
                    Msg = new List<string> { "", "🦏 Today is World Rhino day!", "Don't get too excited Steve", "" },
                    Img = "rhino", Icon = (string?)null, Rot = 0f, Egg = (string?)null
                },
                new {
                    Name = "Star Wars Day",
                    Title = (string?)"May the 4th Be With You!",
                    M = 5, D = 4, M2 = 5, D2 = 4,
                    Top = Color.FromArgb(255, 34, 34, 34), Bot = Color.FromArgb(255, 40, 40, 40), Log = Colors.White,
                    Text = Colors.White,
                    AccentA = Color.FromArgb(255, 255, 232, 31), AccentB = Color.FromArgb(255, 255, 179, 0),
                    Sound = (Action?)null,
                    Msg = new List<string> { "", "🌌 Today is Star Wars day!", "May the 4th be with you!", "" },
                    Img = "starwars", Icon = (string?)null, Rot = 0f, Egg = (string?)null
                }
            };

            foreach (var e in fixedEvents)
            {
                _events.Add(new InstallerEvent
                {
                    Name = e.Name,
                    IsActiveToday = (date) =>
                    {
                        DateTime start = new DateTime(date.Year, e.M, e.D);
                        DateTime end = new DateTime(date.Year, e.M2, e.D2);
                        return (start <= end) ? (date >= start && date <= end) : (date >= start || date <= end);
                    },
                    GradientTop = e.Top,
                    GradientBottom = e.Bot,
                    LogColor = e.Log,
                    PlaySound = e.Sound,
                    Messages = e.Msg,
                    OverlayImage = e.Img,
                    OverlayIcon = e.Icon,
                    EasterEggImage = e.Egg,
                    RotationDegrees = e.Rot,
                    TitleSuffix = e.Title,
                    TextColor = e.Text,
                    AccentStart = e.AccentA,
                    AccentEnd = e.AccentB
                });
            }

            AddBirthday("Charlie", 4, 6);
            AddBirthday("Dean", 4, 21);
            AddBirthday("Howard", 5, 16);
            AddBirthday("Adam", 6, 9);
            AddBirthday("Steve", 6, 24);
            AddBirthday("Geeth", 7, 25);
        }

        private void AddBirthday(string name, int month, int day)
        {
            _events.Add(new InstallerEvent
            {
                Name = $"{name}'s Birthday",
                IsActiveToday = (date) => date.Month == month && date.Day == day,
                GradientTop = Color.FromArgb(255, 175, 220, 228),
                GradientBottom = Color.FromArgb(255, 245, 182, 198),
                LogColor = Color.FromArgb(255, 80, 60, 75),
                PlaySound = (Action?)AudioEffects.PlayCompleteBirthdayChime,
                Messages = new List<string> { "", $"🎂 It is {name}'s birthday today!", $"🎉 Happy birthday {name}!", "" },
                OverlayImage = "present",
                OverlayIcon = "computerRepairCentreIconBirthday",
                RotationDegrees = 0f,
                TitleSuffix = $"{name}'s Birthday!",
                TextColor = Color.FromArgb(255, 80, 60, 75),
                AccentStart = Color.FromArgb(255, 216, 27, 96),
                AccentEnd = Color.FromArgb(255, 142, 36, 170)
            });
        }

        // Logic for Shrove Tuesday
        private DateTime GetShroveTuesday(int year)
        {
            int a = year % 19;
            int b = year / 100;
            int c = year % 100;
            int d = b / 4;
            int e = b % 4;
            int f = (b + 8) / 25;
            int g = (b - f + 1) / 3;
            int h = (19 * a + b - d - g + 15) % 30;
            int i = c / 4;
            int k = c % 4;
            int l = (32 + 2 * e + 2 * i - h - k) % 7;
            int m = (a + 11 * h + 22 * l) / 451;
            int month = (h + l - 7 * m + 114) / 31;
            int day = ((h + l - 7 * m + 114) % 31) + 1;

            return new DateTime(year, month, day).AddDays(-47);
        }

        public static bool EventsDisabled { get; set; }

        public InstallerEvent? GetCurrentEvent() => EventsDisabled ? null : GetEvent(DateTime.Today);

        public InstallerEvent? GetEvent(DateTime date) => _events.FirstOrDefault(e => e.IsActiveToday(date));

        public void ApplyThemeAndMessages(Action<Color, Color, Color> applyGradient, Action<string> appendLine)
        {
            var currentEvent = GetCurrentEvent();
            if (currentEvent != null)
            {
                applyGradient(currentEvent.GradientTop, currentEvent.GradientBottom, currentEvent.LogColor);
                foreach (var msg in currentEvent.Messages) appendLine(msg);
            }
        }

        public void ApplyTitle(Action<string> applyTitleSuffix)
        {
            var currentEvent = GetCurrentEvent();
            if (currentEvent != null && !string.IsNullOrWhiteSpace(currentEvent.TitleSuffix))
            {
                applyTitleSuffix(currentEvent.TitleSuffix);
            }
        }

        public void ApplyButtonTheme(Action<Color, Color> applyButtonColors)
        {
            var currentEvent = GetCurrentEvent();
            if (currentEvent != null)
            {
                applyButtonColors(currentEvent.GradientTop, currentEvent.TextColor);
            }
        }

        public void ApplyTextColor(Action<Color> applyTextColor)
        {
            var currentEvent = GetCurrentEvent();
            if (currentEvent != null)
            {
                applyTextColor(currentEvent.TextColor);
            }
        }

        public void ApplyTitleAccent(Action<Color, Color> applyTitleAccent)
        {
            var currentEvent = GetCurrentEvent();
            if (currentEvent != null)
            {
                applyTitleAccent(currentEvent.AccentStart, currentEvent.AccentEnd);
            }
        }

        public void PlayEventSound()
        {
            var currentEvent = GetCurrentEvent();
            if (currentEvent != null && currentEvent.PlaySound != null)
            {
                currentEvent.PlaySound();
            }
            else
            {
                AudioEffects.PlayCompleteChime();
            }
        }

        public void UpdateGUIEvent(Window window, Image overlayImageControl)
        {
            var currentEvent = GetCurrentEvent();
            if (currentEvent == null) return;
            if (currentEvent.OverlayIcon != null)
                window.Icon = LoadIcon(currentEvent.OverlayIcon);
            overlayImageControl.Source = currentEvent.OverlayImage != null ? LoadImage(currentEvent.OverlayImage) : null;
            overlayImageControl.IsVisible = currentEvent.OverlayImage != null;
            if (overlayImageControl.RenderTransform is RotateTransform rotateTransform)
                rotateTransform.Angle = currentEvent.RotationDegrees;
            if (currentEvent.OverlayImage != null && currentEvent.EasterEggImage != null)
            {
                string title = currentEvent.TitleSuffix ?? currentEvent.Name;
                Bitmap easterEgg = new Bitmap(AssetLoader.Open(new Uri($"avares://Computer Repair Centre Installer/Resources/images/{currentEvent.EasterEggImage}")));
                overlayImageControl.IsHitTestVisible = true;
                overlayImageControl.Cursor = new Cursor(StandardCursorType.Hand);
                overlayImageControl.PointerPressed += (_, _) => new EasterEggWindow(title, easterEgg, window.Icon).Show(window);
            }
        }
    }
}
