#!/bin/zsh
set -eu
cd "$(dirname "$0")/.."
mkdir -p Builds
/Applications/Unity/Hub/Editor/6000.3.31f1/Unity.app/Contents/MacOS/Unity -batchmode -projectPath "$PWD" -buildTarget StandaloneOSX -runTests -testPlatform PlayMode -testResults "$PWD/Builds/PlayMode.xml" -logFile "$PWD/Builds/PlayMode.log"
