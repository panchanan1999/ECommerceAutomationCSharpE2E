using NopCommerceAutomation.Pages;
using NopCommerceAutomation.Utilities;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace NopCommerceAutomation.Tests
{
    public class RegisterPageTest : Base
    {
        // Use the driver from Base; do not shadow it with a new field

        public Registerpage registerPage => new Registerpage(driver);


        [Test]
        public void RegisterTest1()
        {
            // Example usage: perform registration with defaults
            registerPage.GenderMaleClick();
            registerPage.EnterFirstName("John");
            registerPage.EnterLastName("Doe");
            registerPage.EnterEmail("ronimandal848@gmail.com");
            registerPage.EnterCompany("ABC Corp");
            registerPage.EnterPassword("Roni@1234");
            registerPage.EnterConfirmPassword("Roni@1234");
            registerPage.ClickRegisterButton();
        }
    }
}
