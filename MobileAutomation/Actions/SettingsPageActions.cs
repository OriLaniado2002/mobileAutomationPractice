using OpenQA.Selenium.Appium.Android;
using OpenQA.Selenium.Appium;

public class SettingsPageActions : SettingsPage
{
    private AndroidDriver driver;

    public SettingsPageActions(AndroidDriver driver) : base (driver)
    {
        this.driver = driver;
    }

    public void ClickSettingsPageBackButton() => SettingsPageBackBtn.Click();
}