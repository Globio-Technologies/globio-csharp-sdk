using System.Net.Http;
using Globio.Modules;

namespace Globio {
    public class GlobioClient {
        private readonly HttpClient _http;
        public GlobioId Id { get; }
        public GlobioDoc Doc { get; }
        public GlobioVault Vault { get; }
        public GlobioPulse Pulse { get; }
        public GlobioScope Scope { get; }
        public GlobioMart Mart { get; }
        public GlobioBrain Brain { get; }
        public GlobioCode Code { get; }
        public GlobioSync Sync { get; }
        public GlobioSignal Signal { get; }

        public GlobioClient(string apiKey, string baseUrl = "https://api.globio.stanlink.online/v1/") {
            _http = new HttpClient {
                BaseAddress = new System.Uri(baseUrl)
            };
            _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");
            
            Id = new GlobioId(_http);
            Doc = new GlobioDoc(_http);
            Vault = new GlobioVault(_http);
            Pulse = new GlobioPulse(_http);
            Scope = new GlobioScope(_http);
            Mart = new GlobioMart(_http);
            Brain = new GlobioBrain(_http);
            Code = new GlobioCode(_http);
            Sync = new GlobioSync(_http);
            Signal = new GlobioSignal(_http);
        }
    }
}
