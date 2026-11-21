
using System;
using System.Security.Cryptography;
using System.Text;

namespace LauncherMinecraftConsoleVersion.Player
{
    /// <summary>
    /// Génère les UUID des joueurs Minecraft en mode hors ligne.
    /// </summary>
    public static class OfflinePlayerUUID
    {
        public static string Generate(string username)
        {
            string playerName = "OfflinePlayer:" + username;

            byte[] hash = MD5.HashData(Encoding.UTF8.GetBytes(playerName));

            hash[6] = (byte)((hash[6] & 0x0F) | 0x30);
            hash[8] = (byte)((hash[8] & 0x3F) | 0x80);

            return new Guid(hash, true).ToString();
        }
    }
}