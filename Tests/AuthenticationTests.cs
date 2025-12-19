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
    public class AuthenticationTests
    {
        private IWebDriver _driver;
        private LoginPage _loginPage;

        [SetUp]
        public void Setup()
        {
            var options = new ChromeOptions();
            options.AddArgument("--disable-blink-features=AutomationControlled");
            options.AddExcludedArgument("enable-automation");

            _driver = new ChromeDriver(options);
            _driver.Navigate().GoToUrl("https://www.saucedemo.com");

            _loginPage = new LoginPage(_driver);
        }

        [TearDown]
        public void TearDown()
        {
            _driver?.Quit();
            _driver?.Dispose();
        }

        [Test]
        public void StandardUser_ShouldLoginSuccessfully()
        {
            _loginPage.Login(Credentials.StandardUser, Credentials.Password);
            
            // Verification: Check if URL changed to inventory
            Assert.IsTrue(_driver.Url.Contains("inventory.html"), "Standard user failed to reach inventory.");
        }

        [Test]
        public void LockedOutUser_ShouldShowErrorMessage()
        {
            _loginPage.Login(Credentials.LockedOutUser, Credentials.Password);

            string actualError = _loginPage.GetErrorMessage();
            Assert.That(actualError, Is.EqualTo("Epic sadface: Sorry, this user has been locked out."));
        }

        [Test]
        public void ProblemUser_ShouldLoginSuccessfully()
        {
            // Problem user logs in fine, but sees broken images. 
            // For the scope of 'Authentication', this is a Pass if they get in.

            _loginPage.Login(Credentials.ProblemUser, Credentials.Password);
            Assert.IsTrue(_driver.Url.Contains("inventory.html"), "Problem user failed to log in.");
        }

        [Test]
        public void PerformanceGlitchUser_ShouldLoginWithinTimeout()
        {
            // This user takes 5 seconds to load. 
            // Our WebDriverWait in BasePage is set to 10s, so this should PASS without Thread.Sleep.

            _loginPage.Login(Credentials.PerformanceGlitchUser, Credentials.Password);
            Assert.IsTrue(_driver.Url.Contains("inventory.html"), "Performance user failed to log in or timed out.");
        }

        [Test]
        public void ErrorUser_ShouldLoginSuccessfully()
        {
            // Error user causes Javascript errors on interaction, but login usually works.

            _loginPage.Login(Credentials.ErrorUser, Credentials.Password);
            Assert.IsTrue(_driver.Url.Contains("inventory.html"), "Error user failed to log in.");
        }

        [Test]
        public void VisualUser_ShouldLoginSuccessfully()
        {
            // Visual user sees misaligned elements, but login function works.

            _loginPage.Login(Credentials.VisualUser, Credentials.Password);
            Assert.IsTrue(_driver.Url.Contains("inventory.html"), "Visual user failed to log in.");
        }
    }
}
