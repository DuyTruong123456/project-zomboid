"""Original muted linen variant from already-credited Poly Haven denim fabric."""
import bpy as b
from pathlib import Path
root=Path(__file__).resolve().parents[2]
source=root/"Assets/_Project/Resources/Art/Maps/denim_fabric.jpg"
out=Path.cwd()/"Art/Maps";out.mkdir(parents=True,exist_ok=True)
image=b.data.images.load(str(source),check_existing=False);image.scale(512,512)
pixels=list(image.pixels[:])
for i in range(0,len(pixels),4):
    lum=.2126*pixels[i]+.7152*pixels[i+1]+.0722*pixels[i+2]
    # The textile is aged off-white, not dark blue denim. Preserve the source
    # weave variation while keeping restrained neutral staining.
    value=.70+.18*lum
    pixels[i:i+4]=[value, value*.98, value*.91, 1]
image.pixels.foreach_set(pixels)
image.filepath_raw=str(out/"medical_linen.png");image.file_format="PNG";image.save()
