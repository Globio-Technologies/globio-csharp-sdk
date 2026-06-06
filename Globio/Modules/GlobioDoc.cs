using System.Threading.Tasks;
using System.Net.Http;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace Globio.Modules {
    public class GlobioDoc : BaseModule {
        public GlobioDoc(HttpClient http) : base(http) {}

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

        public async Task<GlobioResult<bool>> SetAsync(string collection, string id, Dictionary<string, object> data) {
            var res = await SendRequestAsync<Dictionary<string, object>>(HttpMethod.Put, $"doc/collections/{collection}/documents/{id}", data);
            if (res.Error != null) return new GlobioResult<bool> { Error = res.Error };
            return new GlobioResult<bool> { Data = true };
        }

        public async Task<GlobioResult<Dictionary<string, object>>> GetAsync(string collection, string id) {
            return await SendRequestAsync<Dictionary<string, object>>(HttpMethod.Get, $"doc/collections/{collection}/documents/{id}");
        }

        public async Task<GlobioResult<string>> AddAsync(string collection, Dictionary<string, object> data) {
            var res = await SendRequestAsync<Dictionary<string, object>>(HttpMethod.Post, $"doc/collections/{collection}/documents", data);
            if (res.Error != null) return new GlobioResult<string> { Error = res.Error };
            
            string newId = null;
            if (res.Data != null && res.Data.TryGetValue("id", out var idObj) && idObj != null) {
                newId = idObj.ToString();
            }
            return new GlobioResult<string> { Data = newId };
        }

        public async Task<GlobioResult<List<Dictionary<string, object>>>> QueryAsync(string collection, Dictionary<string, object> queryParams) {
            var res = await SendRequestAsync<Dictionary<string, object>>(HttpMethod.Post, $"doc/collections/{collection}/query", queryParams);
            if (res.Error != null) return new GlobioResult<List<Dictionary<string, object>>> { Error = res.Error };
            
            if (res.Data != null && res.Data.TryGetValue("documents", out var docsObj) && docsObj is Newtonsoft.Json.Linq.JArray arr) {
                return new GlobioResult<List<Dictionary<string, object>>> { Data = arr.ToObject<List<Dictionary<string, object>>>() };
            }
            return new GlobioResult<List<Dictionary<string, object>>> { Data = new List<Dictionary<string, object>>() };
        }

        public async Task<GlobioResult<bool>> DeleteAsync(string collection, string id) {
            var res = await SendRequestAsync<object>(HttpMethod.Delete, $"doc/collections/{collection}/documents/{id}");
            if (res.Error != null) return new GlobioResult<bool> { Error = res.Error };
            return new GlobioResult<bool> { Data = true };
        }

        public async Task<GlobioResult<bool>> UpdateAsync(string collection, string id, Dictionary<string, object> data) {
            var res = await SendRequestAsync<object>(new HttpMethod("PATCH"), $"doc/collections/{collection}/documents/{id}", data);
            if (res.Error != null) return new GlobioResult<bool> { Error = res.Error };
            return new GlobioResult<bool> { Data = true };
        }

        public async Task<GlobioResult<List<string>>> ListCollectionsAsync() {
            var res = await SendRequestAsync<Dictionary<string, object>>(HttpMethod.Get, "doc/collections");
            if (res.Error != null) return new GlobioResult<List<string>> { Error = res.Error };
            
            if (res.Data != null && res.Data.TryGetValue("collections", out var collsObj) && collsObj is Newtonsoft.Json.Linq.JArray arr) {
                return new GlobioResult<List<string>> { Data = arr.ToObject<List<string>>() };
            }
            return new GlobioResult<List<string>> { Data = new List<string>() };
        }

        public void Listen(string collection, string id, System.Action<Dictionary<string, object>> callback) { 
            // Stub for real-time listener
        }
        public void StopListen(string collection, string id) { 
            // Stub for stopping real-time listener
        }

        public async Task<GlobioResult<bool>> ClearAsync(string collection) {
            var res = await SendRequestAsync<object>(HttpMethod.Delete, $"doc/collections/{collection}");
            if (res.Error != null) return new GlobioResult<bool> { Error = res.Error };
            return new GlobioResult<bool> { Data = true };
        }
    }
}
