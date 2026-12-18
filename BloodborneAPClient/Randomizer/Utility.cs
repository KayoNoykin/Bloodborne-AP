using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Bloodborne_AP.Randomizer
{
    public class Utility
    {
        // Hash utilities
        private static readonly SHA1 SHA1 = SHA1.Create();
        private static string FormatHash(byte[] hash) => string.Join("", hash.Select(x => $"{x:x2}"));
        public static string GetSHA1FileHash(string path)
        {
            using (FileStream stream = File.OpenRead(path))
            {
                return FormatHash(SHA1.ComputeHash(stream));
            }
        }
    }
}
