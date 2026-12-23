using System;using System.Linq;using System.Globalization;using Greywood;
public static class WorldGeographyInventory
{
 public static void Main(){
  CultureInfo.CurrentCulture=CultureInfo.InvariantCulture;
  var g=new Expedition();
  Console.WriteLine("id\tname\tx\tz\thalfW\thalfD\tplan\tzone\tfloors\taboveId\tdoorX\tdoorZ\tstreetGap\tfrontGap\tfixtures\tpanel\tparking");
  foreach(var p in g.parcels.Prepend(g.shelter).OrderBy(p=>p.id)){
   var door=p.Find(Fixture.Door);
   float gap=Math.Min(County.RoadsX.Min(a=>Math.Abs(a-p.x))-p.w,County.RoadsZ.Min(a=>Math.Abs(a-p.z))-p.d);
   string dx=door==null?"":door.X.ToString("F2"),dz=door==null?"":door.Z.ToString("F2");
   float front=door==null?-1:County.StreetDistance(door.X,door.Z)-County.StreetHalfWidth;
   Console.WriteLine($"{p.id}\t{p.name}\t{p.x:F2}\t{p.z:F2}\t{p.w:F2}\t{p.d:F2}\t{p.plan}\t{p.zone}\t{(p.above==null?1:p.above.Elevation>0?2:1)}\t{p.above?.id??0}\t{dx}\t{dz}\t{gap:F2}\t{front:F2}\t{p.items.Count+(p.above?.items.Count??0)}\t{p.Find(Fixture.Panel)!=null}\t{p.Parking}");
  }
 }
}
