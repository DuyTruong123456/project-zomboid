// Run with swift Tests/LightCheck.swift from the project root after the Play Mode suite.
// Measure displayed image luma in the fixed Bell House comparison camera.
import AppKit
func luma(_ name:String, _ box:(Int,Int,Int,Int)) -> Double {
    let url=URL(fileURLWithPath:"Builds/VisualChecks/"+name+".jpg")
    let data=try! Data(contentsOf:url)
    let bitmap=NSBitmapImageRep(data:data)!
    precondition(bitmap.pixelsWide==1440 && bitmap.pixelsHigh==900)
    var sum=0.0, count=0.0
    for y in stride(from:box.1,to:box.3,by:3) {
        for x in stride(from:box.0,to:box.2,by:3) {
            let c=bitmap.colorAt(x:x,y:y)!.usingColorSpace(.sRGB)!
            sum += Double(c.redComponent*0.2126+c.greenComponent*0.7152+c.blueComponent*0.0722)*255
            count+=1
        }
    }
    return sum/count
}
let spot=(505,363,600,416), floor=(624,457,705,521), edge=(1160,325,1380,530)
for name in ["BellNight","BellTorch"] {
    print(name,String(format:"beam patch %.1f, nearby floor %.1f, far edge %.1f (0-255)",luma(name,spot),luma(name,floor),luma(name,edge)))
}
