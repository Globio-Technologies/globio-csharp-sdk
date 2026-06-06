using System;
using System.Threading.Tasks;
using System.Net.Http;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace Globio.Modules {
    public class GlobioCode : BaseModule {
        public GlobioCode(HttpClient http) : base(http) {}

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

        public async Task<GlobioResult<Dictionary<string, object>>> InvokeAsync(string functionName, Dictionary<string, object> payload) {
            return await SendRequestAsync<Dictionary<string, object>>(HttpMethod.Post, $"code/invoke/{Uri.EscapeDataString(functionName)}", payload);
        }

        public async Task<GlobioResult<List<Dictionary<string, object>>>> ListFunctionsAsync() {
            return await SendRequestAsync<List<Dictionary<string, object>>>(HttpMethod.Get, "code/functions");
        }

        public async Task<GlobioResult<bool>> DeployFunctionAsync(string functionName, string code) {
            var res = await SendRequestAsync<object>(HttpMethod.Post, $"code/functions/{Uri.EscapeDataString(functionName)}/deploy", new { code });
            if (res.Error != null) return new GlobioResult<bool> { Error = res.Error };
            return new GlobioResult<bool> { Data = true };
        }

        public async Task<GlobioResult<bool>> DeleteFunctionAsync(string functionName) {
            var res = await SendRequestAsync<object>(HttpMethod.Delete, $"code/functions/{Uri.EscapeDataString(functionName)}");
            if (res.Error != null) return new GlobioResult<bool> { Error = res.Error };
            return new GlobioResult<bool> { Data = true };
        }

        public async Task<GlobioResult<List<string>>> GetLogsAsync(string functionName) {
            return await SendRequestAsync<List<string>>(HttpMethod.Get, $"code/functions/{Uri.EscapeDataString(functionName)}/logs");
        }
    }
}
