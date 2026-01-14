using OpenQA.Selenium.Appium.Android;
using OpenQA.Selenium;
using NUnit.Framework;

public class HomePageActions : HomePage
{
    protected AndroidDriver driver;
    private BaseActions baseActions;

    public HomePageActions(AndroidDriver driver) : base (driver)
    {
        this.driver = driver;
        baseActions = new BaseActions(driver);
    }

    public void ClickFirstLoginWalkthroughSkipButton()
    {
        FirstLoginWalkthroughSkipButton.Click();
    }

    public bool IsFirstLoginWalkthroughScreenTextDisplayed()
    {
        try
        {
            baseActions.ExplicitWaitByAccessibilityId("שנראה יחד את כל מה שהתחדש?");
            return FirstLoginWalkthroughScreenElement.Displayed;
        }
        catch (WebDriverTimeoutException)
        {
            return false;
        }
    }

    public bool IsHomepageFooterButtonDisplayed()
    {
        try
        {
            baseActions.ExplicitWaitByAccessibilityId("דף הבית\nכרטיסייה 1 מתוך 5");
            return HomepageFooterBtn.Displayed;
        }
        catch (WebDriverTimeoutException)
        {
            return false;
        }
    }

    public void SkipFirstLoginWalkthroughIfDisplayed()
    {
        if (IsFirstLoginWalkthroughScreenTextDisplayed())
        {
            ClickFirstLoginWalkthroughSkipButton();
        }
        else
        {
            Assert.Pass();
        }
    }

    public void ClickHomepageFooterButton() => HomepageFooterBtn.Click();

    public void ClickMedicalFileFooterButton() => MedicalFileFooterBtn.Click();

    public void ClickAllActionsFooterButton() => AllActionsFooterBtn.Click();

    public void ClickSearchFooterButton() => SearchFooterBtn.Click();

    public void ClickMenuFooterButton() => MenuFooterBtn.Click();
}