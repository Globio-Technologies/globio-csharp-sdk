using System;
using System.Threading.Tasks;
using System.Net.Http;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace Globio.Modules {
    public class GlobioPulse : BaseModule {
        public GlobioPulse(HttpClient http) : base(http) {}

        private async Task<GlobioResult<T>> SendRequestAsync<T>(HttpMethod method, string endpoint, object payload = null) {
            var request = new HttpRequestMessage(method, endpoint);
            if (payload != null) {
                request.Content = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");
            }
            
            var response = await Http.SendAsync(request);
            var responseString = await response.Content.ReadAsStringAsync();
            
            if (!response.IsSuccessStatusCode) {
                return new GlobioResult<T> { Error = new GlobioException("Request failed", response.StatusCode.ToString()) };
            }
            return new GlobioResult<T> { Data = JsonConvert.DeserializeObject<T>(responseString) };
        }

        public async Task<GlobioResult<Dictionary<string, object>>> GetAllAsync(string environment) {
            return await SendRequestAsync<Dictionary<string, object>>(HttpMethod.Get, $"pulse/all?env={Uri.EscapeDataString(environment)}");
        }

        public async Task<GlobioResult<object>> GetConfigAsync(string key) {
            return await SendRequestAsync<object>(HttpMethod.Get, $"pulse/config/{Uri.EscapeDataString(key)}");
        }

        public async Task<GlobioResult<bool>> EvaluateFlagAsync(string key) {
            var res = await SendRequestAsync<Dictionary<string, bool>>(HttpMethod.Get, $"pulse/flag/{Uri.EscapeDataString(key)}");
            if (res.Error != null) return new GlobioResult<bool> { Error = res.Error };
            res.Data.TryGetValue("value", out var flagValue);
            return new GlobioResult<bool> { Data = flagValue };
        }

        public async Task<GlobioResult<bool>> OverrideFlagAsync(string key, bool value) {
            var res = await SendRequestAsync<object>(HttpMethod.Post, $"pulse/flag/{Uri.EscapeDataString(key)}/override", new { value });
            if (res.Error != null) return new GlobioResult<bool> { Error = res.Error };
            return new GlobioResult<bool> { Data = true };
        }

        public async Task<GlobioResult<bool>> ClearOverrideAsync(string key) {
            var res = await SendRequestAsync<object>(HttpMethod.Delete, $"pulse/flag/{Uri.EscapeDataString(key)}/override");
            if (res.Error != null) return new GlobioResult<bool> { Error = res.Error };
            return new GlobioResult<bool> { Data = true };
        }

        public async Task<GlobioResult<bool>> SyncAsync() {
            var res = await SendRequestAsync<object>(HttpMethod.Post, "pulse/sync");
            if (res.Error != null) return new GlobioResult<bool> { Error = res.Error };
            return new GlobioResult<bool> { Data = true };
        }

        public void AddListener(string key, System.Action<object> callback) { }
        public void RemoveListener(string key) { }
    }
}
