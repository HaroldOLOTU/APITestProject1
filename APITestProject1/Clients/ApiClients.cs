using Microsoft.Playwright;


namespace APITestProject1.Clients
{
    // One object that gives the steps access to every resource: Api.Auth, Api.Users, Api.Products, Api.Carts.
    public class ApiClients
    {
        public AuthenticationApi Auth { get; }
        public UsersApi Users { get; }
        public ProductsApi Products { get; }
        public CartsApi Carts { get; }

        public ApiClients(IAPIRequestContext request)
        {
            var client = new ApiClient(request);
            Auth = new AuthenticationApi(client);
            Users = new UsersApi(client);
            Products = new ProductsApi(client);
            Carts = new CartsApi(client);
        }
    }
}
