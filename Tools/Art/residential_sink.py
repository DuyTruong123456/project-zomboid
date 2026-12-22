"""Original residential sink cabinet with real visible recessed bowl and drain.
Decorative game geometry, original water mechanics stay authoritative."""
from pathlib import Path
from mathutils import Vector
exec(Path(__file__).with_name("medical_equipment.py").read_text().split('export("MedicalHeadwall"')[0])
P.update({"ResidenceKitchenCabinet":(.43,.36,.29,1),"ResidenceApplianceSteel":(.54,.57,.56,1),
          "ResidenceApplianceTrim":(.27,.29,.28,1),"ResidenceChillerLiner":(.81,.82,.77,1)})
cab="ResidenceKitchenCabinet";steel="ResidenceApplianceSteel";trim="ResidenceApplianceTrim";liner="ResidenceChillerLiner"
def vertical(name,x,y,z,r,length,m):
    o=roundpart(x,y,z,r,length,m);o.name=name;mat(m);return o
def visual_rod(name,a,b,r,m):
    a=Vector(a);b=Vector(b);c=(a+b)/2;o=vertical(name,*c,r,(b-a).length,m)
    o.rotation_euler=(b-a).to_track_quat('Z','Y').to_euler()
def sink():
    B("Cabinet side and base",0,0,.433,.95,.67,.864,cab,.016)
    B("Recessed plinth",0,-.294,.043,.90,.081,.086,trim,.006)
    for x in (-.238,.238):
        B("Inset kitchen panel",x,-.340,.45,.440,.036,.68,cab,.012)
        B("Door edging inset",x,-.367,.45,.386,.018,.60,liner,.008)
        B("Painted center",x,-.378,.45,.351,.012,.565,cab,.005)
        B("Worn pull",x,-.408,.67,.156,.039,.034,steel,.005)
    # Open stainless counter ring. Real bowl geometry is visible beneath.
    for x in (-.416,.416): B("Counter side strip",x,0,.968,.198,.76,.062,steel,.009)
    for y in (-.286,.286): B("Counter front back strip",0,y,.968,.635,.188,.062,steel,.009)
    for x in (-.30,.30):
        o=B("Sloped bowl side",x,0,.944,.031,.391,.102,steel,.004);o.rotation_euler.y=x/.30*.21
    for y in (-.182,.182):
        o=B("Sloped bowl front back",0,y,.944,.582,.028,.102,steel,.004);o.rotation_euler.x=-y/.182*.24
    B("Recessed bowl floor",0,0,.887,.574,.338,.025,steel,.007)
    vertical("Drain rim",0,-.008,.902,.046,.013,steel)
    vertical("Dark drain face",0,-.008,.910,.033,.008,trim)
    for x,y in ((.018,0),(-.018,0),(0,.018),(0,-.018),(0,0)):
        vertical("Drain opening mark",x,y-.008,.915,.004,.003,steel)
    # Fixed cosmetic tap with outlet aligned to the renderer's own measured
    # anchor; no separate physical plumbing or resource construction.
    vertical("Tap mount",0,.247,1.015,.046,.039,steel)
    visual_rod("Upright tap", (0,.235,1.026),(0,.235,1.254),.029,steel)
    visual_rod("Bent spout", (0,.235,1.254),(0,-.008,1.254),.027,steel)
    visual_rod("Downward outlet", (0,-.008,1.254),(0,-.008,1.214),.026,steel)
    for x in (-.106,.106):
        vertical("Handle base",x,.247,1.018,.037,.035,steel)
        B("Worn cross handle",x,.247,1.056,.090,.026,.031,steel,.005)
    B("Counter rear splash edge",0,.355,1.030,.96,.022,.080,steel,.005)
export("ResidenceKitchenSink",lambda:centered(sink),[(1.02,1.04),(.78,.82),(1.27,1.29)],[cab,steel,trim,liner],6000)
