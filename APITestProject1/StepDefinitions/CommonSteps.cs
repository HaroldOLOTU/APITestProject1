using APITestProject1.Support;
using NUnit.Framework;
using Reqnroll;


namespace APITestProject1.StepDefinitions
{
    // Steps reused by every feature.
    [Binding]
    public class CommonSteps
    {
        private readonly ScenarioState _state;

        public CommonSteps(ScenarioState state) => _state = state;

        [Then(@"^the response status code should be (\d+)$")]
        public void ThenTheResponseStatusCodeShouldBe(int expectedStatus)
        {
            Assert.That(_state.LastResponse, Is.Not.Null, "No API call has been made yet.");
            Assert.That(_state.LastResponse!.Status, Is.EqualTo(expectedStatus),
                $"Unexpected status code. Response body: {_state.LastResponse.Body}");
        }
    }

}
