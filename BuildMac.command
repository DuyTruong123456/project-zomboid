#!/bin/zsh
set -eu
cd "$(dirname "$0")"
mkdir -p Builds
/Applications/Unity/Hub/Editor/6000.3.31f1/Unity.app/Contents/MacOS/Unity -batchmode -quit -projectPath "$PWD" -buildTarget StandaloneOSX -executeMethod MacBuild.Build -logFile "$PWD/Builds/Build.log"
