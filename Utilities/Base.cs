using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Support.UI;
using System;
using System.Configuration;
using WebDriverManager.DriverConfigs.Impl;

namespace NopCommerceAutomation.Utilities
{
    public class Base
    {
        protected IWebDriver driver;
        public WebDriverWait wait;

        [SetUp]
        public void Invokebrowser()
        {
            
            // Read from App.config
            string browserName = ConfigurationManager.AppSettings["browser"];
            string url = ConfigurationManager.AppSettings["url"];

            // Optional: debug output
            Console.WriteLine($"[CONFIG] browser = '{browserName}', url = '{url}'");

            // Initialize browser
            InitBrowser(browserName);

            // Navigate to URL
            if (string.IsNullOrWhiteSpace(url))
                throw new ArgumentException("URL is null or empty in App.config (key: 'url')", nameof(url));

            driver.Navigate().GoToUrl(url);
            driver.Manage().Window.Maximize();
        }
        public IWebDriver getDriver()
        {
            return driver;
        }
        private void InitBrowser(string browser)
        {
            if (string.IsNullOrWhiteSpace(browser))
                throw new ArgumentException("Unsupported browser: value is null or empty in App.config (key: 'browser')", nameof(browser));

            switch (browser.Trim().ToLowerInvariant())
            {
                case "chrome":
                    new WebDriverManager.DriverManager().SetUpDriver(new ChromeConfig());
                    driver = new ChromeDriver();
                    break;

                case "firefox":
                    new WebDriverManager.DriverManager().SetUpDriver(new FirefoxConfig());
                    driver = new FirefoxDriver();
                    break;

                case "edge":
                    new WebDriverManager.DriverManager().SetUpDriver(new EdgeConfig());
                    driver = new EdgeDriver();
                    break;

                default:
                    throw new ArgumentException($"Unsupported browser: {browser}", nameof(browser));
            }
        }
        public IWebElement GetElement(By by)
        {
            return wait.Until(d=>d.FindElement(by));
        }

        [TearDown]
        public void Closebrowser()
        {
            if (driver != null)
            {
                try
                {
                    driver.Quit();
                }
                finally
                {
                    driver.Dispose();
                    driver = null;
                }
            }
        }
    }
}
