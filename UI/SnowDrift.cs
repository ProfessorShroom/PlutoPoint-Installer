using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Immutable;

// Copyright © Charlie Howard 2016-2026 All rights reserved

namespace PlutoPoint_Installer.UI
{
    // Snow that has landed at the bottom of the window. It builds up in uneven mounds where the flakes fall.
    public sealed class SnowDrift : Control
    {
        public const double Deepest = 20;
        private const double Step = 5.5;
        private const int Columns = 1400;

        private static readonly IBrush Snow = new ImmutableLinearGradientBrush(
            new[] { new ImmutableGradientStop(0, Colors.White), new ImmutableGradientStop(1, Color.Parse("#C9DAEE")) },
            startPoint: new RelativePoint(0, 0, RelativeUnit.Relative),
            endPoint: new RelativePoint(0, 1, RelativeUnit.Relative));

        private readonly double[] _depth = new double[Columns + 1];
        private readonly double[] _most = new double[Columns + 1];

        public SnowDrift()
        {
            ClipToBounds = true;

            // How deep each part can get, so a full drift still has hills and dips.
            double a = Random.Shared.NextDouble() * 6, b = Random.Shared.NextDouble() * 6, c = Random.Shared.NextDouble() * 6;
            for (int i = 0; i <= Columns; i++)
            {
                double x = i * Step;
                double hills = 0.5 * Math.Sin(x / 57 + a) + 0.3 * Math.Sin(x / 23.5 + b) + 0.2 * Math.Sin(x / 10.8 + c);
                _most[i] = Deepest * (0.65 + 0.35 * hills);
            }
        }

        public double? Ground => Bounds.Height > 0 ? Bounds.Height : null;

        public double DepthAt(double x)
        {
            double column = Math.Clamp(x / Step, 0, Columns);
            int left = Math.Min((int)column, Columns - 1);
            return _depth[left] + (_depth[left + 1] - _depth[left]) * (column - left);
        }

        public void Land(double x, double radius)
        {
            double centre = x / Step;
            for (int i = Math.Max(0, (int)centre - 8); i <= Math.Min(Columns, (int)centre + 9); i++)
            {
                double away = (i - centre) / 2.2;
                double room = 1 - _depth[i] / _most[i];
                _depth[i] += radius * 0.6 * Math.Exp(-away * away) * Math.Max(0, room);
            }
        }

        public override void Render(DrawingContext context)
        {
            if (Ground is not { } ground)
                return;

            // Makes the whole strip clickable, however little snow there is.
            context.DrawRectangle(Brushes.Transparent, null, new Rect(0, ground - Deepest, Bounds.Width, Deepest));
            if (_depth.Max() < 0.3)
                return;

            int last = Math.Clamp((int)Math.Ceiling(Bounds.Width / Step), 1, Columns);
            Point Top(int i) => new(i * Step, ground - _depth[i]);
            var shape = new StreamGeometry();
            using (var draw = shape.Open())
            {
                draw.BeginFigure(new Point(0, ground), true);
                draw.LineTo(Top(0));
                for (int i = 1; i < last; i++)
                    draw.QuadraticBezierTo(Top(i), Top(i) + (Top(i + 1) - Top(i)) / 2);
                draw.LineTo(Top(last));
                draw.LineTo(new Point(last * Step, ground));
                draw.EndFigure(true);
            }
            context.DrawGeometry(Snow, null, shape);
        }
    }
}
