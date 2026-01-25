using OpenQA.Selenium;
using SeleniumExtras.PageObjects;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NopCommerceAutomation.Pages
{
    public class LoginPage
    {
        private IWebDriver driver;
        public LoginPage(IWebDriver driver)
        {
           var loginurl=ConfigurationManager.AppSettings["loginurl"];

            this.driver = driver;
            if(!driver.Url.Contains("login"))
            {
                driver.Navigate().GoToUrl(loginurl);
                driver.Manage().Window.Maximize();
            }
            PageFactory.InitElements(driver, this);

        }
        [FindsBy(How = How.XPath, Using = "//a[normalize-space()='Log in']")]
        public IWebElement LoginLink { get; set; }

        [FindsBy(How = How.XPath, Using = "//input[@id='Email']")]
        public IWebElement Email { get; set; }
        [FindsBy(How = How.Id, Using = "Password")]
        public IWebElement Password { get; set; }

        [FindsBy(How = How.XPath, Using = "//button[normalize-space()='Log in']")]
        public IWebElement LoginButton { get; set; }
        public void ClickLoginLink()
        {
            LoginLink.Click();
        }

        public void EnterEmail(string email)
        {
            Email.SendKeys(email);
        }
        public void EnterPassword(string password)
        {
            Password.SendKeys(password);
        }
        public void ClickLoginButton()
        {
            LoginButton.Click();
        }
    }
}
