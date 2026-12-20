#!/bin/zsh
set -eu
cd "$(dirname "$0")"
mkdir -p Builds
target=Device
if [[ ${1:-} == simulator ]]; then target=Simulator; fi
/Applications/Unity/Hub/Editor/6000.3.31f1/Unity.app/Contents/MacOS/Unity -batchmode -quit -projectPath "$PWD" -buildTarget iOS -executeMethod "AppleBuild.$target" -logFile "$PWD/Builds/iOS$target.log"
if [[ $target == Simulator ]]; then
 xcodebuild -project Builds/iOSSimulator/Unity-iPhone.xcodeproj -scheme Unity-iPhone -configuration Debug -sdk iphonesimulator -destination 'generic/platform=iOS Simulator' -derivedDataPath Builds/Derived -jobs 5 ONLY_ACTIVE_ARCH=YES ARCHS=arm64 CODE_SIGNING_ALLOWED=NO > Builds/Xcode.log 2>&1
fi
