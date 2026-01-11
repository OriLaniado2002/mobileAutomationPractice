using OpenQA.Selenium.Appium.Android;
using OpenQA.Selenium;

public class SplashPromotionPage
{
    protected AndroidDriver driver;

    public SplashPromotionPage(AndroidDriver driver)
    {
        this.driver = driver;
    }

    protected string splashPromotionTitle => driver.FindElement(By.Id("00000000-0000-0026-0000-000800000015")).Text;
    protected string splashPromotionSubtitle => driver.FindElement(By.Id("00000000-0000-0026-0000-000900000015")).Text;
    protected IWebElement splashPromotionEntryButton => driver.FindElement(By.XPath("//android.widget.Button"));
}