"""Original ordinary public-building luminaires for authentic circuit-linked room lighting."""
from pathlib import Path
exec(Path(__file__).with_name("medical_equipment.py").read_text().split('export("MedicalHeadwall"')[0])
P.update({"PublicLightSteel":(.47,.51,.49,1),"PublicLightShell":(.72,.73,.65,1),"PublicLightDark":(.20,.24,.24,1),"PublicLightDiffuser":(.79,.86,.82,1),"PublicLightWarm":(.84,.73,.53,1),"PublicLightBrass":(.48,.36,.22,1)})
def strip():
 B("Mounting plate",0,.065,.073,.99,.07,.146,"PublicLightSteel",.007)
 B("Molded fluorescent housing",0,.004,.082,.96,.20,.16,"PublicLightShell",.019)
 B("Inset frosted tube lens",0,-.095,.082,.875,.041,.119,"PublicLightDiffuser",.016)
 for x in [-.462,.462]:B("End cap",x,-.012,.084,.069,.21,.164,"PublicLightDark",.009)
 B("Upper seam",0,-.086,.161,.88,.014,.016,"PublicLightSteel",.003)
def panel():
 B("Recessed wall mounting face",0,.088,.187,.70,.075,.37,"PublicLightSteel",.008)
 B("Commercial formed frame",0,.008,.188,.72,.178,.376,"PublicLightShell",.022)
 B("Frosted panel lens",0,-.094,.188,.635,.038,.302,"PublicLightDiffuser",.016)
 for z in [.024,.352]:B("Commercial edge trim",0,-.099,z,.68,.041,.028,"PublicLightSteel",.006)
def utility():
 B("Simple industrial mounting rail",0,.066,.095,.68,.07,.19,"PublicLightSteel",.006)
 B("Sealed utility lamp casing",0,-.007,.096,.655,.195,.191,"PublicLightDark",.019)
 B("Recessed frosted utility lens",0,-.107,.096,.58,.043,.129,"PublicLightDiffuser",.013)
 for x in [-.253,0,.253]:B("Simple lens retaining band",x,-.131,.096,.018,.022,.15,"PublicLightSteel",.004)
def theatre():
 B("Wall mount base",0,.089,.201,.285,.063,.402,"PublicLightBrass",.014)
 B("Sconce shaped brass body",0,.024,.211,.32,.152,.397,"PublicLightBrass",.024)
 B("Warm frosted central pane",0,-.073,.213,.254,.058,.332,"PublicLightWarm",.022)
 for x in [-.127,.127]:B("Vertical Deco casing",x,-.089,.213,.027,.061,.346,"PublicLightBrass",.007)
 for z in [.051,.375]:B("Horizontal Deco rim",0,-.081,z,.284,.061,.035,"PublicLightBrass",.008)
export("PublicSchoolStrip",lambda:centered(strip),[(.98,1.01),(.20,.24),(.16,.18)],["PublicLightSteel","PublicLightShell","PublicLightDark","PublicLightDiffuser"],900)
export("PublicShopPanel",lambda:centered(panel),[(.71,.73),(.23,.25),(.37,.38)],["PublicLightSteel","PublicLightShell","PublicLightDiffuser"],900)
export("PublicUtilityLamp",lambda:centered(utility),[(.67,.69),(.24,.27),(.19,.20)],["PublicLightSteel","PublicLightDark","PublicLightDiffuser"],1000)
export("PublicTheatreSconce",lambda:centered(theatre),[(.31,.33),(.22,.26),(.39,.42)],["PublicLightBrass","PublicLightWarm"],1100)
