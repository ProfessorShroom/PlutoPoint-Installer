using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

// Copyright © Charlie Howard 2016-2026 All rights reserved

namespace PlutoPoint_Installer.UI
{
    public sealed class Snowfall : Control
    {
        private const int FewestFlakes = 35;
        private const int MostFlakes = 140;

        private sealed record Flake(double X, double Y, double Radius, double Fall, double Sway, double SwaySpeed, double Phase, IBrush Brush);

        private readonly Flake[] _flakes = Enumerable.Range(0, MostFlakes).Select(_ => MakeFlake()).ToArray();
        private double _seconds;
        private TimeSpan? _last;
        private bool _falling;
        private int _run;
        private readonly SnowDrift _drift;

        public Snowfall(SnowDrift drift)
        {
            _drift = drift;
            IsHitTestVisible = false;
            ClipToBounds = true;
        }

        private static double Between(double min, double max) => min + Random.Shared.NextDouble() * (max - min);

        private static Flake MakeFlake()
        {
            double depth = Random.Shared.NextDouble();
            return new Flake(Between(0, 1), Between(0, 1), 1 + depth * 2.5, 25 + depth * 50, Between(8, 25), Between(0.4, 1.2),
                Between(0, Math.PI * 2), new SolidColorBrush(Colors.White, 0.35 + depth * 0.5).ToImmutable());
        }

        // 1 December to Twelfth Night, 5 January.
        public static bool IsChristmas(DateTime day) => day.Month == 12 || (day.Month == 1 && day.Day <= 5);

        public void Start(bool wanted)
        {
            _falling = wanted && IsChristmas(DateTime.Now);
            _drift.IsVisible = _falling;
            Restart();
        }

        public bool Falling => _falling;

        public void Stop()
        {
            _falling = false;
            _run++;
        }

        protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
        {
            base.OnAttachedToVisualTree(e);
            Restart();
        }

        protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
        {
            _run++;
            base.OnDetachedFromVisualTree(e);
        }

        private void Restart()
        {
            int run = ++_run;
            _last = null;
            InvalidateVisual();
            if (_falling)
                NextFrame(run);
        }

        private void NextFrame(int run) => Avalonia.Controls.TopLevel.GetTopLevel(this)?.RequestAnimationFrame(now =>
        {
            if (run != _run)
                return;
            double before = _seconds;
            _seconds += Math.Clamp((now - (_last ?? now)).TotalSeconds, 0, 0.05);
            _last = now;
            LandFlakes(before);
            InvalidateVisual();
            _drift.InvalidateVisual();
            NextFrame(run);
        });

        private int Count => Math.Clamp((int)Math.Round(Bounds.Width * Bounds.Height / 11000), FewestFlakes, MostFlakes);

        private Point Place(Flake flake, double seconds)
        {
            double lapHeight = Bounds.Height + flake.Radius * 2;
            double fallen = flake.Y * lapHeight + flake.Fall * seconds;
            double lap = Math.Floor(fallen / lapHeight);
            double y = fallen - lap * lapHeight - flake.Radius;
            double x = (flake.X + lap * 0.618) % 1 * Bounds.Width + Math.Sin(flake.Phase + flake.SwaySpeed * seconds) * flake.Sway;
            return new Point(x, y);
        }

        private void LandFlakes(double before)
        {
            if (Bounds.Width <= 0 || Bounds.Height <= 0 || _drift.Ground is not { } ground)
                return;
            foreach (var flake in _flakes.Take(Count))
            {
                var now = Place(flake, _seconds);
                double surface = ground - _drift.DepthAt(now.X);
                if (now.Y >= surface && Place(flake, before).Y < surface)
                    _drift.Land(now.X, flake.Radius);
            }
        }

        public override void Render(DrawingContext context)
        {
            double width = Bounds.Width, height = Bounds.Height;
            if (!_falling || width <= 0 || height <= 0)
                return;

            double? ground = _drift.Ground;
            foreach (var flake in _flakes.Take(Count))
            {
                var centre = Place(flake, _seconds);
                if (!(centre.Y >= ground))
                    context.DrawEllipse(flake.Brush, null, centre, flake.Radius, flake.Radius);
            }
        }
    }
}
