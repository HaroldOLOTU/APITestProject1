using System;
using System.Threading.Tasks;
using User = APITestProject1.Models.User;
using APITestProject1.Models;
namespace APITestProject1.Clients
{
    //    Endpoints under /users
    public class UsersApi
    {
        private readonly ApiClient _client;
        public UsersApi(ApiClient client) => _client = client;

        // GET /users/filter?key=hair.color&value=Red   (key and value are case-sensitive)
        public Task<ApiResponse> FilterByHairColourAsync(string colour) =>
            _client.GetAsync($"users/filter?key=hair.color&value={Uri.EscapeDataString(colour)}");

        // GET /users?limit=0   (limit=0 means "return everything")
        public Task<ApiResponse> GetAllAsync() =>
            _client.GetAsync("users?limit=0&select=firstName,hair");

        // POST /users/add
        public  Task<ApiResponse> AddAsync(User user) =>
            _client.PostAsync("users/add", user);
    }

}
