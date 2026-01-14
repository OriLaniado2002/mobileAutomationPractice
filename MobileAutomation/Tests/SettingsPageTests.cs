using NUnit.Framework;

[TestFixture]
[Description("Tests related to the Settings page")]
public class SettingsPageTests : BaseMenuPage
{
    [Test]
    [Description("navigate to settings page and back to home page")]
    public void NavigateToSettingsAndBack()
    {
        homePageActions.ClickMenuFooterButton();
        menuPageActions.ClickSettingsButton();
        settingsPageActions.ClickSettingsPageBackButton();
        baseActions.ExplicitWaitByAccessibilityId("דף הבית\nכרטיסייה 1 מתוך 5");
        homePageActions.ClickHomepageFooterButton();
    }
}