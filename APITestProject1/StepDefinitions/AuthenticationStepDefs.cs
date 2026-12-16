using APITestProject1.Clients;
using APITestProject1.Models;
using APITestProject1.Support;
using Reqnroll;
using System;

namespace APITestProject1.StepDefinitions
{
    [Binding]
    public class AuthenticationStepDefs
    {
        private readonly ScenarioState _state;

         public AuthenticationStepDefs(ScenarioState state) => _state = state;

        //public AuthenticationStepDefs(ScenarioState state)
        //{
        //    _state = state;
        //}


        private ApiClients Api => _state.Api!;

        // 1a. Authenticate and store the access token
        [When(@"^I log in with username ""([^""]*)"" and password ""([^""]*)""$")]
        public async Task WhenILogIn(string username, string password) =>
            await LoginAndStoreTokenAsync(username, password);

        // Same action as a precondition for other scenarios
        [Given(@"^I am logged in as ""([^""]*)"" with password ""([^""]*)""$")]
        public async Task GivenIAmLoggedIn(string username, string password)
        {
            await LoginAndStoreTokenAsync(username, password);
            Assert.That(_state.AccessToken, Is.Not.Null.And.Not.Empty,
                $"Login failed. Response body: {_state.LastResponse?.Body}");
        }

        [Then(@"^an access token should be stored$")]
        public void ThenAnAccessTokenShouldBeStored()
        {
            Assert.That(_state.AccessToken, Is.Not.Null.And.Not.Empty, "No access token was stored.");
            Assert.That(_state.AccessToken!.Split('.'), Has.Length.EqualTo(3), "The token does not look like a JWT.");
        }

        // 1b. Validate the current authenticated user
        [When(@"^I request the current authenticated user$")]
        public async Task WhenIRequestTheCurrentAuthenticatedUser()
        {
            Assert.That(_state.AccessToken, Is.Not.Null.And.Not.Empty, "Log in first so there is a token to send.");
            _state.LastResponse = await Api.Auth.GetCurrentUserAsync(_state.AccessToken!);
        }

        [Then(@"^the authenticated user id should be (\d+)$")]
        public void ThenTheAuthenticatedUserIdShouldBe(int expectedId) =>
            Assert.That(_state.LastResponse!.Read<User>().Id, Is.EqualTo(expectedId));

        [Then(@"^the authenticated user first name should be ""([^""]*)""$")]
        public void ThenTheAuthenticatedUserFirstNameShouldBe(string expected) =>
            Assert.That(_state.LastResponse!.Read<User>().FirstName, Is.EqualTo(expected));

        [Then(@"^the authenticated user last name should be ""([^""]*)""$")]
        public void ThenTheAuthenticatedUserLastNameShouldBe(string expected) =>
            Assert.That(_state.LastResponse!.Read<User>().LastName, Is.EqualTo(expected));

        private async Task LoginAndStoreTokenAsync(string username, string password)
        {
            _state.LastResponse = await Api.Auth.LoginAsync(username, password);

            if (_state.LastResponse.Status == 200)
                _state.AccessToken = _state.LastResponse.Read<LoginResponse>().AccessToken;
        }
    }
}
