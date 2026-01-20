using NopCommerceAutomation.Utilities;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NopCommerceAutomation.Pages
{
    public class Registerpage :Base 
    {
        // Test implementation for registration page
            // Personal details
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
    }
}
