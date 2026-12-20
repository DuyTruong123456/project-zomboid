from pathlib import Path
exec(Path(__file__).with_name('architecture.py').read_text().split('for win in')[0])
B=box;C=roundpart
white='Enamel';steel='Steel';dark='Rubber';wood='Door';gold='Brass';glass='Glass'
def legs(w,d,h):
 for x in [-w/2+.07,w/2-.07]:
  for y in [-d/2+.07,d/2-.07]:B(x,y,h/2,.065,.065,h,oak)
def panel(w,h,m):
 B(0,0,h/2,w,.055,h,m,.017);B(w*.37,-.057,h*.58,.035,.058,h*.28,gold)
for n,h,w,m in [('Chiller',1.85,.9,white),('Cupboard',1,.93,wood),('Armoire',1.88,1.15,oak),('Range',.92,.84,steel),('Micro',.44,.69,white)]:
 for s in [-1,1]:B(s*(w/2-.031),0,h/2,.062,.65,h,m)
 B(0,.29,h/2,w,.073,h,m)
 for z in [.046,h-.039]+([h*.38,h*.66] if n in ['Chiller','Cupboard'] else []):B(0,0,z,w,.64,.059,m)
 if n=='Range':
  for s in [-1,1]:
   for a in [-1,1]:C(s*.2,a*.15,h,.118,.019,dark)
 if n=='Armoire':
  B(0,0,1.62,w,.04,.04,steel)
  for i in range(6):B(-.39+i*.152,0,1.13,.12,.41,.97,['Sage','Grip','Lake'][i%3],.06)
 finish(n);panel(w,h,m)
 if n in ['Micro','Range']:B(-.055,-.034,h*.5,w*.64,.019,h*.57,glass)
 if n=='Chiller':B(0,-.032,1.24,w,.015,.014,dark)
 finish(n+'Door')
B(0,0,.46,.95,.67,.92,wood)
B(0,0,.936,1.03,.76,.072,steel);B(0,-.06,.975,.67,.38,.013,dark)
C(0,.234,1.1,.035,.29,steel);B(0,.13,1.238,.06,.27,.046,steel);finish('Basin')
B(0,0,.38,.7,.6,.76,oak);B(0,0,.79,.78,.68,.071,wood);finish('Chest')
B(0,0,.115,.68,.46,.23,wood);B(0,-.267,.126,.214,.06,.04,gold);finish('Drawer')
legs(.53,.54,.49);B(0,0,.49,.53,.54,.084,wood)
for i in range(-2,3):B(i*.114,.225,.76,.061,.054,.53,wood)
B(0,.225,1.04,.54,.07,.082,wood);finish('Chair')
for i in range(12):B((i-5.5)*.082,math.sin(i*2)*.048,.76,.111,.064,1.52,'Rug',.015)
finish('Drape')
B(0,0,.074,.51,.3,.08,dark);B(0,0,.198,.14,.11,.27,dark);B(0,0,.514,1.15,.13,.72,dark,.029);B(0,-.068,.52,1.076,.016,.615,glass);finish('Monitor')
B(0,0,.45,.76,.63,.9,white);B(0,-.315,.795,.676,.025,.11,steel)
for r,z,m in [(.26,-.34,steel),(.214,-.362,glass)]:
 o=C(0,z,.41,r,.05,m);o.rotation_euler.x=math.pi/2
finish('Washer')
B(0,0,.247,.77,.65,.49,white);C(0,0,.495,.31,.045,steel);C(0,0,.518,.24,.015,dark);B(0,.264,.644,.68,.16,.65,white);finish('Porcelain')
B(0,0,.257,1.75,.78,.51,white,.1);B(0,0,.51,1.54,.61,.024,glass);C(.72,0,.65,.027,.39,steel);finish('Bath')
B(0,0,.022,.89,.88,.048,white);B(0,.397,1,.86,.066,2,glass);C(0,.32,1.03,.03,2,steel);B(0,.15,2,.078,.36,.078,steel);C(0,0,1.96,.14,.055,steel);finish('Shower')
C(0,0,.045,.24,.09,dark);C(0,0,.81,.025,1.55,gold);C(0,0,1.55,.26,.41,white);finish('Lamp')
B(0,0,.352,.57,.15,.704,steel)
for i in range(3):
 for s in [-1,1]:B(s*.118,-.091,.145+i*.18,.137,.062,.087,dark)
finish('Fusebox')
for n in ['Mirror','Pane']:
 B(0,0,.58,1.43,.041,1.16,glass)
 for s in [-1,1]:B(s*.73,0,.58,.055,.078,1.24,white);B(0,0,.58+s*.6,1.51,.078,.055,white)
 if n=='Pane':B(0,0,.58,.05,.084,1.2,white)
 finish(n)
B(0,0,.43,1.8,.7,.86,wood);B(0,0,.91,2,.84,.11,oak);finish('Bench')
for i in [-1,1]:B(0,i*2,3.38,8.66,4.65,.14,'Trim',.015).rotation_euler.x=-i*.31
for j in range(19):
 for i in [-1,1]:B(-4.14+j*.46,i*2,3.46,.043,4.65,.052,iron).rotation_euler.x=-i*.31
finish('Roof')
for radius,depth,mat in [(.203,.05,wood),(.178,.059,white)]:
 o=C(0,0,.218,radius,depth,mat);o.rotation_euler.x=math.pi/2
for i in range(12):
 a=i*math.pi/6
 B(.142*math.sin(a),-.032,.218+.142*math.cos(a),.013,.008,.032,dark,roll=a)
B(-.028,-.042,.256,.012,.008,.108,dark,roll=-.66);B(.052,-.048,.243,.011,.008,.136,dark,roll=1.1)
finish('Timepiece')
B(0,0,.046,.27,.178,.084,dark,.026)
for i in [-1,0,1]:
 for j in range(3):B(.038*i,-.068+j*.029,.091,.032,.023,.012,white)
B(0,.043,.134,.243,.048,.045,dark,.021)
for i in [-1,1]:B(i*.115,.043,.12,.056,.077,.072,dark,.021)
finish('Telephone')
for j in [-1,0,1]:
 B(j*.59,0,.31,.583,.86,.291,'Rug',.083);B(j*.59,.35,.61,.58,.258,.732,'Rug',.09)
for i in [-1,1]:
 B(i*.96,0,.393,.157,.881,.588,'Rug',.056)
 for j in [-1,1]:B(i*.91,j*.35,.08,.092,.089,.159,wood)
finish('Couch')
B(0,0,.354,.84,.86,.69,wood);B(0,0,.72,.94,.94,.064,oak)
for i in range(6):
 B(-.36+i*.145,-.433,.35,.012,.018,.65,oak)
finish('Shipping')
