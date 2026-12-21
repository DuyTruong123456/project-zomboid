using System;
using System.IO;
using Greywood;
using NUnit.Framework;
using UnityEngine;
public sealed class ResidentSocialTests
{
    [Test] public void ActualIdlePairConversation()=>ResidentSocialChecks.Run();
    [Test] public void LoadingRetainsActualPositionsButNotTransientConversation()
    {
        var g=ResidentSocialChecks.SocialHome();
        var p=g.camp.people[0];var q=g.camp.people[1];
        for(int i=0;i<200&&!p.socialTalking;i++)g.Step(0,0,false,false,false,.05f);
        Assert.True(p.socialTalking&&q.socialTalking);
        string path=Path.Combine(Application.temporaryCachePath,Guid.NewGuid()+".json");
        try
        {
            Assert.True(SaveSlots.Write(path,g));var copy=SaveSlots.Read(path);Assert.NotNull(copy);
            var a=copy.camp.people[0];var b=copy.camp.people[1];
            Assert.AreEqual(p.x,a.x,.001);Assert.AreEqual(p.z,a.z,.001);Assert.AreEqual(q.x,b.x,.001);Assert.AreEqual(q.z,b.z,.001);
            Assert.AreEqual(Duty.Rest,a.job);Assert.AreEqual(Duty.Rest,b.job);
            Assert.Zero(a.socialBuddy);Assert.Zero(b.socialBuddy);Assert.False(a.socialTalking||b.socialTalking);
            for(int i=0;i<20;i++)copy.Step(0,0,false,false,false,.05f);
            Assert.Zero(a.socialBuddy);Assert.Zero(b.socialBuddy);
        }
        finally{File.Delete(path);}
    }
    [Test] public void VietnameseNamedConversationLabels()
    {
        Assert.AreEqual("Đang trò chuyện • Marcus",FieldLocalization.Translate("Chatting • Marcus",true));
        Assert.AreEqual("Đang đợi trò chuyện • Linh",FieldLocalization.Translate("Waiting to chat • Linh",true));
        Assert.AreEqual("Đang đi trò chuyện • Marcus",FieldLocalization.Translate("Going to chat • Marcus",true));
    }
}
