using System;

namespace LauncherMinecraftConsoleVersion.Minecraft
{
    public class MinecraftVersion
    {
        /// <summary>
        /// Gets the ID of the Minecraft version.
        /// </summary>
        public string Id { get; }

        /// <summary>
        /// Initializes a new instance of the <see cref="MinecraftVersion"/> class with the specified ID.
        /// </summary>
        /// <param name="id">The ID of the Minecraft version.</param>
        public MinecraftVersion(string id)
        {
            Id = id;
        }
    }
}
