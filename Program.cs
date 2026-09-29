using LauncherMinecraftConsoleVersion.Core;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace LauncherMinecraftConsoleVersion;

public class Program
{
    public static void Main()
    {
        Launcher launcher = new Launcher();

        launcher.Run();
    }
}