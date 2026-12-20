#!/bin/zsh
set -eu
cd "$(dirname "$0")/.."
mkdir -p Builds
for mode in EditMode PlayMode; do
 /Applications/Unity/Hub/Editor/6000.3.31f1/Unity.app/Contents/MacOS/Unity -batchmode -projectPath "$PWD" -buildTarget StandaloneOSX -runTests -testPlatform "$mode" -testResults "$PWD/Builds/$mode.xml" -logFile "$PWD/Builds/$mode.log"
done
