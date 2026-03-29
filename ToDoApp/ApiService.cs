using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ToDoApp
{
    public class ApiService
    {
        // ── Singleton ──────────────────────────────────────────────────────────
        private static ApiService _instance;
        public static ApiService Instance => _instance ??= new ApiService();

        private readonly HttpClient _client;
        private const string BaseUrl = "https://todo-list.dcism.org";

        private ApiService()
        {
            _client = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
        }

        // ── Sign Up ────────────────────────────────────────────────────────────
        /// <summary>
        /// Returns (success, message).
        /// </summary>
        public async Task<(bool success, string message)> SignUpAsync(
            string firstName, string lastName, string email,
            string password, string confirmPassword)
        {
            try
            {
                var payload = new
                {
                    first_name       = firstName,
                    last_name        = lastName,
                    email            = email,
                    password         = password,
                    confirm_password = confirmPassword
                };

                string json    = JsonSerializer.Serialize(payload);
                var    content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response =
                    await _client.PostAsync($"{BaseUrl}/signup_action.php", content);

                string body = await response.Content.ReadAsStringAsync();

                using JsonDocument doc = JsonDocument.Parse(body);
                int    status  = doc.RootElement.GetProperty("status").GetInt32();
                string message = doc.RootElement.GetProperty("message").GetString();

                return (status == 200, message);
            }
            catch (Exception ex)
            {
                return (false, $"Network error: {ex.Message}");
            }
        }

        // ── Sign In ────────────────────────────────────────────────────────────
        /// <summary>
        /// Returns (user, message). user is null on failure.
        /// </summary>
        public async Task<(UserClass user, string message)> SignInAsync(
            string email, string password)
        {
            try
            {
                string url = $"{BaseUrl}/signin_action.php" +
                             $"?email={Uri.EscapeDataString(email)}" +
                             $"&password={Uri.EscapeDataString(password)}";

                HttpResponseMessage response = await _client.GetAsync(url);
                string body = await response.Content.ReadAsStringAsync();

                using JsonDocument doc = JsonDocument.Parse(body);
                int    status  = doc.RootElement.GetProperty("status").GetInt32();
                string message = doc.RootElement.GetProperty("message").GetString();

                if (status != 200)
                    return (null, message);

                JsonElement data = doc.RootElement.GetProperty("data");

                var user = new UserClass
                {
                    user_id       = data.GetProperty("id").GetInt32(),
                    first_name    = data.GetProperty("fname").GetString(),
                    last_name     = data.GetProperty("lname").GetString(),
                    email         = data.GetProperty("email").GetString(),
                    time_modified = data.GetProperty("timemodified").GetString()
                };

                return (user, message);
            }
            catch (Exception ex)
            {
                return (null, $"Network error: {ex.Message}");
            }
        }
    }
}
