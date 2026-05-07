using System.Net.Http.Headers;
using System.Text;
using Newtonsoft.Json;

namespace StockMateUI.Services
{
    public class ApiClient
    {
        private static readonly HttpClient _http = new() { BaseAddress = new Uri("http://localhost:5000/api/") };
        private static string? _token;

        public static void SetToken(string token)
        {
            _token = token;
            _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        public static void ClearToken()
        {
            _token = null;
            _http.DefaultRequestHeaders.Authorization = null;
        }

        public static bool IsAuthenticated => !string.IsNullOrEmpty(_token);

        // ── GET ─────────────────────────────────────────────────────────────
        public static async Task<T?> GetAsync<T>(string endpoint)
        {
            try
            {
                var response = await _http.GetAsync(endpoint);
                response.EnsureSuccessStatusCode();
                var json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<T>(json);
            }
            catch (HttpRequestException ex)
            {
                throw new Exception($"API Error: {ex.Message}");
            }
        }

        // ── POST ────────────────────────────────────────────────────────────
        public static async Task<T?> PostAsync<T>(string endpoint, object body)
        {
            var content = new StringContent(JsonConvert.SerializeObject(body), Encoding.UTF8, "application/json");
            var response = await _http.PostAsync(endpoint, content);
            var json = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode)
            {
                dynamic? err = JsonConvert.DeserializeObject(json);
                throw new Exception(err?.message?.ToString() ?? response.ReasonPhrase);
            }
            return JsonConvert.DeserializeObject<T>(json);
        }

        // ── PUT ─────────────────────────────────────────────────────────────
        public static async Task<T?> PutAsync<T>(string endpoint, object body)
        {
            var content = new StringContent(JsonConvert.SerializeObject(body), Encoding.UTF8, "application/json");
            var response = await _http.PutAsync(endpoint, content);
            var json = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode)
            {
                dynamic? err = JsonConvert.DeserializeObject(json);
                throw new Exception(err?.message?.ToString() ?? response.ReasonPhrase);
            }
            return JsonConvert.DeserializeObject<T>(json);
        }

        // ── DELETE ──────────────────────────────────────────────────────────
        public static async Task DeleteAsync(string endpoint)
        {
            var response = await _http.DeleteAsync(endpoint);
            if (!response.IsSuccessStatusCode)
                throw new Exception($"Delete failed: {response.ReasonPhrase}");
        }
    }
}
