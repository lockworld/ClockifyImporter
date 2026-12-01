using System;
using System.Collections.Generic;
using System.Configuration;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Net;

namespace ClockifyImport.ConsoleApp
{
    internal static class ApiHelper
    {
        internal static string apiBase = GetRequiredSetting("ApiUrlBase", isSecret: false).Trim().Trim('/');
        private static readonly (string WorkspaceId, string UserId, string ApiKey) secrets = SecretStore.Load();
        internal static string workspaceId = secrets.WorkspaceId;
        internal static string userId = secrets.UserId;
        internal static string apiKey = secrets.ApiKey;

        private static string GetRequiredSetting(string key, bool isSecret)
        {
            // Secrets must come from environment variables
            if (isSecret)
            {
                var secretValue = Environment.GetEnvironmentVariable(key);
                if (!string.IsNullOrWhiteSpace(secretValue))
                {
                    return secretValue.Trim();
                }

                throw new InvalidOperationException($"Missing required environment variable: {key}");
            }

            // Non-secrets can come from App.config
            var value = ConfigurationManager.AppSettings[key];
            if (!string.IsNullOrWhiteSpace(value))
            {
                return value.Trim();
            }

            throw new InvalidOperationException($"Missing required App.config setting: {key}");
        }
        internal static void GetTimeEntries(DateTime start, DateTime end)
        {
            try
            {
                string requestUrl = $"{apiBase}/workspaces/{workspaceId}/user/{userId}/time-entries?workspaceId={workspaceId}&userId={userId}&start=2026-06-15T00:00:00Z";
                ValidateUrl(requestUrl);
                using var handler = new HttpClientHandler
                {
                    AllowAutoRedirect = false
                };
                using var client = new HttpClient(handler);
                using var request = new HttpRequestMessage(HttpMethod.Get, requestUrl);
                request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                request.Headers.Add("x-api-key", apiKey);

                using HttpResponseMessage response = client.Send(request);

                if (response.StatusCode != HttpStatusCode.OK)
                {
                    throw new HttpRequestException(
                        $"Clockify API call failed. Status: {(int)response.StatusCode} ({response.StatusCode}).");
                }

                // Read entire payload into memory for now
                string responseBody = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                if (MenuHelper.GetYesNo("View stack trace?"))
                {
                    Console.WriteLine(ex.ToString());
                }
                MenuHelper.Continue();
            }
        }

        internal static void ValidateUrl(string testurl)
        {
            Uri parsedAddress;
            bool isValidAddress = Uri.TryCreate(
                testurl,
                UriKind.Absolute,
                out parsedAddress);
            if (!isValidAddress || parsedAddress.Scheme != Uri.UriSchemeHttps)
            {
                string err = "The ApiBaseUrl (" + ApiHelper.apiBase + ") configuration must contain an absolute HTTPS base address.";
                throw new ArgumentException(err);
            }
        }
    }
}
