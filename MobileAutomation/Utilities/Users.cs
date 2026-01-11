using OpenQA.Selenium.Appium.Android;

public class Users
{
    protected AndroidDriver driver;

    public Users(AndroidDriver driver)
    {
        this.driver = driver;
    } 

    protected string basicUser4242 = "4242";
    protected string basicUser927 = "927";
}