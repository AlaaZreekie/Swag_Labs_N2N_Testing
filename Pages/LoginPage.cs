using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Swag_Labs_N2N_Testing.Pages
{
    public class LoginPage : BasePage
    {
        private By _usernameField = By.Id("user-name");
        private By _passwordField = By.Id("password");
        private By _loginButton = By.Id("login-button");
        private By _errorMessage = By.CssSelector("h3[data-test='error']");

        public LoginPage(IWebDriver driver) : base(driver)
        {
            
        }

        public void Login(string username, string password)
        {
            WaitAndFindElement(_usernameField).Clear();
            WaitAndFindElement(_usernameField).SendKeys(username);

            WaitAndFindElement(_passwordField).Clear();
            WaitAndFindElement(_passwordField).SendKeys(password);

            WaitAndFindElement(_loginButton).Click();
        }

        public string GetErrorMessage()
        {
            return WaitAndFindElement(_errorMessage).Text;
        }
    }
}
