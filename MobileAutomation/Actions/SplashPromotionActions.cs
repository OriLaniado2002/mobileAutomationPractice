using OpenQA.Selenium.Appium.Android;

public class SplashPromotionActions : SplashPromotionPage
{
    protected AndroidDriver driver;

    public SplashPromotionActions(AndroidDriver driver) : base (driver)
    {
        this.driver = driver;
    }

    public void ClickPromotionEntryButton()
    {
        splashPromotionEntryButton.Click();
    }
}