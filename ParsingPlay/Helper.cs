using OpenQA.Selenium.Support.UI;
using OpenQA.Selenium;
using System;

namespace ParsingPlay
{
    public static class Helper
    {
        /*ublic static bool WaitForAjax(this IWebDriver driver, TimeSpan timeSpan)
        {
            var wait = new WebDriverWait(driver, timeSpan);
            return wait.Until(d => (bool)(d as IJavaScriptExecutor).ExecuteScript("return jQuery.active == 0"));
        }

        public static IWebElement FindElement(this IWebDriver driver, By by, int timeoutInSeconds = 1)
        {
            if (timeoutInSeconds > 0)
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutInSeconds));
                return wait.Until(drv => drv.FindElement(by));
            }
            return driver.FindElement(by);
        }*/
    }
}
