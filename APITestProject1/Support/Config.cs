using System;

namespace APITestProject1.Support
{
    public static class Config
    {
        // Central place for settings. Override the base URL with the API_BASE_URL environment variable.

        public static string BaseUrl =>
            Environment.GetEnvironmentVariable("API_BASE_URL") ?? "https://dummyjson.com";


    }
}