using OpenQA.Selenium.Appium.Android;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium;

public class HomePage
{
    protected AndroidDriver driver;

    public HomePage(AndroidDriver driver)
    {
        this.driver = driver;
    }

    protected IWebElement FirstLoginWalkthroughScreenElement => driver.FindElement(MobileBy.AccessibilityId("שנראה יחד את כל מה שהתחדש?"));
    protected string FirstLoginWalkthroughScreenText => FirstLoginWalkthroughScreenElement.Text;

    protected IWebElement FirstLoginWalkthroughSkipButton => driver.FindElement(MobileBy.AccessibilityId("דלג"));
    
    protected IWebElement HomepageFooterBtn => driver.FindElement(MobileBy.AccessibilityId("דף הבית\nכרטיסייה 1 מתוך 5"));
}