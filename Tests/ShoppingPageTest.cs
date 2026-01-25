using NopCommerceAutomation.Pages;
using NopCommerceAutomation.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NopCommerceAutomation.Tests
{
    public class ShoppingPageTest : Base
    {
        public ShoppingPage shoppingPage => new ShoppingPage(driver);
        [Test]
        public void ShoppingPageLoadTest()
        {
            shoppingPage.IsShoppingPageLoaded();
        }
    }
}
