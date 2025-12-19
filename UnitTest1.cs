using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using Swag_Labs_N2N_Testing.Pages;

namespace TestProject1
{
    public class Tests
    {
        private IWebDriver _driver;

        [SetUp]
        public void Setup()
        {
            var options = new ChromeOptions();
            options.AddArgument("--disable-blink-features=AutomationControlled");
            options.AddExcludedArgument("enable-automation");

            _driver = new ChromeDriver(options);
        }


        [Test]
        public void TeGoogleSearchTestst()
        {

            _driver.Navigate().GoToUrl("https://www.google.com");

            try
            {
                WebDriverWait wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(5));
                var acceptButton = wait.Until(d => d.FindElement(By.Id("L2AGLb")));
                acceptButton.Click();
            }
            catch (WebDriverTimeoutException)
            {
                Console.WriteLine("No cookie consent dialog appeared.");
            }


            IWebElement searchBox = _driver.FindElement(By.Name("q"));
            searchBox.SendKeys("Google gemini 2.5");
            searchBox.Submit();

            Assert.IsTrue(_driver.Title.Contains("Google gemini 2.5"));
        }

        [Test]
        public void LoginTestForStandardUser_ShouldLoginSucessfuly()
        {

            _driver.Navigate().GoToUrl("https://www.saucedemo.com");

            try
            {
                WebDriverWait wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(5));
                var acceptButton = wait.Until(d => d.FindElement(By.Id("L2AGLb")));
                acceptButton.Click();
            }
            catch (WebDriverTimeoutException)
            {
                Console.WriteLine("No cookie consent dialog appeared.");
            }


            IWebElement userBox = _driver.FindElement(By.Id("user-name"));
            userBox.SendKeys("standard_user");
            IWebElement passwordBox = _driver.FindElement(By.Id("password"));
            passwordBox.SendKeys("secret_sauce");

            IWebElement loginButton = _driver.FindElement(By.Id("login-button"));
            loginButton.Click();

            Assert.IsTrue(_driver.Url.Contains("inventory.html"));
        }

        [Test]
        public void LoginTestForBlockedOutUser_ShouldNotLogin()
        {

            _driver.Navigate().GoToUrl("https://www.saucedemo.com");

            try
            {
                WebDriverWait wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(5));
                var acceptButton = wait.Until(d => d.FindElement(By.Id("L2AGLb")));
                acceptButton.Click();
            }
            catch (WebDriverTimeoutException)
            {
                Console.WriteLine("No cookie consent dialog appeared.");
            }


            IWebElement userBox = _driver.FindElement(By.Id("user-name"));
            userBox.SendKeys("locked_out_user");
            IWebElement passwordBox = _driver.FindElement(By.Id("password"));
            passwordBox.SendKeys("secret_sauce");

            IWebElement loginButton = _driver.FindElement(By.Id("login-button"));
            loginButton.Click();

            Assert.That(_driver.FindElement(By.CssSelector("h3[data-test='error']")).Text, Is.EqualTo("Epic sadface: Sorry, this user has been locked out."));
        }

        [Test]
        public void ChecoutSucessfulyAfterLoginForStandareduser_ShouldChecoutSucessfully()
        {

            _driver.Navigate().GoToUrl("https://www.saucedemo.com");

            try
            {
                WebDriverWait wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(5));
                var acceptButton = wait.Until(d => d.FindElement(By.Id("L2AGLb")));
                acceptButton.Click();
            }
            catch (WebDriverTimeoutException)
            {
                Console.WriteLine("No cookie consent dialog appeared.");
            }

            LoginPage loginPage = new(_driver);
            loginPage.Login("standard_user", "secret_sauce");
            Thread.Sleep(2000);
            //InventoryPage inventoryPage = new InventoryPage(_driver);

            IWebElement firstItemAddToCartButton = _driver.FindElement(By.Id("add-to-cart-sauce-labs-backpack"));
            firstItemAddToCartButton.Click();
            Thread.Sleep(2000);
            IWebElement shoppingCartLink = _driver.FindElement(By.ClassName("shopping_cart_link"));
            shoppingCartLink.Click();
            Thread.Sleep(2000);
            IWebElement checkoutButton = _driver.FindElement(By.Id("checkout"));
            checkoutButton.Click();
            Thread.Sleep(2000);
            IWebElement firstNameField = _driver.FindElement(By.Id("first-name"));
            firstNameField.SendKeys("Alaa");
            IWebElement lastNameField = _driver.FindElement(By.Id("last-name"));
            lastNameField.SendKeys("Zrekey");
            IWebElement postalCodeField = _driver.FindElement(By.Name("postalCode"));
            postalCodeField.SendKeys("0000");
            IWebElement continueButton = _driver.FindElement(By.Id("continue"));
            continueButton.Click();
            Thread.Sleep(2000);
            IWebElement finishButton = _driver.FindElement(By.Id("finish"));
            finishButton.Click();

            Thread.Sleep(20000);
            Assert.That(_driver.FindElement(By.ClassName("complete-header")).Text, Is.EqualTo("THANK YOU FOR YOUR ORDER"));

        }

        [TearDown]
        public void TearDown()
        {
            // Dispose of WebDriver to fix NUnit1032
            _driver?.Quit();
            _driver?.Dispose();
        }
    }
}