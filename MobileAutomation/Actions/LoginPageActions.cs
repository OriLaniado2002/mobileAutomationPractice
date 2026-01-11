using OpenQA.Selenium.Appium.Android;

public class LoginPageActions : LoginPage
{
    protected AndroidDriver driver;

    public LoginPageActions(AndroidDriver driver) : base (driver)
    {
        this.driver = driver;
    }

    public void AcceptFingerprintLogin()
    {
        FingerPrintLoginYesButton.Click();
    }

    public void DeclineFingerprintLogin()
    {
        FingerPrintLoginNoButton.Click();
    }

    public void ClickBackButton()
    {
        BackButton.Click();
    }

    public void ClickOTPTab()
    {
        LoginTabOTP.Click();
    }

    public void ClickBiometricTab()
    {
        LoginTabBiometric.Click();
    }

    public void ClickUserIdTextField()
    {
        UserIdTextField.Click();
    }

    public void EnterUserId(string userId)
    {
        UserIdTextField.SendKeys(userId);
    }

    public void ClickUsePassportForLogin()
    {
        UsePassportForLoginButton.Click();
    }

    public void ClickSendCodeViaSMS()
    {
        SendCodeViaSMS.Click();
    }

    public void ClickSendCodeViaPhoneCall()
    {
        SendCodeViaPhoneCall.Click();
    }
}