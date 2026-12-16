using APITestProject1.Support;
using Microsoft.Playwright;
using System;
using System.Text.Json;
using System.Threading.Tasks;

namespace APITestProject1.Clients
{
    // A simple copy of a response (status + body text) that is safe to read many times.
    public class ApiResponse
    {
        public int Status { get; }
        public string Body { get; }

        public ApiResponse(int status, string body)
        {
            Status = status;
            Body = body;
        }

        public static async Task<ApiResponse> FromAsync(IAPIResponse response) =>
            new(response.Status, await response.TextAsync());

        /// <summary>Turns the JSON body into a C# object.</summary>
        public T Read<T>() =>
            JsonSerializer.Deserialize<T>(Body, Json.Options)
            ?? throw new InvalidOperationException($"Could not read the response as {typeof(T).Name}. Body: {Body}");
    }

}
