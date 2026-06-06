using System;
using System.Threading.Tasks;
using System.Net.Http;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace Globio.Modules {
    public class GlobioSignal : BaseModule {
        public GlobioSignal(HttpClient http) : base(http) {}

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

        public async Task<GlobioResult<bool>> SubscribeAsync(string channel) {
            var res = await SendRequestAsync<object>(HttpMethod.Post, $"signal/channels/{Uri.EscapeDataString(channel)}/subscribe");
            if (res.Error != null) return new GlobioResult<bool> { Error = res.Error };
            return new GlobioResult<bool> { Data = true };
        }

        public async Task<GlobioResult<bool>> UnsubscribeAsync(string channel) {
            var res = await SendRequestAsync<object>(HttpMethod.Post, $"signal/channels/{Uri.EscapeDataString(channel)}/unsubscribe");
            if (res.Error != null) return new GlobioResult<bool> { Error = res.Error };
            return new GlobioResult<bool> { Data = true };
        }

        public async Task<GlobioResult<bool>> PublishAsync(string channel, object message) {
            var res = await SendRequestAsync<object>(HttpMethod.Post, $"signal/channels/{Uri.EscapeDataString(channel)}/publish", new { message });
            if (res.Error != null) return new GlobioResult<bool> { Error = res.Error };
            return new GlobioResult<bool> { Data = true };
        }

        public void OnMessage(string channel, System.Action<object> callback) { }

        public async Task<GlobioResult<List<object>>> GetHistoryAsync(string channel) {
            return await SendRequestAsync<List<object>>(HttpMethod.Get, $"signal/channels/{Uri.EscapeDataString(channel)}/history");
        }
    }
}
