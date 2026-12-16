using APITestProject1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APITestProject1.Clients
{
    // Endpoints under /carts
    public class CartsApi
    {
        private readonly ApiClient _client;
        public CartsApi(ApiClient client) => _client = client;

        // POST /carts/add
        public Task<ApiResponse> AddAsync(int userId, IEnumerable<CartItem> items) =>
            _client.PostAsync("carts/add", new { UserId = userId, Products = items });

        // DELETE /carts/{id}
        public Task<ApiResponse> DeleteAsync(int id) =>
            _client.DeleteAsync($"carts/{id}");
    }

}
