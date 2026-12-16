using APITestProject1.Clients;
using APITestProject1.Models;
using APITestProject1.Support;
using Reqnroll;
using System;

namespace APITestProject1.StepDefinitions
{
    [Binding]
    public class ProductsStepDefs
    {
        private readonly ScenarioState _state;

        public ProductsStepDefs(ScenarioState state) => _state = state;

        private ApiClients Api => _state.Api!;

        // ---------- 3a. Price of the iPhone 13 Pro ----------

        [When(@"^I search for the product ""([^""]*)""$")]
        public async Task WhenISearchForTheProduct(string title) =>
            _state.LastResponse = await Api.Products.SearchAsync(title);

        [Then(@"^the product ""([^""]*)"" should have a price of (\d+(?:\.\d+)?)$")]
        public void ThenTheProductShouldHaveAPriceOf(string title, decimal expectedPrice)
        {
            var matches = _state.LastResponse!.Read<ProductsResponse>()
                .Products.Where(p => p.Title == title).ToList();

            Assert.That(matches, Has.Count.EqualTo(1), $"Expected exactly one product titled '{title}'.");
            Assert.That(matches[0].Price, Is.EqualTo(expectedPrice));
        }

        // ---------- 3b. The 15th product using pagination ----------

        [When(@"^I request (\d+) product after skipping (\d+) products$")]
        public async Task WhenIRequestProductsAfterSkipping(int limit, int skip) =>
            // select=id,title,price keeps the response down to just the fields we validate
            _state.LastResponse = await Api.Products.GetPageAsync(limit, skip, "id,title,price");

        [Then(@"^the response should contain only one product$")]
        public void ThenTheResponseShouldContainOnlyOneProduct() =>
            Assert.That(_state.LastResponse!.Read<ProductsResponse>().Products, Has.Count.EqualTo(1));

        [Then(@"^the returned product id should be (\d+)$")]
        public void ThenTheReturnedProductIdShouldBe(int expectedId) =>
            Assert.That(_state.LastResponse!.Read<ProductsResponse>().Products.Single().Id, Is.EqualTo(expectedId));

        [Then(@"^the product title and price should match the single product endpoint$")]
        public async Task ThenTheProductTitleAndPriceShouldMatchTheSingleProductEndpoint()
        {
            var fromPage = _state.LastResponse!.Read<ProductsResponse>().Products.Single();

            // Cross-check against GET /products/{id}, an independent source of truth.
            var fromSingle = (await Api.Products.GetByIdAsync(fromPage.Id)).Read<Product>();

            Assert.Multiple(() =>
            {
                Assert.That(fromPage.Title, Is.Not.Empty);
                Assert.That(fromPage.Title, Is.EqualTo(fromSingle.Title));
                Assert.That(fromPage.Price, Is.EqualTo(fromSingle.Price));
            });
        }

        // ---------- 3c. Update the title of product 121 ----------

        [When(@"^I update the title of product (\d+) to ""([^""]*)""$")]
        public async Task WhenIUpdateTheTitleOfProduct(int id, string newTitle) =>
            _state.LastResponse = await Api.Products.UpdateTitleAsync(id, newTitle);

        [Then(@"^the response should show product id (\d+) with the title ""([^""]*)""$")]
        public void ThenTheResponseShouldShowProductWithTheTitle(int expectedId, string expectedTitle)
        {
            var product = _state.LastResponse!.Read<Product>();

            Assert.Multiple(() =>
            {
                Assert.That(product.Id, Is.EqualTo(expectedId));
                Assert.That(product.Title, Is.EqualTo(expectedTitle));
            });
        }
    }
}
