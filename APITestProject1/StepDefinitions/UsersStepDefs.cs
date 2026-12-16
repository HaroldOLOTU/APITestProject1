using APITestProject1.Clients;
using APITestProject1.Models;
using APITestProject1.Support;
using Reqnroll;
using System;

namespace APITestProject1.StepDefinitions
{
    [Binding]
    public class UsersStepDefs
    {
        private readonly ScenarioState _state;

        public UsersStepDefs(ScenarioState state) => _state = state;

        private ApiClients Api => _state.Api!;

        // ---------- 2a. Users with red hair ----------

        [When(@"^I search for users with hair colour ""([^""]*)""$")]
        public async Task WhenISearchForUsersWithHairColour(string colour) =>
            _state.LastResponse = await Api.Users.FilterByHairColourAsync(colour);

        [Then(@"^the reported total should equal the number of users returned$")]
        public void ThenTheReportedTotalShouldEqualTheNumberOfUsersReturned()
        {
            var result = _state.LastResponse!.Read<UsersResponse>();
            TestContext.Out.WriteLine($"Users reported by the filter endpoint: {result.Total}");

            Assert.That(result.Total, Is.GreaterThan(0), "Expected at least one matching user.");
            Assert.That(result.Total, Is.EqualTo(result.Users.Count));
        }

        [Then(@"^every returned user should have ""([^""]*)"" hair$")]
        public void ThenEveryReturnedUserShouldHaveHair(string colour)
        {
            var users = _state.LastResponse!.Read<UsersResponse>().Users;
            Assert.That(users.Select(u => u.Hair?.Color), Has.All.EqualTo(colour));
        }

        [Then(@"^the total should match the count of ""([^""]*)"" haired users in the full user list$")]
        public async Task ThenTheTotalShouldMatchTheCountInTheFullUserList(string colour)
        {
            var filteredTotal = _state.LastResponse!.Read<UsersResponse>().Total;

            // A second, independent source of truth: fetch all users and count them ourselves.
            var allUsers = (await Api.Users.GetAllAsync()).Read<UsersResponse>().Users;
            var independentCount = allUsers.Count(u => u.Hair?.Color == colour);

            TestContext.Out.WriteLine($"Independent count of '{colour}' haired users: {independentCount}");
            Assert.That(filteredTotal, Is.EqualTo(independentCount));
        }

        // ---------- 2b. Add a new user (built up step by step) ----------

        [Given(@"^a new user named ""([^""]*)"" ""([^""]*)"" aged (\d+) with gender ""([^""]*)""$")]
        public void GivenANewUserNamed(string firstName, string lastName, int age, string gender)
        {
            _state.NewUser.FirstName = firstName;
            _state.NewUser.LastName = lastName;
            _state.NewUser.Age = age;
            _state.NewUser.Gender = gender;
        }

        [Given(@"^the user has ""([^""]*)"" hair of type ""([^""]*)""$")]
        public void GivenTheUserHasHair(string colour, string type)
        {
            _state.NewUser.Hair!.Color = colour;
            _state.NewUser.Hair.Type = type;
        }

        [Given(@"^the address is ""([^""]*)"", ""([^""]*)"", ""([^""]*)"", ""([^""]*)"", ""([^""]*)"", ""([^""]*)""$")]
        public void GivenTheAddressIs(string street, string city, string state, string stateCode, string postalCode, string country)
        {
            var address = _state.NewUser.Address!;
            address.Street = street;
            address.City = city;
            address.State = state;
            address.StateCode = stateCode;
            address.PostalCode = postalCode;
            address.Country = country;
        }

        [Given(@"^the coordinates are (-?\d+(?:\.\d+)?) latitude and (-?\d+(?:\.\d+)?) longitude$")]
        public void GivenTheCoordinatesAre(double latitude, double longitude)
        {
            _state.NewUser.Address!.Coordinates!.Lat = latitude;
            _state.NewUser.Address.Coordinates.Lng = longitude;
        }

        [When(@"^I add the new user$")]
        public async Task WhenIAddTheNewUser() =>
            _state.LastResponse = await Api.Users.AddAsync(_state.NewUser);

        [Then(@"^the new user should be created with an id$")]
        public void ThenTheNewUserShouldBeCreatedWithAnId() =>
            Assert.That(_state.LastResponse!.Read<User>().Id, Is.Not.Null.And.GreaterThan(0));

        [Then(@"^the response should contain the submitted user details$")]
        public void ThenTheResponseShouldContainTheSubmittedUserDetails()
        {
            var actual = _state.LastResponse!.Read<User>();
            var expected = _state.NewUser;

            Assert.Multiple(() =>
            {
                Assert.That(actual.FirstName, Is.EqualTo(expected.FirstName));
                Assert.That(actual.LastName, Is.EqualTo(expected.LastName));
                Assert.That(actual.Age, Is.EqualTo(expected.Age));
                Assert.That(actual.Gender, Is.EqualTo(expected.Gender));

                Assert.That(actual.Hair?.Color, Is.EqualTo(expected.Hair!.Color));
                Assert.That(actual.Hair?.Type, Is.EqualTo(expected.Hair.Type));

                Assert.That(actual.Address?.Street, Is.EqualTo(expected.Address!.Street));
                Assert.That(actual.Address?.City, Is.EqualTo(expected.Address.City));
                Assert.That(actual.Address?.State, Is.EqualTo(expected.Address.State));
                Assert.That(actual.Address?.StateCode, Is.EqualTo(expected.Address.StateCode));
                Assert.That(actual.Address?.PostalCode, Is.EqualTo(expected.Address.PostalCode));
                Assert.That(actual.Address?.Country, Is.EqualTo(expected.Address.Country));
                Assert.That(actual.Address?.Coordinates?.Lat, Is.EqualTo(expected.Address.Coordinates!.Lat).Within(0.0001));
                Assert.That(actual.Address?.Coordinates?.Lng, Is.EqualTo(expected.Address.Coordinates.Lng).Within(0.0001));
            });
        }
    }
}
