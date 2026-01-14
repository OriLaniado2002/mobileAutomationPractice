using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using OpenQA.Selenium.Appium.Android;
using System;
using OpenQA.Selenium.Appium;

public class BaseActions
{
    protected AndroidDriver driver;

    public BaseActions(AndroidDriver driver)
    {
        this.driver = driver;
    }

    public void ExplicitWaitById(string IdVariable)
    {
        WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        wait.Until(e => e.FindElement(By.Id(IdVariable)).Displayed);
    }

    public void ExplicitWaitForElement(IWebElement element)
    {
        WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        wait.Until(e => element.Displayed);
    }

    public void ExplicitWaitByXPath(string xpathVariable)
    {
        WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        wait.Until(e => e.FindElement(By.XPath(xpathVariable)).Displayed);
    }

    public void ExplicitWaitByAccessibilityId(string accessibilityIdVariable)
    {
        WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        wait.Until(e => e.FindElement(MobileBy.AccessibilityId(accessibilityIdVariable)).Displayed);
    }
}