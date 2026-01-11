using OpenQA.Selenium.Appium.Android;

public class WelcomePageActions : WelcomePage
{
    private BaseActions baseActions;

    protected AndroidDriver driver;

    public WelcomePageActions(AndroidDriver driver) : base (driver)
    {
        baseActions = new BaseActions(driver);
        this.driver = driver;
    }

    public void WaitForWelcomeScreenToDisplay()
    {
        baseActions.ExplicitWaitById("00000000-0000-01f5-0000-001200000015");
    }

    public bool IsWelcomePageDisplayed()
    {
        return WelcomePageId.Displayed;
    }

    public void ClickWelcomePageEntryButton()
    {
        WelcomePageEntryButton.Click();
    }
}