using OpenQA.Selenium.Appium.Android;

public class MenuPageActions : MenuPage
{
    private AndroidDriver driver;

    public MenuPageActions(AndroidDriver driver) : base (driver)
    {
        this.driver = driver;
    }

    public void ClickSettingsButton() => SettingsBtn.Click();
}