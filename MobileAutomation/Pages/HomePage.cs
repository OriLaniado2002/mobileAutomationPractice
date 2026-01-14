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
    protected IWebElement MedicalFileFooterBtn => driver.FindElement(MobileBy.AccessibilityId("תיק רפואי\nכרטיסייה 2 מתוך 5"));
    protected IWebElement AllActionsFooterBtn => driver.FindElement(MobileBy.AccessibilityId("כל הפעולות\nכרטיסייה 3 מתוך 5"));
    protected IWebElement SearchFooterBtn => driver.FindElement(MobileBy.AccessibilityId("חיפוש\nכרטיסייה 4 מתוך 5"));
    protected IWebElement MenuFooterBtn => driver.FindElement(MobileBy.AccessibilityId("תפריט\nכרטיסייה 5 מתוך 5"));
}