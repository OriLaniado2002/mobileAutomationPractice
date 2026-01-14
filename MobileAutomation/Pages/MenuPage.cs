using OpenQA.Selenium.Appium.Android;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Android;

public class MenuPage
{
    protected AndroidDriver driver;

    public MenuPage(AndroidDriver driver)
    {
        this.driver = driver;
    }

    public IWebElement SettingsBtn => driver.FindElement(MobileBy.AccessibilityId("הגדרות החשבון"));
}