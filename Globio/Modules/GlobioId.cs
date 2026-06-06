using System.Threading.Tasks;
using System.Net.Http;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace Globio.Modules {
    public class GlobioId : BaseModule {
        public GlobioId(HttpClient http) : base(http) {}

        private async Task<GlobioResult<T>> PostAsync<T>(string endpoint, object payload = null) {
            var content = payload != null 
                ? new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json")
                : new StringContent("{}", Encoding.UTF8, "application/json");
                
            var response = await Http.PostAsync(endpoint, content);
            var responseString = await response.Content.ReadAsStringAsync();
            
            if (!response.IsSuccessStatusCode) {
                return new GlobioResult<T> { Error = new GlobioException("Request failed", response.StatusCode.ToString()) };
            }
            return new GlobioResult<T> { Data = JsonConvert.DeserializeObject<T>(responseString) };
        }

        private async Task<GlobioResult<T>> GetAsync<T>(string endpoint) {
            var response = await Http.GetAsync(endpoint);
            var responseString = await response.Content.ReadAsStringAsync();
            
            if (!response.IsSuccessStatusCode) {
                return new GlobioResult<T> { Error = new GlobioException("Request failed", response.StatusCode.ToString()) };
            }
            return new GlobioResult<T> { Data = JsonConvert.DeserializeObject<T>(responseString) };
        }

        private async Task<GlobioResult<T>> PatchAsync<T>(string endpoint, object payload) {
            var content = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");
            var request = new HttpRequestMessage(new HttpMethod("PATCH"), endpoint) { Content = content };
            var response = await Http.SendAsync(request);
            var responseString = await response.Content.ReadAsStringAsync();
            
            if (!response.IsSuccessStatusCode) {
                return new GlobioResult<T> { Error = new GlobioException("Request failed", response.StatusCode.ToString()) };
            }
            return new GlobioResult<T> { Data = JsonConvert.DeserializeObject<T>(responseString) };
        }

        public async Task<GlobioResult<Dictionary<string, object>>> SignUpAsync(string email, string password) {
            return await PostAsync<Dictionary<string, object>>("id/auth/signup", new { email, password });
        }
        public async Task<GlobioResult<Dictionary<string, object>>> SignInAsync(string email, string password) {
            return await PostAsync<Dictionary<string, object>>("id/auth/signin", new { email, password });
        }
        public async Task<GlobioResult<Dictionary<string, object>>> SignInAnonymouslyAsync() {
            return await PostAsync<Dictionary<string, object>>("id/auth/anonymous");
        }
        public async Task<GlobioResult<string>> SignInWithOAuthAsync(string provider, string redirectUri) {
            var res = await PostAsync<Dictionary<string, string>>($"id/auth/oauth/{provider}/url", new { redirect_uri = redirectUri });
            if (res.Error != null) return new GlobioResult<string> { Error = res.Error };
            res.Data.TryGetValue("url", out var url);
            return new GlobioResult<string> { Data = url };
        }
        public async Task<GlobioResult<Dictionary<string, object>>> HandleOAuthCallbackAsync(string provider, string code) {
            return await PostAsync<Dictionary<string, object>>($"id/auth/oauth/{provider}/callback", new { code });
        }
        public async Task<GlobioResult<Dictionary<string, object>>> SignInWithTelegramAsync(string initData) {
            return await PostAsync<Dictionary<string, object>>("id/auth/telegram", new { init_data = initData });
        }
        public async Task<GlobioResult<Dictionary<string, object>>> SignInWithWhatsAppAsync(string token) {
            return await PostAsync<Dictionary<string, object>>("id/auth/whatsapp", new { token });
        }
        public async Task<GlobioResult<Dictionary<string, object>>> SignInWithSmsAsync(string phoneNumber, string code) {
            return await PostAsync<Dictionary<string, object>>("id/auth/sms/verify", new { phone_number = phoneNumber, code });
        }
        public async Task<GlobioResult<bool>> SendSmsCodeAsync(string phoneNumber) {
            return await PostAsync<bool>("id/auth/sms/send", new { phone_number = phoneNumber });
        }
        public async Task<GlobioResult<bool>> VerifySmsCodeAsync(string phoneNumber, string code) {
            return await PostAsync<bool>("id/auth/sms/verify", new { phone_number = phoneNumber, code });
        }
        public async Task<GlobioResult<bool>> SendWhatsAppCodeAsync(string phoneNumber) {
            return await PostAsync<bool>("id/auth/whatsapp/send", new { phone_number = phoneNumber });
        }
        public async Task<GlobioResult<bool>> VerifyWhatsAppCodeAsync(string phoneNumber, string code) {
            return await PostAsync<bool>("id/auth/whatsapp/verify", new { phone_number = phoneNumber, code });
        }
        public async Task<GlobioResult<bool>> SendEmailVerificationAsync(string email) {
            return await PostAsync<bool>("id/auth/email/send", new { email });
        }
        public async Task<GlobioResult<bool>> VerifyEmailAsync(string token) {
            return await PostAsync<bool>("id/auth/email/verify", new { token });
        }
        public async Task<GlobioResult<bool>> RequestPasswordResetAsync(string email) {
            return await PostAsync<bool>("id/auth/password/reset", new { email });
        }
        public async Task<GlobioResult<bool>> ConfirmPasswordResetAsync(string token, string newPassword) {
            return await PostAsync<bool>("id/auth/password/confirm", new { token, new_password = newPassword });
        }
        public async Task<GlobioResult<bool>> SignOutAsync() {
            return await PostAsync<bool>("id/auth/signout");
        }
        public async Task<GlobioResult<Dictionary<string, object>>> GetUserAsync() {
            return await GetAsync<Dictionary<string, object>>("id/auth/me");
        }
        public async Task<GlobioResult<Dictionary<string, object>>> UpdateProfileAsync(Dictionary<string, object> data) {
            return await PatchAsync<Dictionary<string, object>>("id/auth/me", data);
        }
        public async Task<GlobioResult<bool>> ValidateTokenAsync(string token) {
            return await PostAsync<bool>("id/auth/validate", new { token });
        }
        public async Task<GlobioResult<Dictionary<string, object>>> RefreshTokenAsync(string refreshToken) {
            return await PostAsync<Dictionary<string, object>>("id/auth/refresh", new { refresh_token = refreshToken });
        }
        public async Task<GlobioResult<Dictionary<string, object>>> GetSessionAsync() {
            return await GetAsync<Dictionary<string, object>>("id/auth/session");
        }
        public bool IsSignedIn() { return false; }
    }
}
