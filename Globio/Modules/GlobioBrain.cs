using System;
using System.Threading.Tasks;
using System.Net.Http;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace Globio.Modules {
    public class GlobioBrain : BaseModule {
        public GlobioBrain(HttpClient http) : base(http) {}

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

        public async Task<GlobioResult<Dictionary<string, object>>> ChatAsync(string agentId, string message) {
            return await SendRequestAsync<Dictionary<string, object>>(HttpMethod.Post, $"brain/agents/{agentId}/chat", new { message });
        }

        public async Task<GlobioResult<Dictionary<string, object>>> ModerateAsync(string content, string contentType) {
            return await SendRequestAsync<Dictionary<string, object>>(HttpMethod.Post, "brain/moderate", new { content, type = contentType });
        }

        public async Task<GlobioResult<List<Dictionary<string, object>>>> GetHistoryAsync(string agentId) {
            return await SendRequestAsync<List<Dictionary<string, object>>>(HttpMethod.Get, $"brain/agents/{agentId}/history");
        }

        public async Task<GlobioResult<bool>> ClearHistoryAsync(string agentId) {
            var res = await SendRequestAsync<object>(HttpMethod.Delete, $"brain/agents/{agentId}/history");
            if (res.Error != null) return new GlobioResult<bool> { Error = res.Error };
            return new GlobioResult<bool> { Data = true };
        }

        public async Task<GlobioResult<bool>> TrainAgentAsync(string agentId, string trainingData) {
            var res = await SendRequestAsync<object>(HttpMethod.Post, $"brain/agents/{agentId}/train", new { data = trainingData });
            if (res.Error != null) return new GlobioResult<bool> { Error = res.Error };
            return new GlobioResult<bool> { Data = true };
        }

        public async Task<GlobioResult<Dictionary<string, object>>> GetAgentStatusAsync(string agentId) {
            return await SendRequestAsync<Dictionary<string, object>>(HttpMethod.Get, $"brain/agents/{agentId}/status");
        }
    }
}
