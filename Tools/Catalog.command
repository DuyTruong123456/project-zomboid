#!/bin/zsh
set -eu
cd "$(dirname "$0")/.."
/Applications/Unity/Hub/Editor/6000.3.31f1/Unity.app/Contents/MacOS/Unity -batchmode -quit -projectPath "$PWD" -buildTarget StandaloneOSX -executeMethod CatalogBake.Bake -logFile "$PWD/Builds/Catalog.log"
