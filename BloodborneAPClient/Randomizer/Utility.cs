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

        // Add Utilities
        public static void AddMulti<K, V, T>(IDictionary<K, T> dict, K key, V value)
            where T : ICollection<V>, new()
        {
            if (!dict.TryGetValue(key, out T col))
            {
                dict[key] = col = new T();
            }
            col.Add(value);
        }

        public static void AddMultiNest<K, V, V2, T>(IDictionary<K, T> dict, K key, V value, V2 value2)
            where T : IDictionary<V, List<V2>>, new()
        {
            if (!dict.ContainsKey(key)) dict[key] = new T();
            AddMulti(dict[key], value, value2);
        }
    }
}
