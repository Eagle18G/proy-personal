using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Nexus.Core
{
    public static class HashUtils
    {
        public static string GenerateFingerprint(string fnName, object? @params, Dictionary<string, object>? context = null)
        {
            var paramJson = @params == null ? "" : JsonSerializer.Serialize(@params);
            var contextJson = context == null ? "" : JsonSerializer.Serialize(context);
            
            var raw = $"{fnName}:{paramJson}:{contextJson}";
            return ComputeHash(raw);
        }

        private static string ComputeHash(string input)
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(input);
            var hash = sha256.ComputeHash(bytes);
            return Convert.ToHexString(hash)[..16].ToLower();
        }
    }
}