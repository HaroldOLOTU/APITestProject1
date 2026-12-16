using APITestProject1.Clients;
using APITestProject1.Models;
using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.ApplicationInsights.MetricDimensionNames.TelemetryContext;
using User = APITestProject1.Models.User;

namespace APITestProject1.Support
{

    
    // Data shared between the steps of ONE scenario. Reqnroll creates a fresh instance per scenario
    // and injects it into any step class that asks for it in its constructor.
    
    public class ScenarioState
    {
        // Plumbing (created and disposed by Hooks)
        public IPlaywright? Playwright { get; set; }
        public IAPIRequestContext? Request { get; set; }
        public ApiClients? Api { get; set; }

        // Scenario data
        public ApiResponse? LastResponse { get; set; }
        public string? AccessToken { get; set; }

        // Built up step by step in the "add a user" scenario
        public User NewUser { get; } = new()
        {
            Hair = new Hair(),
            Address = new Address { Coordinates = new Coordinates() }
        };

        //public User NewUser { get; } = new()
        //{
        //    Hair = new Hair(),
        //    Address = new Address { Coordinates = new Coordinates() }
        //}

        // Built up step by step in the "add products to a cart" scenario
        public List<CartItem> CartItems { get; } = new();
    }

}
