import glob,json,struct,shutil,subprocess
for f in ['grass_medium_01','fern_02','weed_plant_02']:
 url=json.load(open('index/'+f))['Alpha']['1k']['png']['url']
 subprocess.run(['curl','-fsSL',url,'-o','Art/Maps/PH_'+f+'_0_A.png'],check=True)
for gl in glob.glob('*.glb'):
 data=open(gl,'rb').read()
 n=struct.unpack_from('<I',data,12)[0];a=json.loads(data[20:20+n])
 for im in a['images']:
  if im['name'] in ['eyelash','tongue','ccRegions','ccMask']:continue
  view=a['bufferViews'][im['bufferView']]
  start=28+n+view.get('byteOffset',0)
  name=im['name'].replace('_albedo','').replace('_normal','_N')
  open('Art/Maps/'+name+('.png' if 'png' in im['mimeType'] else '.jpg'),'wb').write(data[start:start+view['byteLength']])
for f in glob.glob('tiles/*'):shutil.copy(f,'Art/Maps/')
