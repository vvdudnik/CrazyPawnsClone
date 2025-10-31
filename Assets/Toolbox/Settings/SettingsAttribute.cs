using System;

namespace Toolbox.Settings
{
    public class SettingsAttribute : Attribute
    {
        public readonly string Name;
        public readonly string Path;

        public SettingsAttribute(string name, string path = "")
        {
            Name = name;
            Path = path;
        }
    }
}