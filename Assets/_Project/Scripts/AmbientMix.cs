namespace Greywood
{
    // Presentation only: changes the ambience a player hears, never the AI noise budget.
    public readonly struct AmbientMix
    {
        public readonly float Wind, Rain, Roof, NightLife, Hum, Breath;
        public AmbientMix(float wind,float rain,float roof,float nightLife,float hum,float breath)
        { Wind=wind; Rain=rain; Roof=roof; NightLife=nightLife; Hum=hum; Breath=breath; }
        public static AmbientMix At(Expedition run,bool paused)
        {
            if(run==null || paused)return default;
            bool indoor=run.Indoors, vehicle=run.driver!=0, sheltered=run.RainCover;
            float leak=run.VehicleRainIngress;
            float wind=vehicle?.018f+.07f*leak:indoor?.035f:sheltered?.075f:run.Night?.145f:.115f;
            float rain=run.Raining?(sheltered?.025f+.11f*leak:.17f):0;
            float roof=run.Raining&&sheltered?(vehicle?.11f*(1-.20f*leak):indoor?.068f:.09f):0;
            float life=!run.Raining&&(run.Night||run.Dusk)&&!vehicle?(indoor?.012f:sheltered?.026f:.065f):0;
            float hum=!vehicle&&run.inside?.Power==true?.037f:0;
            float breath=System.Math.Max(0,System.Math.Min(1,1-run.Energy))*.32f;
            return new AmbientMix(wind,rain,roof,life,hum,breath);
        }
    }
}
