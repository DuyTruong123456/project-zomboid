"""Original split-reed laundry hamper; separate actual hinge lid, hollow interior.
Reeds are original geometry, not a borrowed commercial asset."""
from pathlib import Path
exec(Path(__file__).with_name('medical_equipment.py').read_text().split('export("MedicalHeadwall"')[0])
P.update({'ResidenceHamperFrame':(.35,.26,.17,1),'ResidenceHamperReedA':(.60,.48,.31,1),'ResidenceHamperReedB':(.45,.34,.22,1),'ResidenceHamperLining':(.48,.45,.38,1)})
frame,a,brown,lining='ResidenceHamperFrame','ResidenceHamperReedA','ResidenceHamperReedB','ResidenceHamperLining'
def basket():
 B('Hollow solid bottom',0,0,.034,.64,.54,.068,frame,.008)
 for side in (-1,1):
  B('Interior side lining',side*.300,0,.328,.022,.51,.55,lining,.005)
  B('Interior end lining',0,side*.250,.328,.588,.022,.55,lining,.005)
  B('Top bound side rim',side*.316,0,.612,.040,.560,.044,frame,.009)
  B('Top bound end rim',0,side*.270,.612,.64,.040,.044,frame,.009)
  for x in (-.31,.31):B('Rounded bound corner',x,side*.261,.319,.045,.048,.574,frame,.012)
  for row in range(12):
   z=.092+row*.0415
   for j in range(8):
    x=-.2625+j*.075
    B('Over-under end reed',x,side*(.278+(.003 if (row+j)%2 else 0)),z,.078,.009,.034,a if (row+j)%2 else brown,0)
   for j in range(7):
    y=-.216+j*.072
    B('Over-under side reed',side*(.328+(.003 if (row+j)%2 else 0)),y,z,.009,.074,.034,brown if (row+j)%2 else a,0)
  for j in range(7):
   x=-.225+j*.075
   B('Vertical end braid',x,side*.289,.321,.010,.009,.526,frame,0)
  for j in range(6):
   y=-.180+j*.072
   B('Vertical side braid',side*.338,y,.321,.009,.011,.526,frame,0)
def lid():
 B('Thin original woven lid substrate',0,0,.018,.671,.578,.036,brown,.012)
 for side in (-1,1):
  B('Bound side edge',side*.317,0,.044,.038,.580,.043,frame,.007)
  B('Bound end edge',0,side*.270,.044,.65,.041,.043,frame,.007)
 for row in range(9):
  for col in range(10):
   B('Diagonal checker weave',-.266+col*.059,-.216+row*.054,.042,.056,.051,.012,a if (col+row)%2 else brown,0)
 B('Raised original finger grip',0,-.173,.074,.16,.036,.031,frame,.009)
export('ResidenceHamper',lambda:centered(basket),[(.68,.70),(.57,.60),(.63,.64)],[frame,a,brown,lining],7000)
export('ResidenceHamperLid',lambda:centered(lid),[(.67,.69),(.58,.59),(.088,.094)],[frame,a,brown],2500)
