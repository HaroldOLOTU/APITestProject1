using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APITestProject1.Clients
{
    //  Endpoints under /auth
    public class AuthenticationApi
    {
        private readonly ApiClient _client;
        public AuthenticationApi(ApiClient client) => _client = client;

        // POST /autheticate/login
        public Task<ApiResponse> LoginAsync(string username, string password) =>
            _client.PostAsync("auth/login", new { Username = username, Password = password, ExpiresInMins = 30 });

        // GET /autheticate/me   (Authorization: Bearer <accessToken>)
        public Task<ApiResponse> GetCurrentUserAsync(string accessToken) =>
            _client.GetAsync("auth/me", accessToken);
    }
}
