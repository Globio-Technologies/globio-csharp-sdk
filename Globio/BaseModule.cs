using System.Net.Http;
namespace Globio {
    public abstract class BaseModule {
        protected readonly HttpClient Http;
        protected BaseModule(HttpClient http) { Http = http; }
    }
}
