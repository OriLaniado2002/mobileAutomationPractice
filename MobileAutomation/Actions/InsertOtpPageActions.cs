using OpenQA.Selenium.Appium.Android;

public class InsertOtpPageActions : InsertOtpPage
{
    private AndroidDriver driver;

    public InsertOtpPageActions(AndroidDriver driver) : base (driver)
    {
        this.driver = driver;
    }
}
