using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Android;
using System;

public abstract class BaseCommon
{
    protected AndroidDriver driver;

    protected BaseActions baseActions;
    protected InsertOtpPageActions insertOtpPageActions;
    protected LoginPageActions loginPageActions;
    protected SettingsPageActions settingsPageActions;
    protected SplashPromotionActions splashPromotionActions;
    protected WelcomePageActions welcomePageActions;
    protected HomePageActions homePageActions;
    protected MenuPageActions menuPageActions;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        AppiumOptions options = new AppiumOptions();
        options.PlatformName = "Android";
        options.DeviceName = "Android";
        options.AutomationName = "UiAutomator2";
        options.AddAdditionalAppiumOption("noReset", true);

        driver = new AndroidDriver(new Uri("http://127.0.0.1:4723"), options);
        driver.ActivateApp("com.ideomobile.maccabi");

        baseActions = new BaseActions(driver);
        insertOtpPageActions = new InsertOtpPageActions(driver);
        loginPageActions = new LoginPageActions(driver);
        settingsPageActions = new SettingsPageActions(driver);
        splashPromotionActions = new SplashPromotionActions(driver);
        welcomePageActions = new WelcomePageActions(driver);
        homePageActions = new HomePageActions(driver);
        menuPageActions = new MenuPageActions(driver);
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        driver.Quit();
    }
}