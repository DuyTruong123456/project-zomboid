using Greywood;
using NUnit.Framework;
public sealed class CompanionAlertTests
{
    [Test] public void ContextualFollowerWarnings()=>CompanionAlertChecks.Run();
    [Test] public void BilingualWarningLabels()
    {
        Assert.AreEqual("Linh • Có xác sống sau góc khuất",FieldLocalization.Translate("Linh • Infected around the corner",true));
        Assert.AreEqual("Linh • Ta nên rút lui",FieldLocalization.Translate("Linh • We should fall back",true));
        Assert.AreEqual("Linh • Bạn nên uống chút nước",FieldLocalization.Translate("Linh • You should drink some water",true));
        Assert.AreEqual("Linh • Bạn cần cầm máu",FieldLocalization.Translate("Linh • You need to stop that bleeding",true));
    }
}
