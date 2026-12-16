using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using APITestProject1.Models;
using System.Threading.Tasks;

namespace APITestProject1.Models
{
    public class LoginResponse
    {
        public int Id { get; set; }
        public string Username { get; set; } = "";
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string AccessToken { get; set; } = "";
        public string RefreshToken { get; set; } = "";
    }
}
