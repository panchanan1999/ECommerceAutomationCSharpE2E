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
    public class Registerpage 
    {
        private IWebDriver driver;
        public Registerpage(IWebDriver driver)
        {
            this.driver = driver;
            var registerurl = ConfigurationManager.AppSettings["registerurl"];
            if (!driver.Url.Contains("register"))
            {
                driver.Navigate().GoToUrl(registerurl);
                driver.Manage().Window.Maximize();
            }
            PageFactory.InitElements(driver, this);
        }
        [FindsBy(How = How.Id, Using = "gender-male")]
        public IWebElement GenderMale { get; set; }
        [FindsBy(How = How.Id, Using = "FirstName")]
        public IWebElement FirstName { get; set; }
        [FindsBy(How = How.Id, Using = "LastName")]
        public IWebElement LastName { get; set; }
        [FindsBy(How = How.Id, Using = "Email")]
        public IWebElement Email { get; set; }
        [FindsBy(How = How.Id, Using = "Company")]
        public IWebElement Company { get; set; }
        [FindsBy(How = How.Id, Using = "Password")]
        public IWebElement pass { get; set; }
        [FindsBy(How = How.Id, Using = "ConfirmPassword")]
        public IWebElement ConfirmPassword { get; set; }
        [FindsBy(How = How.Id, Using = "register-button")]
        public IWebElement RegisterButton { get; set; }

        // Test implementation for registration page
        public void GenderMaleClick()
        {
           GenderMale.Click();
        }
        public void EnterFirstName(string firstName)
        {
            FirstName.SendKeys(firstName);
        }
        public void EnterLastName(string lastName)
        {
            LastName.SendKeys(lastName);
        }
        public void EnterEmail(string email)
        {
            Email.SendKeys(email);
        }
        public void EnterCompany(string company)
        {
            Company.SendKeys(company);
        }
        public void EnterPassword(string password)
        {
            pass.SendKeys(password);
        }
        public void EnterConfirmPassword(string confirmPassword)
        {
            ConfirmPassword.SendKeys(confirmPassword);
        }
        public void ClickRegisterButton()
        {
            RegisterButton.Click();
        }

        // Personal details
        /*
        public By genderMale = By.Id("gender-male");
            By genderFemale = By.Id("gender-female");
            By firstName = By.Id("FirstName");
            By lastName = By.Id("LastName");
            By email = By.Id("Email");

            // Company & newsletter
            By company = By.Id("Company");
            By newsletter = By.Id("Newsletter");

            // Password section
            By password = By.Id("Password");
            By confirmPassword = By.Id("ConfirmPassword");

            // Form & button
            By registerForm = By.Id("register-form");
            By registerButton = By.Id("register-button");


            genderMale.Click();
            driver.FindElement(firstName).SendKeys("TestFirst");
            driver.FindElement(lastName).SendKeys("TestLast");
            driver.FindElement(email).SendKeys("test" + Guid.NewGuid() + "@mail.com");
            driver.FindElement(company).SendKeys("TestCompany");
            pass.SendKeys("Test@1234");
            driver.FindElement(confirmPassword).SendKeys("Test@1234");
            driver.FindElement(registerButton).Click();
        */
    }
}
