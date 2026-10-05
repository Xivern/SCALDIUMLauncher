using System;
using System.Collections.Generic;
using System.Text;

namespace LauncherMinecraftConsoleVersion.Minecraft
{
    public class LaunchConfiguration
    {
        public MinecraftVersion Version { get; }

        public int MaximumMemory { get; }

        public LaunchConfiguration(MinecraftVersion version, int maximumMemory)
        {
            Version = version;
            MaximumMemory = maximumMemory;
        }
    }
}
