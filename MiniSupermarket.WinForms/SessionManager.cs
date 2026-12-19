
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;

namespace MiniSupermarket.WinForms
{
    public static class SessionManager
    {
        public static string JwtToken { get; set; } = string.Empty;
        public static string CurrentUsername { get; set; } = string.Empty;
        public static string CurrentRole { get; set; } = string.Empty;
    }

    public static class ApiClientService
    {
        private static readonly HttpClient _client = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:7087/api/")
        };

        public static HttpClient Client
        {
            get
            {
                if (!string.IsNullOrEmpty(SessionManager.JwtToken))
                {
                    _client.DefaultRequestHeaders.Authorization =
                        new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
                }
                return _client;
            }
        }

        public static async Task<bool> LoginAsync(string username, string password)
        {
            var response = await _client.PostAsJsonAsync("auth/login", new
            {
                username,
                password
            });

            if (!response.IsSuccessStatusCode)
                return false;

            var json = await response.Content.ReadAsStringAsync();

            using (JsonDocument document = JsonDocument.Parse(json))
            {
                var root = document.RootElement;

                SessionManager.JwtToken =
                    root.GetProperty("token").GetString() ?? "";

                SessionManager.CurrentUsername = username;

                SessionManager.CurrentRole =
                    root.GetProperty("role").GetString() ?? "";

                return !string.IsNullOrEmpty(SessionManager.JwtToken);
            }
        }

        public static async Task<string> GetDataWithTokenAsync(string endpoint)
        {
            _client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);

            var response = await _client.GetAsync(endpoint);

            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                throw new Exception("401 - Bạn chưa đăng nhập hoặc Token đã hết hạn.");

            if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
                throw new Exception("403 - Bạn không có quyền truy cập chức năng này.");

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadAsStringAsync();
        }
    }
}

