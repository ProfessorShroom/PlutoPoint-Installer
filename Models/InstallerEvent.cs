using System;
using System.Collections.Generic;

// Copyright © Charlie Howard 2016-2026 All rights reserved

namespace PlutoPoint_Installer.Models
{
    public class InstallerEvent
    {
        public string Name { get; set; } = null!;
        public Func<DateTime, bool> IsActiveToday { get; set; } = null!;
        public List<string> Messages { get; set; } = [];
        public Action? PlaySound { get; set; }
        public string? TitleSuffix { get; set; }
    }
}