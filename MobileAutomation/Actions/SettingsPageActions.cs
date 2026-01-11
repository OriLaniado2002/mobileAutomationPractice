using OpenQA.Selenium.Appium.Android;

public class SettingsPageActions : SettingsPage
{
    private AndroidDriver driver;

    public SettingsPageActions(AndroidDriver driver) : base (driver)
    {
        this.driver = driver;
    }
}
