using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using Swag_Labs_N2N_Testing.Constants;
using Swag_Labs_N2N_Testing.Pages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Swag_Labs_N2N_Testing.Tests
{
    public class InventoryTests
    {
        private IWebDriver _driver;
        private LoginPage _loginPage;
        private InventoryPage _inventoryPage;

        [SetUp]
        public void Setup()
        {
            var options = new ChromeOptions();
            options.AddArgument("--disable-blink-features=AutomationControlled");
            options.AddExcludedArgument("enable-automation");

            _driver = new ChromeDriver(options);
            _driver.Navigate().GoToUrl("https://www.saucedemo.com");

            _loginPage = new LoginPage(_driver);
            _inventoryPage = new InventoryPage(_driver);
        }

        [TearDown]
        public void TearDown()
        {
            _driver?.Quit();
            _driver?.Dispose();
        }

        [Test]
        public void StandardUser_DefaultSort_ShouldBeAtoZ()
        {
            _loginPage.Login(Credentials.StandardUser, Credentials.Password);

            var actualNames = _inventoryPage.GetItemNames();
            var expectedNames = actualNames.OrderBy(name => name).ToList();

            Assert.That(actualNames, Is.EqualTo(expectedNames));
        }

        [Test]
        public void StandardUser_SortZtoA_ShouldReorderList()
        {
            _loginPage.Login(Credentials.StandardUser, Credentials.Password);
            _inventoryPage.SelectSortOption("za");

            var actualNames = _inventoryPage.GetItemNames();
            var expectedNames = actualNames.OrderByDescending(name => name).ToList();

            Assert.That(actualNames, Is.EqualTo(expectedNames));
        }

        [Test]
        public void StandardUser_SortLowToHigh_ShouldReorderPrices()
        {
            _loginPage.Login(Credentials.StandardUser, Credentials.Password);
            _inventoryPage.SelectSortOption("lohi");

            var actualPrices = _inventoryPage.GetItemPrices();
            var expectedPrices = actualPrices.OrderBy(price => price).ToList();

            Assert.That(actualPrices, Is.EqualTo(expectedPrices));
        }

        [Test]
        public void StandardUser_AddToCart_ShouldChangeButtonToRemove()
        {
            _loginPage.Login(Credentials.StandardUser, Credentials.Password);
            _inventoryPage.ClickFirstAddToCart();

            Assert.IsTrue(_inventoryPage.IsFirstButtonRemove(), "Button did not change to 'Remove' after clicking.");
        }

        [Test]
        public void ProblemUser_Images_ShouldBeBroken()
        {
            _loginPage.Login(Credentials.ProblemUser, Credentials.Password);

            var imageSources = _inventoryPage.GetImageSources();
            bool hasBrokenImages = imageSources.Any(src => src.Contains("sl-404"));

            Assert.IsTrue(hasBrokenImages, "Problem User should have broken images, but none were found.");
        }

        [Test]
        public void StandardUser_SortHighToLow_ShouldReorderPrices()
        {
            _loginPage.Login(Credentials.StandardUser, Credentials.Password);
            _inventoryPage.SelectSortOption("hilo");

            var actualPrices = _inventoryPage.GetItemPrices();
            var expectedPrices = actualPrices.OrderByDescending(p => p).ToList();

            Assert.That(actualPrices, Is.EqualTo(expectedPrices));
        }

        [Test]
        public void StandardUser_RemoveItem_ShouldResetButtonState()
        {
            _loginPage.Login(Credentials.StandardUser, Credentials.Password);
            _inventoryPage.ClickFirstAddToCart();

            Assert.IsTrue(_inventoryPage.IsFirstButtonRemove(), "Button did not change to Remove.");

            _inventoryPage.ClickRemoveButton();

            Assert.IsTrue(_inventoryPage.IsFirstButtonAddToCart(), "Button did not revert to Add to Cart.");
        }

        [Test]
        public void StandardUser_AddToCart_ShouldUpdateBadgeCount()
        {
            _loginPage.Login(Credentials.StandardUser, Credentials.Password);

            Assert.That(_inventoryPage.GetCartBadgeCount(), Is.EqualTo(0), "Cart should be empty initially.");

            _inventoryPage.ClickFirstAddToCart();

            Assert.That(_inventoryPage.GetCartBadgeCount(), Is.EqualTo(1), "Cart badge did not update to 1.");
        }

        [Test]
        public void StandardUser_ClickItemName_ShouldNavigateToDetails()
        {
            _loginPage.Login(Credentials.StandardUser, Credentials.Password);
            _inventoryPage.ClickItemName(0);

            Assert.IsTrue(_driver.Url.Contains("inventory-item.html"), "Clicking item name did not navigate to details page.");
        }

    }
}
