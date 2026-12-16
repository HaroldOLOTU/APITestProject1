using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace APITestProject1.Support
{
    // One set of JSON rules used for every request and response.
    public static class Json
    {
        public static readonly JsonSerializerOptions Options = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,          // FirstName -> firstName when sending
            PropertyNameCaseInsensitive = true,                         // firstName -> FirstName when reading
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            NumberHandling = JsonNumberHandling.AllowReadingFromString  // DummyJSON sometimes returns ids as "2"
        };
    }

}
