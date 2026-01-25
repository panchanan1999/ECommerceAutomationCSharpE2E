using NopCommerceAutomation.Pages;
using NopCommerceAutomation.Utilities;

namespace NopCommerceAutomation.Tests
{
    public class logintests : Base
    {
        protected LoginPage loginPage => new LoginPage(driver);
        [Test]
        public void loginTest1()
        {
            //loginPage.ClickLoginLink();
            loginPage.EnterEmail("ronimandal848@gmail.com");
            loginPage.EnterPassword("Roni@1234");
            loginPage.ClickLoginButton();
        }

    }
}
