using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace ClockifyImport.ConsoleApp
{
    internal sealed class SecretStore
    {
        private sealed class SecretModel
        {
            public string WorkspaceId { get; set; } = "";
            public string UserId { get; set; } = "";
            public string ApiKey { get; set; } = "";
        }

        private static readonly string DirectoryPath = AppContext.BaseDirectory;
        private static readonly string FilePath = Path.Combine(DirectoryPath, "secrets.json");

        internal static (string WorkspaceId, string UserId, string ApiKey) Load()
        {
            if (!File.Exists(FilePath))
                throw new InvalidOperationException($"Secrets file not found: {FilePath}");

            var json = File.ReadAllText(FilePath);
            var model = JsonSerializer.Deserialize<SecretModel>(json) ?? new SecretModel();

            return (Decrypt(model.WorkspaceId), Decrypt(model.UserId), Decrypt(model.ApiKey));
        }

        internal static void Save(string workspaceId, string userId, string apiKey)
        {
            Directory.CreateDirectory(DirectoryPath);

            var model = new SecretModel
            {
                WorkspaceId = Encrypt(workspaceId),
                UserId = Encrypt(userId),
                ApiKey = Encrypt(apiKey)
            };

            var json = JsonSerializer.Serialize(model, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(FilePath, json);
        }

        private static string Encrypt(string plainText)
        {
            var bytes = Encoding.UTF8.GetBytes(plainText);
            var protectedBytes = ProtectedData.Protect(bytes, null, DataProtectionScope.CurrentUser);
            return Convert.ToBase64String(protectedBytes);
        }

        private static string Decrypt(string encryptedBase64)
        {
            var protectedBytes = Convert.FromBase64String(encryptedBase64);
            var bytes = ProtectedData.Unprotect(protectedBytes, null, DataProtectionScope.CurrentUser);
            return Encoding.UTF8.GetString(bytes);
        }
    }
}