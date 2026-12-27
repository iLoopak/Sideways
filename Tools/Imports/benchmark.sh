#!/bin/bash
set -eu
mkdir -p Evidence/Imports Builds/QA/importBench/Evidence/Fleet
dotnet build Tools/Handling --disable-build-servers -p:NuGetAudit=false -v:q
exe="$PWD/Tools/Handling/bin/Debug/net8.0/Handling.dll"
dotnet "$exe" > Evidence/Imports/Handling.txt
cmp Evidence/{Freight,Imports}/Handling.txt
(cd Builds/QA/importBench && dotnet "$exe" fleet) > Evidence/Imports/Fleet.txt
bash Tools/Freight/run.sh > Evidence/Imports/Freight.txt
