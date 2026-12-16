using System;
using System.Threading.Tasks;

namespace APITestProject1.Clients
{
    //  Endpoints under /products
    public class ProductsApi
    {
        private readonly ApiClient _client;
        public ProductsApi(ApiClient client) => _client = client;

        // GET /products/search?q=iPhone 13 Pro
        public Task<ApiResponse> SearchAsync(string query) =>
            _client.GetAsync($"products/search?q={Uri.EscapeDataString(query)}");

        // GET /products?limit=1&skip=14&select=id,title,price   (pagination + only the fields we need)
        public Task<ApiResponse> GetPageAsync(int limit, int skip, string select) =>
            _client.GetAsync($"products?limit={limit}&skip={skip}&select={select}");

        // GET /products/{id}
        public Task<ApiResponse> GetByIdAsync(int id) =>
            _client.GetAsync($"products/{id}");

        // PUT /products/{id}
        public Task<ApiResponse> UpdateTitleAsync(int id, string title) =>
            _client.PutAsync($"products/{id}", new { Title = title });
    }

}
