namespace Greywood
{
    public sealed partial class Expedition
    {
        // A local fictional call is a sound emitted at the actual infected,
        // not a broadcast of the survivor's position. Normal acoustic cue
        // weighting, walls, hearing and current-search priority still apply.
        void CallerRelay(Infected caller,float range)
        {
            if(caller.variant!=InfectedVariant.Caller||caller.zooAnimal!=0||caller.crawler||
               caller.Hidden||caller.hp<=0||caller.callDelay>0||range>=9||caller.level!=level)return;
            caller.callDelay=12;
            Sound?.Invoke("caller",caller.x,caller.z);
            foreach(var ally in enemies)
            {
                if(ally==caller||ally.hp<=0||ally.level!=caller.level||!ally.FieldSearch||
                   ally.Hidden||ally.stair.Active||ally.regional.Active||ally.intent==Intent.Hunt||
                   Distance(caller.x,caller.z,ally.x,ally.z)>13)continue;
                HearCue(ally,caller.x,caller.z,13);
            }
        }
    }
}
