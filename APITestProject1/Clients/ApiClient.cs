using APITestProject1.Support;
using Microsoft.Playwright;
using System;
using System.Text.Json;
using System.Threading.Tasks;

namespace APITestProject1.Clients
{
    // The only class that talks to Playwright's APIRequestContext. Everything else goes through it.

    public class ApiClient
    {
        private readonly IAPIRequestContext _request;

       // public ApiClient(IAPIRequestContext request) => _request = request;
        public ApiClient(IAPIRequestContext request)
        {
            _request = request;
        }

        public async Task<ApiResponse> GetAsync(string url, string? bearerToken = null) =>
            await ApiResponse.FromAsync(await _request.GetAsync(url, BuildOptions(bearerToken)));

        public async Task<ApiResponse> PostAsync(string url, object body) =>
            await ApiResponse.FromAsync(await _request.PostAsync(url, BuildOptions(body: body)));

        public async Task<ApiResponse> PutAsync(string url, object body) =>
            await ApiResponse.FromAsync(await _request.PutAsync(url, BuildOptions(body: body)));

        public async Task<ApiResponse> DeleteAsync(string url) =>
            await ApiResponse.FromAsync(await _request.DeleteAsync(url, BuildOptions()));

        private static APIRequestContextOptions BuildOptions(string? bearerToken = null, object? body = null)
        {
            var headers = new Dictionary<string, string>();
            if (bearerToken is not null)
                headers["Authorization"] = $"Bearer {bearerToken}";

            var options = new APIRequestContextOptions { Headers = headers };

            if (body is not null)
            {
                headers["Content-Type"] = "application/json";
                options.DataString = JsonSerializer.Serialize(body, Json.Options);
            }
            return options;
        }


    }
}
