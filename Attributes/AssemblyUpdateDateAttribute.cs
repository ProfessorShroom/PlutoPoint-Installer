using System;

// Copyright © Charlie Howard 2016-2026 All rights reserved

namespace PlutoPoint_Installer.Attributes
{
    [AttributeUsage(AttributeTargets.Assembly)]
    public sealed class AssemblyUpdateDateAttribute : Attribute
    {
        public string Date { get; }
        public AssemblyUpdateDateAttribute(string date)
        {
            Date = date;
        }
    }
}