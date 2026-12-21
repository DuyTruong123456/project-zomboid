"""Own source-morph alignment helper. Keep healthy existing rig, crown and neck.
The true source gender morph changes total height by ~90mm. Remove its actual
eye centroid translation before applying head-local facial shape, not the
skeletal height change. One common mask for skin, eyebrows and eyeballs.
"""
from mathutils import Vector

ADULT_SHAPE="Face_AdultSoft"
ADULT_SOURCE={"gender_male":.30,"gender_female":.65,"muscle_max":.28}
BASE={"gender_male":.95,"muscle_max":.28}

def eye_centroid_offset(b,eyes):
    def sample(fit):
        for k in list(eyes.data.shape_keys.key_blocks):k.value=fit.get(k.name,0)
        b.context.view_layer.update()
        k=eyes.shape_key_add(name="centroid",from_mix=True)
        points=[v.co.copy() for v in k.data];eyes.shape_key_remove(k)
        return points
    original=sample(BASE);target=sample(ADULT_SOURCE)
    offset=sum((v-u for u,v in zip(original,target)),Vector((0,0,0)))/len(original)
    print("ADULT EYE ALIGNMENT",tuple(offset))
    return offset

def smooth(t):
    t=max(0,min(1,t));return t*t*(3-2*t)

def adult_head_point(dry,source,offset):
    # Fade out across collar-bearing lower neck and rear cranium. Preserve
    # crown above 1.70 and all skin covered by unchanged shoulder garments.
    head=smooth((dry.z-1.44)/.085)*smooth((1.70-dry.z)/.048)*smooth((.04-dry.y)/.10)
    head*=max(smooth((dry.z-1.48)/.045),smooth((-dry.y-.085)/.06))
    return dry+(source-offset-dry)*head
