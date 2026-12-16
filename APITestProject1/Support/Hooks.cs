using APITestProject1.Clients;
using Microsoft.Playwright;
using Reqnroll;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APITestProject1.Support
{
    //  Creates a Playwright API context before each scenario and disposes it afterwards.

    [Binding]
    public class Hooks
    {
        private readonly ScenarioState _state;

        public Hooks(ScenarioState state) => _state = state;

        [BeforeScenario]
        public async Task CreateApiContext()
        {
            // API testing does not launch a browser, so no "playwright install" is needed.
            _state.Playwright = await Playwright.CreateAsync();
            _state.Request = await _state.Playwright.APIRequest.NewContextAsync(new APIRequestNewContextOptions
            {
                BaseURL = Config.BaseUrl,
                ExtraHTTPHeaders = new Dictionary<string, string> { ["Accept"] = "application/json" }
            });
            _state.Api = new ApiClients(_state.Request);
        }

        [AfterScenario]
        public async Task DisposeApiContext()
        {
            if (_state.Request is not null) 
            await _state.Request.DisposeAsync();
            _state.Playwright?.Dispose();
        }
    }

}
