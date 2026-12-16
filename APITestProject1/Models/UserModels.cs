using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace APITestProject1.Models
{
    public class User
    {
        public int? Id { get; set; }            // nullable so it is NOT sent when we create a user
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public int Age { get; set; }
        public string Gender { get; set; } = "";
        public Hair? Hair { get; set; }
        public Address? Address { get; set; }
    }

    public class Hair
    {
        public string Color { get; set; } = "";
        public string Type { get; set; } = "";
    }

    public class Address
    {
        [JsonPropertyName("address")]           // the JSON field is called "address" (street line)
        public string Street { get; set; } = "";
        public string City { get; set; } = "";
        public string State { get; set; } = "";
        public string StateCode { get; set; } = "";
        public string PostalCode { get; set; } = "";
        public Coordinates? Coordinates { get; set; }
        public string Country { get; set; } = "";
    }

    public class Coordinates
    {
        public double Lat { get; set; }
        public double Lng { get; set; }
    }

    public class UsersResponse
    {
        public List<User> Users { get; set; } = new();
        public int Total { get; set; }
        public int Skip { get; set; }
        public int Limit { get; set; }
    }

}
