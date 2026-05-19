using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using TikTokFarmer.Models;

namespace TikTokFarmer.Services
{
    /// <summary>
    /// GoLogin API client for .NET Framework 4.7.2
    /// </summary>
    public class GoLoginClient
    {
        private readonly string _apiToken;
        private readonly HttpClient _httpClient;
        private const string BaseUrl = "https://api.gologin.com";

        public GoLoginClient(string apiToken)
        {
            _apiToken = apiToken;
            _httpClient = new HttpClient();
            _httpClient.DefaultRequestHeaders.Add("Authorization", "Bearer " + apiToken);
            _httpClient.Timeout = TimeSpan.FromMinutes(5);
        }

        /// <summary>
        /// Create temporary profile
        /// </summary>
        public async Task<string> CreateTempProfileAsync(ProxyConfig proxy = null)
        {
            var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            var json = string.Format(@"{{
                ""name"": ""temp_{0}"",
                ""os"": ""win"",
                ""navigator"": {{
                    ""userAgent"": ""random"",
                    ""resolution"": ""1920x1080"",
                    ""language"": [""en-US"", ""en""]
                }},
                ""proxyEnabled"": {1},
                ""webRTC"": {{
                    ""mode"": ""alerted"",
                    ""enabled"": true
                }},
                ""timezone"": {{
                    ""enabled"": true,
                    ""fillBasedOnIp"": true
                }}
            }}", timestamp, proxy != null ? "true" : "false");

            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(BaseUrl + "/browser", content);
            response.EnsureSuccessStatusCode();

            var responseText = await response.Content.ReadAsStringAsync();
            var profileId = ExtractJsonValue(responseText, "id");

            if (string.IsNullOrEmpty(profileId))
                throw new Exception("Failed to create profile");

            return profileId;
        }

        /// <summary>
        /// Start browser and get WebSocket URL
        /// </summary>
        public async Task<string> StartProfileAsync(string profileId)
        {
            var response = await _httpClient.PostAsync(
                BaseUrl + "/browser/" + profileId + "/web",
                null
            );

            response.EnsureSuccessStatusCode();
            var responseText = await response.Content.ReadAsStringAsync();
            var wsUrl = ExtractJsonValue(responseText, "wsUrl");

            if (string.IsNullOrEmpty(wsUrl))
                throw new Exception("Failed to start profile");

            return wsUrl;
        }

        /// <summary>
        /// Stop browser
        /// </summary>
        public async Task StopProfileAsync(string profileId)
        {
            await _httpClient.DeleteAsync(BaseUrl + "/browser/" + profileId + "/web");
        }

        /// <summary>
        /// Delete profile
        /// </summary>
        public async Task DeleteProfileAsync(string profileId)
        {
            await _httpClient.DeleteAsync(BaseUrl + "/browser/" + profileId);
        }

        /// <summary>
        /// Simple JSON value extractor (without Newtonsoft.Json dependency)
        /// </summary>
        private string ExtractJsonValue(string json, string key)
        {
            var searchKey = "\"" + key + "\":\"";
            var startIndex = json.IndexOf(searchKey);
            if (startIndex == -1) return null;

            startIndex += searchKey.Length;
            var endIndex = json.IndexOf("\"", startIndex);
            if (endIndex == -1) return null;

            return json.Substring(startIndex, endIndex - startIndex);
        }
    }
}
