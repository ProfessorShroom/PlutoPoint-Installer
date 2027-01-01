using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using PlutoPoint_Installer.Models;
using PlutoPoint_Installer.Utilities;
using PlutoPoint_Installer.Views;

// Copyright © Charlie Howard 2016-2027 All rights reserved

namespace PlutoPoint_Installer.UI
{
    public class ThemeManager
    {
        private readonly List<InstallerEvent> _events = new List<InstallerEvent>();

        public ThemeManager()
        {
            // Pancake Day
            _events.Add(new InstallerEvent
            {
                Name = "Pancake Day",
                IsActiveToday = (date) => date.Date == GetShroveTuesday(date.Year),
                Messages = new List<string> { "", "🥞 It's Pancake Day!", "Don't forget to have some pancakes you fat bastard!", "" },
                TitleSuffix = "Pancake Day!"
            });

            var fixedEvents = new[]
            {
                new {
                    Name = "New Year",
                    Title = (string?)"Happy New Year!",
                    M = 12, D = 31, M2 = 1, D2 = 5,
                    Sound = (Action?)AudioEffects.PlayCompleteNewYearsChime,
                    Msg = new List<string> { "", "🎉 Happy New Year!", "" }
                },
                new {
                    Name = "Christmas",
                    Title = (string?)"Merry Christmas!",
                    M = 12, D = 1, M2 = 12, D2 = 31,
                    Sound = (Action?)AudioEffects.PlayCompleteChristmasChime,
                    Msg = new List<string> { "", "🎄 Merry Christmas!", "" }
                },
                new {
                    Name = "Halloween",
                    Title = (string?)"Happy Halloween!",
                    M = 10, D = 24, M2 = 10, D2 = 31,
                    Sound = (Action?)AudioEffects.PlayCompleteHalloweenChime,
                    Msg = new List<string> { "", "🎃 Boo! Happy Halloween!", "" }
                },
                new {
                    Name = "Valentines",
                    Title = (string?)"Happy Valentine's Day!",
                    M = 2, D = 14, M2 = 2, D2 = 14,
                    Sound = (Action?)AudioEffects.PlayCompleteValentinesChime,
                    Msg = new List<string> { "", "❤️ Happy Valentines Day!", "" }
                },
                new {
                    Name = "Puffin Day",
                    Title = (string?)"World P̶e̶l̶i̶c̶a̶n̶ Puffin Day!",
                    M = 4, D = 14, M2 = 4, D2 = 14,
                    Sound = (Action?)null,
                    Msg = new List<string> { "", "🐧 Today is World Puffin day!", "" }
                },
                new {
                    Name = "Duck Day",
                    Title = (string?)"National Duck Day!",
                    M = 4, D = 4, M2 = 4, D2 = 4,
                    Sound = (Action?)null,
                    Msg = new List<string> { "", "🦆 Today is National Duck day!", "Did someone say duck?", "" }
                },
                new {
                    Name = "Dachshund Day",
                    Title = (string?)"National Dachshund Day!",
                    M = 6, D = 21, M2 = 6, D2 = 21,
                    Sound = (Action?)null,
                    Msg = new List<string> { "", "🌭 Today is National Dachshund day!", "" }
                },
                new {
                    Name = "Pluto Day",
                    Title = (string?)null,
                    M = 3, D = 12, M2 = 3, D2 = 12,
                    Sound = (Action?)null,
                    Msg = new List<string> { "", "🪐🌭🎂 Today is Pluto's Birthday!", "" }
                },
                new {
                    Name = "Hippo Day",
                    Title = (string?)"World Hippo Day!",
                    M = 2, D = 15, M2 = 2, D2 = 15,
                    Sound = (Action?)null,
                    Msg = new List<string> { "", "🦛 Today is World Hippo day!", "Don't get too excited Steve", "" }
                },
                new {
                    Name = "Rhino Day",
                    Title = (string?)"World Rhino Day!",
                    M = 9, D = 22, M2 = 9, D2 = 22,
                    Sound = (Action?)null,
                    Msg = new List<string> { "", "🦏 Today is World Rhino day!", "Don't get too excited Steve", "" }
                },
                new {
                    Name = "Star Wars Day",
                    Title = (string?)"May the 4th Be With You!",
                    M = 5, D = 4, M2 = 5, D2 = 4,
                    Sound = (Action?)null,
                    Msg = new List<string> { "", "🌌 Today is Star Wars day!", "May the 4th be with you!", "" }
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
                    PlaySound = e.Sound,
                    Messages = e.Msg,
                    TitleSuffix = e.Title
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
                PlaySound = (Action?)AudioEffects.PlayCompleteBirthdayChime,
                Messages = new List<string> { "", $"🎂 It is {name}'s birthday today!", $"🎉 Happy birthday {name}!", "" },
                TitleSuffix = $"{name}'s Birthday!"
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

        public void ShowMessages(Action<string> appendLine)
        {
            var currentEvent = GetCurrentEvent();
            if (currentEvent != null)
            {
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

        // Falling snow behind everything, piling up in the empty strip along the bottom. Clicking the pile opens the Christmas photo.
        public static void AddSnow(Window window, Panel root)
        {
            if (EventsDisabled || !Snowfall.IsChristmas(DateTime.Today)) return;

            var drift = new SnowDrift { Cursor = new Cursor(StandardCursorType.Hand) };
            var snow = new Snowfall(drift);
            root.Children.Insert(0, snow);
            root.Children.Add(drift);
            snow.Start(true);

            drift.PointerPressed += (_, _) =>
            {
                var photo = new Bitmap(AssetLoader.Open(new Uri("avares://Computer Repair Centre Installer/Resources/images/easterEggs/christmasAtWork.jpg")));
                new EasterEggWindow("Merry Christmas!", photo, window.Icon).Show(window);
            };
            window.PropertyChanged += (_, e) =>
            {
                if (e.Property != Window.WindowStateProperty) return;
                if (window.WindowState == WindowState.Minimized)
                    snow.Stop();
                else
                    snow.Start(true);
            };
        }
    }
}
