using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Imaging;

// Copyright © Charlie Howard 2016-2026 All rights reserved

namespace PlutoPoint_Installer.Views
{
    public class EasterEggWindow : Window
    {
        public EasterEggWindow(string title, Bitmap image, WindowIcon? icon)
        {
            Title = title;
            if (icon != null)
                Icon = icon;
            Width = image.Size.Width * 0.75;
            Height = image.Size.Height * 0.75;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            Background = Brushes.Black;
            Content = new Image { Source = image, Stretch = Stretch.Uniform };
        }
    }
}
