using System;
using System.Threading.Tasks;
using System.Net.Http;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace Globio.Modules {
    public class GlobioScope : BaseModule {
        public GlobioScope(HttpClient http) : base(http) {}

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

        public async Task<GlobioResult<bool>> TrackAsync(string eventName, Dictionary<string, object> properties) {
            var res = await SendRequestAsync<object>(HttpMethod.Post, "scope/track", new { event_name = eventName, properties });
            if (res.Error != null) return new GlobioResult<bool> { Error = res.Error };
            return new GlobioResult<bool> { Data = true };
        }

        public async Task<GlobioResult<bool>> FlushAsync() {
            var res = await SendRequestAsync<object>(HttpMethod.Post, "scope/flush");
            if (res.Error != null) return new GlobioResult<bool> { Error = res.Error };
            return new GlobioResult<bool> { Data = true };
        }

        public async Task<GlobioResult<bool>> SetUserPropertiesAsync(Dictionary<string, object> properties) {
            var res = await SendRequestAsync<object>(HttpMethod.Post, "scope/user/properties", properties);
            if (res.Error != null) return new GlobioResult<bool> { Error = res.Error };
            return new GlobioResult<bool> { Data = true };
        }

        public async Task<GlobioResult<Dictionary<string, object>>> GetFunnelDataAsync(string funnelId) {
            return await SendRequestAsync<Dictionary<string, object>>(HttpMethod.Get, $"scope/funnels/{Uri.EscapeDataString(funnelId)}");
        }

        public async Task<GlobioResult<string>> CreateFunnelAsync(Dictionary<string, object> config) {
            var res = await SendRequestAsync<Dictionary<string, string>>(HttpMethod.Post, "scope/funnels", config);
            if (res.Error != null) return new GlobioResult<string> { Error = res.Error };
            res.Data.TryGetValue("id", out var id);
            return new GlobioResult<string> { Data = id };
        }

        public async Task<GlobioResult<bool>> DeleteFunnelAsync(string funnelId) {
            var res = await SendRequestAsync<object>(HttpMethod.Delete, $"scope/funnels/{Uri.EscapeDataString(funnelId)}");
            if (res.Error != null) return new GlobioResult<bool> { Error = res.Error };
            return new GlobioResult<bool> { Data = true };
        }

        public async Task<GlobioResult<List<Dictionary<string, object>>>> ListDashboardsAsync() {
            return await SendRequestAsync<List<Dictionary<string, object>>>(HttpMethod.Get, "scope/dashboards");
        }

        public async Task<GlobioResult<string>> CreateDashboardAsync(string name) {
            var res = await SendRequestAsync<Dictionary<string, string>>(HttpMethod.Post, "scope/dashboards", new { name });
            if (res.Error != null) return new GlobioResult<string> { Error = res.Error };
            res.Data.TryGetValue("id", out var id);
            return new GlobioResult<string> { Data = id };
        }

        public async Task<GlobioResult<bool>> UpdateDashboardWidgetsAsync(string dashboardId, List<Dictionary<string, object>> widgets) {
            var res = await SendRequestAsync<object>(new HttpMethod("PATCH"), $"scope/dashboards/{Uri.EscapeDataString(dashboardId)}/widgets", widgets);
            if (res.Error != null) return new GlobioResult<bool> { Error = res.Error };
            return new GlobioResult<bool> { Data = true };
        }
    }
}
