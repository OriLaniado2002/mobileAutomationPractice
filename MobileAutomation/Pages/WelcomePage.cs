using OpenQA.Selenium;
using OpenQA.Selenium.Appium.Android;

public class WelcomePage
{
    protected AndroidDriver driver;

    public WelcomePage(AndroidDriver driver)
    {
        this.driver = driver;
    }

    protected IWebElement WelcomePageId => driver.FindElement(By.Id("00000000-0000-01e4-0000-001200000015"));
    protected IWebElement WelcomePageEntryButton => driver.FindElement(By.Id("00000000-0000-01f5-3b9a-ca4500000015"));
}