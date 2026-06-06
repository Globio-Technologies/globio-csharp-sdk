using System;
using System.Threading.Tasks;
using System.Net.Http;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace Globio.Modules {
    public class GlobioVault : BaseModule {
        public GlobioVault(HttpClient http) : base(http) {}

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

        public async Task<GlobioResult<bool>> CreateFolderAsync(string path) {
            var res = await SendRequestAsync<Dictionary<string, object>>(HttpMethod.Post, "vault/folders", new { path });
            if (res.Error != null) return new GlobioResult<bool> { Error = res.Error };
            return new GlobioResult<bool> { Data = true };
        }

        public async Task<GlobioResult<List<Dictionary<string, object>>>> ListFoldersAsync(string path) {
            var url = $"vault/folders?path={Uri.EscapeDataString(path)}";
            return await SendRequestAsync<List<Dictionary<string, object>>>(HttpMethod.Get, url);
        }

        public async Task<GlobioResult<bool>> DeleteFolderAsync(string path) {
            var res = await SendRequestAsync<object>(HttpMethod.Delete, "vault/folders", new { path });
            if (res.Error != null) return new GlobioResult<bool> { Error = res.Error };
            return new GlobioResult<bool> { Data = true };
        }

        public async Task<GlobioResult<Dictionary<string, object>>> UploadFileAsync(string path, byte[] fileData) {
            var data = Convert.ToBase64String(fileData);
            return await SendRequestAsync<Dictionary<string, object>>(HttpMethod.Post, "vault/files/upload", new { path, data });
        }

        public async Task<GlobioResult<Dictionary<string, object>>> InitMultipartUploadAsync(string path) {
            return await SendRequestAsync<Dictionary<string, object>>(HttpMethod.Post, "vault/files/multipart/init", new { path });
        }

        public async Task<GlobioResult<Dictionary<string, object>>> CompleteMultipartUploadAsync(string uploadId, List<Dictionary<string, object>> parts) {
            return await SendRequestAsync<Dictionary<string, object>>(HttpMethod.Post, "vault/files/multipart/complete", new { upload_id = uploadId, parts });
        }

        public async Task<GlobioResult<Dictionary<string, object>>> GetFileAsync(string path) {
            var url = $"vault/files/metadata?path={Uri.EscapeDataString(path)}";
            return await SendRequestAsync<Dictionary<string, object>>(HttpMethod.Get, url);
        }

        public async Task<GlobioResult<string>> GetDownloadUrlAsync(string path) {
            var url = $"vault/files/download-url?path={Uri.EscapeDataString(path)}";
            var res = await SendRequestAsync<Dictionary<string, string>>(HttpMethod.Get, url);
            if (res.Error != null) return new GlobioResult<string> { Error = res.Error };
            
            res.Data.TryGetValue("url", out var downloadUrl);
            return new GlobioResult<string> { Data = downloadUrl };
        }

        public async Task<GlobioResult<List<Dictionary<string, object>>>> ListFilesAsync(string path) {
            var url = $"vault/files?path={Uri.EscapeDataString(path)}";
            return await SendRequestAsync<List<Dictionary<string, object>>>(HttpMethod.Get, url);
        }

        public async Task<GlobioResult<bool>> UpdateFileAccessAsync(string path, bool isPublic) {
            var res = await SendRequestAsync<Dictionary<string, object>>(new HttpMethod("PATCH"), "vault/files/access", new { path, is_public = isPublic });
            if (res.Error != null) return new GlobioResult<bool> { Error = res.Error };
            return new GlobioResult<bool> { Data = true };
        }

        public async Task<GlobioResult<bool>> DeleteFileAsync(string path) {
            var res = await SendRequestAsync<object>(HttpMethod.Delete, "vault/files", new { path });
            if (res.Error != null) return new GlobioResult<bool> { Error = res.Error };
            return new GlobioResult<bool> { Data = true };
        }
    }
}
