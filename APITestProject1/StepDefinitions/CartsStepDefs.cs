using APITestProject1.Clients;
using APITestProject1.Models;
using APITestProject1.Support;
using Reqnroll;
using System;

namespace APITestProject1.StepDefinitions
{
    [Binding]
    public class CartsStepDefs
    {
        private readonly ScenarioState _state;

        public CartsStepDefs(ScenarioState state) => _state = state;

        private ApiClients Api => _state.Api!;

        // ---------- 4a. Add 5 products to a cart ----------

        [Given(@"^I add product (\d+) with quantity (\d+) to my cart$")]
        public void GivenIAddProductWithQuantityToMyCart(int productId, int quantity) =>
            _state.CartItems.Add(new CartItem { Id = productId, Quantity = quantity });

        [When(@"^I create the cart for user (\d+)$")]
        public async Task WhenICreateTheCartForUser(int userId) =>
            _state.LastResponse = await Api.Carts.AddAsync(userId, _state.CartItems);

        [Then(@"^the cart should contain (\d+) products$")]
        public void ThenTheCartShouldContainProducts(int expectedCount)
        {
            var cart = _state.LastResponse!.Read<Cart>();

            Assert.Multiple(() =>
            {
                Assert.That(cart.Products, Has.Count.EqualTo(expectedCount));
                Assert.That(cart.TotalProducts, Is.EqualTo(expectedCount));
            });
        }

        [Then(@"^the total discount percentage should match the individual product discounts$")]
        public void ThenTheTotalDiscountPercentageShouldMatchTheProductDiscounts()
        {
            var cart = _state.LastResponse!.Read<Cart>();

            // What the cart-level figures say. Note: DiscountedTotal is an AMOUNT of money.
            // The overall discount PERCENTAGE has to be worked out from Total and DiscountedTotal.
            decimal actualPercentage = (cart.Total - cart.DiscountedTotal) / cart.Total * 100m;

            // What the individual products say: weight each product's discount % by its line total.
            decimal grossTotal = cart.Products.Sum(p => p.Total);
            decimal expectedDiscountAmount = cart.Products.Sum(p => p.Total * p.DiscountPercentage / 100m);
            decimal expectedPercentage = expectedDiscountAmount / grossTotal * 100m;

            // DummyJSON rounds each discounted price to a whole number (up to 0.5 each), so allow for that.
            decimal roundingAllowance = 0.5m * cart.Products.Count / cart.Total * 100m;
            decimal tolerance = roundingAllowance + 0.01m;

            TestContext.Out.WriteLine($"Cart total: {cart.Total}, discounted total: {cart.DiscountedTotal}");
            TestContext.Out.WriteLine($"Total discount percentage (from cart): {actualPercentage:F4}%");
            TestContext.Out.WriteLine($"Total discount percentage (from products): {expectedPercentage:F4}%");

            Assert.Multiple(() =>
            {
                Assert.That(cart.Total, Is.EqualTo(grossTotal).Within(0.05m),
                    "Cart total should equal the sum of the product line totals.");
                Assert.That(actualPercentage, Is.EqualTo(expectedPercentage).Within(tolerance),
                    "Overall discount percentage should match the weighted product discounts.");
            });
        }

        // ---------- 4b. Delete a cart ----------

        [When(@"^I delete the cart with id (\d+)$")]
        public async Task WhenIDeleteTheCartWithId(int cartId) =>
            _state.LastResponse = await Api.Carts.DeleteAsync(cartId);

        [Then(@"^the cart should be marked as deleted$")]
        public void ThenTheCartShouldBeMarkedAsDeleted()
        {
            var cart = _state.LastResponse!.Read<Cart>();

            Assert.Multiple(() =>
            {
                Assert.That(cart.IsDeleted, Is.True);
                Assert.That(cart.DeletedOn, Is.Not.Null.And.Not.Empty);
            });
        }

        [Then(@"^the deleted cart id should be (\d+)$")]
        public void ThenTheDeletedCartIdShouldBe(int expectedId) =>
            Assert.That(_state.LastResponse!.Read<Cart>().Id, Is.EqualTo(expectedId));
    }
}