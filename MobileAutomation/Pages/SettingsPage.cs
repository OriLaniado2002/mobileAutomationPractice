using OpenQA.Selenium.Appium.Android;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium;

public class SettingsPage
{
    protected AndroidDriver driver;

    public SettingsPage(AndroidDriver driver)
    {
        this.driver = driver;
    }

    public IWebElement SettingsPageBackBtn => driver.FindElement(By.XPath("//android.widget.Button"));
}