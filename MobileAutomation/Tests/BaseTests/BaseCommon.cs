using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Android;
using System;

public class BaseCommon
{
    protected AndroidDriver<AndroidElement> driver;

    [OneTimeSetup]
    public void OneTimeSetup()
    {
        AppiumOptions options = new AppiumOptions();
        options.PlatformName = "Android";
        options.DeviceName = "Android Device";
        options.AutomationName = "UiAutomator2";
        options.AddAdditionalCapability("appPackage", "com.ideomobile.maccabi");
        options.AddAdditionalCapability("appActivity", "com.ideomobile.maccabi.ui.welcomescreen.WelcomeActivity");
        options.AddAdditionalCapability("noReset", true);

        driver = new AndroidDriver<AndroidElement>(new Uri("http://127.0.0.1:4723/wd/hub"), options);
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        driver.Quit();
    }
}