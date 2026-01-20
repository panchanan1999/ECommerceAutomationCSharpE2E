using NopCommerceAutomation.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NopCommerceAutomation.Tests
{
    public class logintests:Base
    {
        [Test]
        public void loginTest1()
        {
          string s= driver.Title;
            Console.WriteLine(s);
        }

    }
}
