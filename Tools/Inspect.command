#!/bin/zsh
set -eu
cd "$(dirname "$0")/.."
/Applications/Unity/Hub/Editor/6000.3.31f1/Unity.app/Contents/MacOS/Unity -batchmode -quit -projectPath "$PWD" -buildTarget StandaloneOSX -executeMethod GreywoodImport.Inspect -logFile "$PWD/Builds/Art.log"
