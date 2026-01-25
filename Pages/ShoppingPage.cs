using OpenQA.Selenium;
using SeleniumExtras.PageObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NopCommerceAutomation.Pages
{
    public class ShoppingPage
    {
        private IWebDriver driver;
        public ShoppingPage(IWebDriver driver)
        {
            this.driver = driver;
            var shoppingurl = "https://demo.nopcommerce.com/"; // Example URL; replace with actual if needed
            // Initialize elements if needed
            PageFactory.InitElements(driver, this);
            driver.Navigate().GoToUrl(shoppingurl);
            driver.Manage().Window.Maximize();
        }
        [FindsBy(How = How.Id, Using = "small-searchterms")]
        public IWebElement SearchBox { get; set; }
        public void IsShoppingPageLoaded()
        {
            if (!SearchBox.Displayed)
            {
                throw new Exception("Shopping page did not load correctly.");
            }
        }
    }
}
