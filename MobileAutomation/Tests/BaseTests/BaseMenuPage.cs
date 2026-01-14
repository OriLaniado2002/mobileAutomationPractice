using NUnit.Framework;

public class BaseMenuPage : BaseCommon
{
    [SetUp]
    public void SetUp()
    {
        baseActions.ExplicitWaitByAccessibilityId("תפריט\nכרטיסייה 5 מתוך 5");
    }

    [TearDown]
    public void TearDown()
    {

    }
}