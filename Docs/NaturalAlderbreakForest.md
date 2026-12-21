# Natural Alderbreak forest visual pass
Actual WinterForestLightFrostVI reference showed uniform polygon cones, rock-like birch blobs, floating dark bark cubes and smooth tan ribbons. This pass replaces those render-only approximations, preserving the existing 75 authored trees, every trunk transform/radius/yaw, real world obstacles, trail centerlines, actual pond/shore/boardwalk, wildlife and forage, seasonal ground frost and original canopy hide/sway lifecycle.

## Cedar
The already credited Poly Haven pine_sapling_small FBX contains 7,800 triangles: 41 original trunk triangles in slot 0 and 7,759 actual foliage/branch/needle triangles in slot 1. Import is kept readable solely for the original foliage slot. One shared extracted full source foliage mesh preserves original UVs, normals and triangles (excluding the actual sapling trunk), normalized into the previous cedar canopy envelope. Two shared genuine-source geometry LODs select the largest original branch/needle triangles plus deterministic distributed original smaller faces, capped at 2,200 and 1,100 triangles. At most 12 nearest visible cedars get full geometry within 18m; economy uses 1,100 triangles for all. Existing root hide below 2.72m, original tree sway and source foliage texture/normal remain. No new colliders or actor spawning. LOD mesh swaps use fixed arrays, no per-frame collections or material clones. Original far cones only serve as fallback if the credited model is unavailable; native verification explicitly requires actual source foliage.

## Birch and trunks
Three shared deterministic crown meshes replace rock-like broadleaf clusters with 192 irregular oriented, bent actual photographic alpha-leaf cards supported by small real 3D twigs. Original Poly Haven PH_weed_plant_02_0 diffuse, authored alpha and normal are reused with cropped exact green/russet leaf UV islands; this is a source-derived broadleaf interpretation, not a botanically exact scanned birch. Cedar/dead trunk original bark diffuse/normal and actual original trunk geometry retain dimensions and obstacle. Birch receives a pale source-grain bark derivation with weathered horizontal lenticels instead of floating geometric flecks; source bark normal is retained at restrained strength.

## Trailing ground
Actual original leafy-grass photographic texture recolored gently toward dry brown packed ground, preserving photographed earth, twigs and leaves. Actual trail segment and corner world UVs match, ragged visual edges only retreat inside previous .71m footprint, source normal is reused. Existing ground leaf-duff uses the original real leafy texture. Original grass seasonal frost remains exactly existing game logic, and no path geometry changes collision/passability. Two small 512px generated albedos, both created from in-repo source by own Tools/Art/woodland_surface_detail.py (no downloads). Existing credited source assets are retained.

## Source audit

```
woodland_birch_bark source 5c76836b01c3536fa0e24207b67bf4f3315b53ebe2b4ecc6f08dfcf3f8d74929 output 8dba026d66d66c533c3d9b668bcc863f96b0e28f6a2e9a5c1868e0e6f13639f5 p05/50/95 [143.81 168.77 189.41]
woodland_packed_trail source cfa40bc9d9417d1852db8753a8d5917f110c40101179f63543c382e39bc05e4a output 500d0caedc96bba4e4a7658ea6c417fe6362a7f1bf9be683a00fd8656ecfe79a p05/50/95 [ 74.99 110.5  150.25]
7fb526d46d132ad5073cf88b8176562457b9919acdddeb9a014dc2dd24aa43e1  Assets/_Project/Resources/Art/Models/pine_sapling_small.fbx
GEOMETRY [407263327, b'Mesh\x00\x01Geometry', b'Mesh']
verts 30751 bounds [-39.36027884  -0.11941281 -36.3783896 ] [ 39.39144313 129.90232706  36.24290228] polygons 7800
materials by polygon (array([0, 1], dtype=int32), array([  41, 7759]))
slot 0 verts 46 triangles 41 bounds [ -4.48774099  -0.11941281 -17.61667132] [ 18.46957356 110.67333221  22.60141671]
slot 1 verts 18500 triangles 7759 bounds [-39.36027884  23.70878756 -36.3783896 ] [ 39.2157048  129.50396538  36.24290228]
MATERIAL [380553081, b'PH_pine_sapling_small_0\x00\x01Material', b'']
MATERIAL [165603228, b'PH_pine_sapling_small_1\x00\x01Material', b'']
```

## Verification
Full direct simulation passed: 75 original trees, unchanged trunk radii and trail clearance, deterministic source detail caps/old cutaway, all existing county interaction and supply-run checks. Modern Unity runtime plus focused Native-ready PlayMode test compile passed. NaturalForestSceneTests verifies exact imported foliage submesh counts, original source texture slots/actual leaf atlas, genuine geometry bounds/UV/tangents, all tree positions/radii, original trail bounds, actual near/full/economy switches and original scene retirement. Native standalone -naturalForestSmoke captures NaturalForestSummerDawn, NaturalForestWinterLightFrostVI (same authored viewpoint/conditions as original screenshot), NaturalForestMidday and NaturalForestEconomy. Actual native screenshots and performance acceptance are pending integration; confirm natural branch silhouettes, no crown clipping/obscuring play, no texture seams on path, and smooth turn/view.
