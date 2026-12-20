using System;
namespace Greywood
{
    [Serializable] public sealed class VehicleDefinition
    {
        public string name;
        public float width,length,mass,power,top,brake,steer,wheelbase,tank,burn,grip,armor,pitch;
        public int storage,seats;
        internal static VehicleDefinition FireEngine()=>new(){name="Greywood • Fire engine",width=2.34f,length=5.58f,
            mass=4850,power=3.7f,top=17,brake=7.4f,steer=.47f,wheelbase=3.5f,tank=84,burn=.096f,grip=.85f,armor=2.35f,pitch=.69f,storage=72,seats=4};
        public static VehicleDefinition[] Types={
            new(){name="Alder  •  Sedan",width=1.8f,length=4.2f,mass=1290,power=4.6f,top=24,brake=9,steer=.59f,wheelbase=2.56f,tank=42,burn=.041f,grip=.63f,armor=1,pitch=1,storage=26,seats=4},
            new(){name="Summit  •  SUV",width=1.96f,length=4.65f,mass=2140,power=3.95f,top=21,brake=7.9f,steer=.52f,wheelbase=2.87f,tank=68,burn=.068f,grip=.91f,armor=1.52f,pitch=.79f,storage=54,seats=5},FireEngine()
        };
    }
#if UNITY_5_3_OR_NEWER
    [UnityEngine.CreateAssetMenu(menuName="Greywood/Vehicle catalog")]
    public sealed class VehicleCatalog:UnityEngine.ScriptableObject
    {
        public VehicleDefinition[] models;
        [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Install()
        {
            var catalog=UnityEngine.Resources.Load<VehicleCatalog>("MotorPool");
            if(!catalog || catalog.models==null || catalog.models.Length<2)return;
            var types=(VehicleDefinition[])catalog.models.Clone();
            if(types.Length==2){Array.Resize(ref types,3);types[2]=VehicleDefinition.FireEngine();}
            VehicleDefinition.Types=types;
        }
    }
#endif
}
