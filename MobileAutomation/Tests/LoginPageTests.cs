using NUnit.Framework;

[TestFixture]
[Description("Tests related to login")]
public class LoginPageTests : BaseLoginPage
{
    [Test]
    [Description("pass login with basic user 927")]
    public void PreformSuccessfulLogin()
    {
        baseActions.ExplicitWaitByXPath("//android.widget.Button");
        splashPromotionActions.ClickPromotionEntryButton();
        baseActions.ExplicitWaitById("com.ideomobile.maccabi:id/et_id_input");
        loginPageActions.EnterUserId("927");
        loginPageActions.ClickSendCodeViaSMS();
        homePageActions.SkipFirstLoginWalkthroughIfDisplayed();
        homePageActions.IsHomepageFooterButtonDisplayed();
    }
}