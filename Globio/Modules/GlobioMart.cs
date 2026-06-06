using System;
using System.Threading.Tasks;
using System.Net.Http;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace Globio.Modules {
    public class GlobioMart : BaseModule {
        public GlobioMart(HttpClient http) : base(http) {}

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

        public async Task<GlobioResult<List<Dictionary<string, object>>>> GetWalletAsync() {
            return await SendRequestAsync<List<Dictionary<string, object>>>(HttpMethod.Get, "mart/wallet");
        }

        public async Task<GlobioResult<bool>> PurchaseAsync(string sku, string currency) {
            var res = await SendRequestAsync<object>(HttpMethod.Post, "mart/purchase", new { sku, currency });
            if (res.Error != null) return new GlobioResult<bool> { Error = res.Error };
            return new GlobioResult<bool> { Data = true };
        }

        public async Task<GlobioResult<List<Dictionary<string, object>>>> GetInventoryAsync() {
            return await SendRequestAsync<List<Dictionary<string, object>>>(HttpMethod.Get, "mart/inventory");
        }

        public async Task<GlobioResult<bool>> ConsumeItemAsync(string itemId, int quantity) {
            var res = await SendRequestAsync<object>(HttpMethod.Post, $"mart/items/{Uri.EscapeDataString(itemId)}/consume", new { quantity });
            if (res.Error != null) return new GlobioResult<bool> { Error = res.Error };
            return new GlobioResult<bool> { Data = true };
        }

        public async Task<GlobioResult<bool>> GrantCurrencyAsync(string currency, int amount) {
            var res = await SendRequestAsync<object>(HttpMethod.Post, "mart/wallet/grant", new { currency, amount });
            if (res.Error != null) return new GlobioResult<bool> { Error = res.Error };
            return new GlobioResult<bool> { Data = true };
        }

        public async Task<GlobioResult<bool>> RevokeCurrencyAsync(string currency, int amount) {
            var res = await SendRequestAsync<object>(HttpMethod.Post, "mart/wallet/revoke", new { currency, amount });
            if (res.Error != null) return new GlobioResult<bool> { Error = res.Error };
            return new GlobioResult<bool> { Data = true };
        }

        public async Task<GlobioResult<List<Dictionary<string, object>>>> GetCatalogAsync() {
            return await SendRequestAsync<List<Dictionary<string, object>>>(HttpMethod.Get, "mart/catalog");
        }

        public async Task<GlobioResult<bool>> VerifyReceiptAsync(string platform, string receiptData) {
            var res = await SendRequestAsync<object>(HttpMethod.Post, "mart/receipt/verify", new { platform, receipt_data = receiptData });
            if (res.Error != null) return new GlobioResult<bool> { Error = res.Error };
            return new GlobioResult<bool> { Data = true };
        }
    }
}
