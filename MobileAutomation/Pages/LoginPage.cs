using OpenQA.Selenium.Appium.Android;
using OpenQA.Selenium;

public class LoginPage : Users
{
    private AndroidDriver driver;

    public LoginPage(AndroidDriver driver) : base(driver)
    {
        this.driver = driver;
    }

    public IWebElement FingerPrintLoginPopup => driver.FindElement(By.Id("00000000-0000-01f7-ffff-ffff00000050"));
    public IWebElement FingerPrintLoginYesButton => driver.FindElement(By.Id("00000000-0000-01f7-ffff-ffff00000056"));
    public IWebElement FingerPrintLoginNoButton => driver.FindElement(By.Id("00000000-0000-01f7-ffff-ffff00000054"));

    public IWebElement BackButton => driver.FindElement(By.Id("00000000-0000-01f6-3b9a-ca4c00000023"));
    public IWebElement LoginTabOTP => driver.FindElement(By.Id("00000000-0000-01f6-ffff-ffff00000028"));
    public IWebElement LoginTabBiometric => driver.FindElement(By.Id("00000000-0000-01f6-ffff-ffff0000002e"));
    public IWebElement UserIdTextField => driver.FindElement(By.Id("com.ideomobile.maccabi:id/et_id_input"));
    public IWebElement UsePassportForLoginButton => driver.FindElement(By.Id("00000000-0000-01f6-ffff-ffff0000003f"));

    public IWebElement SendCodeViaSMS => driver.FindElement(By.XPath("//android.view.View[@resource-id='stickyButtonPrimary']/android.widget.Button"));
    public IWebElement SendCodeViaPhoneCall => driver.FindElement(By.Id("00000000-0000-01f6-3b9a-ca5c00000044"));

    public IWebElement PopupMessages1 => driver.FindElement(By.Id("00000000-0000-01e6-0000-00110000001d"));
    public IWebElement PopupMessage1CloseButton => driver.FindElement(By.XPath("//android.view.ViewGroup/android.view.View/android.view.View/android.view.View/android.view.View[1]/android.widget.Button"));

    public IWebElement PopupMessages2 => driver.FindElement(By.Id("00000000-0000-0217-ffff-ffff00000015"));
    public IWebElement PopupMessage2CloseButton => driver.FindElement(By.XPath("00000000-0000-0217-ffff-ffff00000016"));
}
