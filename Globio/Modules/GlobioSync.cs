using System;
using System.Threading.Tasks;
using System.Net.Http;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace Globio.Modules {
    public class GlobioSync : BaseModule {
        public GlobioSync(HttpClient http) : base(http) {}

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

        public async Task<GlobioResult<bool>> ConnectAsync(string roomId) {
            var res = await SendRequestAsync<object>(HttpMethod.Post, $"sync/rooms/{Uri.EscapeDataString(roomId)}/connect");
            if (res.Error != null) return new GlobioResult<bool> { Error = res.Error };
            return new GlobioResult<bool> { Data = true };
        }

        public async Task<GlobioResult<bool>> DisconnectAsync() {
            var res = await SendRequestAsync<object>(HttpMethod.Post, "sync/disconnect");
            if (res.Error != null) return new GlobioResult<bool> { Error = res.Error };
            return new GlobioResult<bool> { Data = true };
        }

        public async Task<GlobioResult<bool>> SendAsync(string eventName, object data) {
            var res = await SendRequestAsync<object>(HttpMethod.Post, "sync/send", new { event_name = eventName, data });
            if (res.Error != null) return new GlobioResult<bool> { Error = res.Error };
            return new GlobioResult<bool> { Data = true };
        }

        public void On(string eventName, System.Action<object> callback) { }
        public void Off(string eventName) { }

        public async Task<GlobioResult<Dictionary<string, object>>> GetRoomStateAsync() {
            return await SendRequestAsync<Dictionary<string, object>>(HttpMethod.Get, "sync/room/state");
        }

        public async Task<GlobioResult<List<string>>> GetConnectedClientsAsync() {
            return await SendRequestAsync<List<string>>(HttpMethod.Get, "sync/room/clients");
        }
    }
}
