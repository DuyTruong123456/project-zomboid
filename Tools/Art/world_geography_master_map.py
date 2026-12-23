"""Render the actual model exports produced by WorldGeographyEvidence.cs.
No image/asset generation or Unity access; the map uses exact coordinates.
See Docs/WORLD_GEOGRAPHY_DESIGN.md for preparation.
"""
from pathlib import Path
import argparse
import csv
from collections import Counter, defaultdict
from xml.sax.saxutils import escape

def load(path):
    with path.open() as f:
        return list(csv.DictReader(f, delimiter="\t"))

def main():
    ap=argparse.ArgumentParser()
    ap.add_argument("--exports", type=Path, required=True)
    ap.add_argument("--out", type=Path, required=True)
    args=ap.parse_args()
    out=args.out;out.mkdir(parents=True,exist_ok=True)
    parcels=load(args.exports/"parcels.tsv")
    zones={r["id"]:r for r in load(args.exports/"zoned_parcels.tsv")}
    findings=load(args.exports/"findings.tsv")
    grid=load(args.exports/"sample_grid.tsv")
    region_fields=["forest","farm","village","suburb","urban","city","industry","special"]
    region_names=["Deep forest","Farmland","Village","Suburban","Urban residential","City centre","Industrial","Special infrastructure"]
    colors=[(42,86,64),(150,141,77),(176,152,101),(164,141,115),(138,128,153),(130,115,164),(127,105,87),(84,142,157)]
    color_map=dict(zip(["DeepForest","Farmland","Village","Suburban","UrbanResidential","CityCentre","Industrial","SpecialInfrastructure"],colors))
    def rgb(v):return "#%02x%02x%02x"%v
    def pos(x,z):return 36+(x+240)*1.5,92+(240-z)*1.5
    svg=['<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 1110 880" width="1110" height="880" role="img" aria-labelledby="title desc"><title id="title">Greywood World Geography Master Map</title><desc id="desc">Exact caea28e building footprints and road axes with proposed continuous geographic land-use blending.</desc>',
         '<rect width="1110" height="880" fill="#111918"/>',
         '<text x="36" y="37" font-family="Arial" fill="#eadfc8" font-size="26" font-weight="bold">GREYWOOD · WORLD GEOGRAPHY</text>',
         '<text x="36" y="61" font-family="Arial" fill="#afbfad" font-size="13">Master plan draft • actual caea28e footprints/roads • proposed continuous regional field</text>']
    grouped=defaultdict(list)
    for r in grid:
        weights=[float(r[k]) for k in region_fields]
        c=tuple(int(round(sum(w*v[i] for w,v in zip(weights,colors))/6))*6 for i in range(3))
        px,py=pos(float(r['x'])-2,float(r['z'])+2)
        grouped[c].append(f"M{px:.0f} {py:.0f}h6v6h-6z")
    for c,paths in grouped.items():
        svg.append(f'<path shape-rendering="crispEdges" fill="{rgb(c)}" d="{"".join(paths)}"/>')
    # All axes reflect actual 5m paved street + 1.4m curbs/sidewalks.
    for n in [-210,-150,-96,-60,8,60,96,150,210]:
        px,_=pos(n,0);svg.append(f'<path d="M{px} 92V812" stroke="#d8d4bc" stroke-opacity=".55" stroke-width="2.7"/>')
    for n in [-210,-186,-150,-95,-30,30,95,150,186,210]:
        _,py=pos(0,n);svg.append(f'<path d="M36 {py}H756" stroke="#d8d4bc" stroke-opacity=".55" stroke-width="2.7"/>')
    # Actual water and rail reference from Reedwater/RailYard.
    px,py=pos(-135,63);svg.append(f'<ellipse cx="{px}" cy="{py}" rx="{9.1*1.5}" ry="{7.05*1.5}" fill="#143e63" stroke="#9ed2ce" stroke-width="1.2"/>')
    for x in [-162.4,-158.65]:
        a,b=pos(x,108);c,d=pos(x,141);svg.append(f'<path d="M{a} {b}L{c} {d}" stroke="#222528" stroke-width="2" stroke-dasharray="3 2"/>')
    # Parcel footprints are actual world bounds. High issues have rust outlines.
    high={r["parcelId"] for r in findings if r["severity"]=="High"}
    for p in parcels:
        x,z,w,d=map(float,[p['x'],p['z'],p['halfW'],p['halfD']]);a,b=pos(x-w,z+d)
        stroke='#e6a078' if p['id'] in high else '#d7e0cf'
        svg.append(f'<rect x="{a:.2f}" y="{b:.2f}" width="{3*w:.2f}" height="{3*d:.2f}" fill="#263331" fill-opacity=".84" stroke="{stroke}" stroke-width="{1.4 if p["id"]in high else .6}"><title>{escape(p["id"]+" "+p["name"]+" • "+zones[p["id"]]["dominant"])}</title></rect>')
    # Selected existing anchor labels, not newly invented map objects.
    labels=[(184,43,"AIRFIELD",16,-23),(-174,124,"SAWTOOTH FREIGHT",-35,-18),(-135,63,"REEDWATER",-67,25),(-74,130,"WILDLIFE PARK",10,-26),
            (-180,-69,"FORT ASHFALL",-44,27),(138,-138,"RED CORDON",12,-20),(46,42,"MERCY",12,-23),
            (31,3,"GALLERIA",12,24),(-65,0,"ASH TERRACES",-56,27),(-27,-59,"WILLOW ACADEMY",-92,21),
            (30.5,-72,"BLACKRIDGE",16,23),(0,0,"OLD CORE",-44,-14),(-72,-106,"BRIAR FARMS",-54,24),(-14,-78,"CIVIC SQUARE",-44,-21)]
    for x,z,name,ox,oy in labels:
        a,b=pos(x,z);tx,ty=a+ox,b+oy
        svg.append(f'<path d="M{a:.1f} {b:.1f}L{tx:.1f} {ty-3:.1f}" stroke="#192022" stroke-width="1.3"/><circle cx="{a:.1f}" cy="{b:.1f}" r="2.1" fill="#f0deb8"/><text x="{tx:.1f}" y="{ty:.1f}" font-family="Arial" font-size="9" font-weight="bold" fill="#fff6d7" stroke="#152322" stroke-width="2.3" paint-order="stroke">{escape(name)}</text>')
    svg.append('<rect x="36" y="92" width="720" height="720" fill="none" stroke="#d2c9ab" stroke-width="1.5"/>')
    for x in [-240,-120,0,120,240]:
        a,b=pos(x,-240);svg.append(f'<text x="{a}" y="831" text-anchor="middle" fill="#afbfad" font-size="10" font-family="Arial">{x}</text>')
    for z in [-240,-120,0,120,240]:
        a,b=pos(-240,z);svg.append(f'<text x="29" y="{b+3}" text-anchor="end" fill="#afbfad" font-size="10" font-family="Arial">{z}</text>')
    # Legend / footnote panel
    svg.append('<rect x="784" y="92" width="304" height="720" rx="9" fill="#1d2927"/>')
    svg.append('<text x="810" y="122" font-family="Arial" font-size="15" font-weight="bold" fill="#eadfc8">PROPOSED LAND USE</text>')
    for i,name in enumerate(region_names):
        y=150+29*i;svg.append(f'<rect x="810" y="{y-12}" width="22" height="19" rx="2" fill="{rgb(colors[i])}"/><text x="843" y="{y+2}" font-family="Arial" font-size="13" fill="#e9e3d2">{name}</text>')
    svg.append('<text x="810" y="402" font-family="Arial" font-size="12" fill="#b0c4b7">Colours blend continuously at edges.</text>')
    svg.append('<path d="M810 430H835" stroke="#d8d4bc" stroke-width="3"/><text x="845" y="434" font-family="Arial" font-size="13" fill="#e9e3d2">Existing paved axis</text>')
    svg.append('<rect x="810" y="449" width="22" height="15" fill="#263331" stroke="#d7e0cf"/><text x="845" y="461" font-family="Arial" font-size="13" fill="#e9e3d2">Actual parcel footprint</text>')
    svg.append('<rect x="810" y="477" width="22" height="15" fill="#263331" stroke="#e6a078" stroke-width="2"/><text x="845" y="489" font-family="Arial" font-size="13" fill="#e9e3d2">High-priority review</text>')
    svg.append('<text x="810" y="533" font-family="Arial" font-size="15" font-weight="bold" fill="#eadfc8">KNOWN GEOGRAPHY</text>')
    points=["Woodland / pond to the west","Freight corridor northwest","Historic civic core, market east","Medical / rescue chain northeast","Airfield east, restricted cordon SE","Fort Ashfall southwest"]
    for i,t in enumerate(points):svg.append(f'<text x="810" y="{557+20*i}" font-size="12" font-family="Arial" fill="#b0c4b7">{escape(t)}</text>')
    svg.append('<path d="M825 728V683l-8 15h16z" fill="#eadfc8"/><text x="825" y="673" text-anchor="middle" font-family="Arial" font-size="14" fill="#eadfc8" font-weight="bold">N +Z</text><path d="M884 728h150M884 723v10M1034 723v10" stroke="#eadfc8" stroke-width="2"/><text x="959" y="751" fill="#eadfc8" text-anchor="middle" font-family="Arial" font-size="12">100 game metres</text>')
    svg.append('<text x="36" y="856" font-family="Arial" font-size="11" fill="#b0c4b7">Planning overlay only. No new elevation, road width, building moves, simulated districts or native render sign-off implied.</text></svg>')
    (out/'WORLD_GEOGRAPHY_MASTER_MAP.svg').write_text("\n".join(svg))
    # Joined precise census with planned metadata, retained as TSV.
    with (out/'parcel_inventory.tsv').open('w') as f:
        fields=list(parcels[0])+[k for k in next(iter(zones.values())) if k!='id']
        writer=csv.DictWriter(f,fieldnames=fields,delimiter="\t")
        writer.writeheader()
        for p in parcels:writer.writerow({**p,**zones[p["id"]]})
    for filename in ['findings.tsv','vegetation-evidence.tsv']:
        (out/filename).write_bytes((args.exports/filename).read_bytes())
    print("Map and audit exported",len(parcels),"actual footprints",len(grid),"continuous tiles",Counter(r['severity'] for r in findings))
if __name__=="__main__":main()
