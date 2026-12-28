#!/bin/bash
set -eu
cd Tools/Duel
# Extract the actual pass boundary solver. No yard buildings on the descent.
{ echo 'using UnityEngine;using static UnityEngine.Mathf;using V=UnityEngine.Vector3;public class Valley {bool banksOpen=false;bool estateRace=false;bool estateOpen=false;bool freightOpen=false;'
sed -n '/public static float Road(/,/public Material/{ /public Material/!p; }' ../../Assets/Drive/Valley.cs
sed -n '/public float Resolve(/,/int wallId=13/{ /int wallId=13/!p; }' ../../Assets/Drive/Valley.cs | sed '/street/d'
echo '}return impact;} }'; } > Road.cs
dotnet build --disable-build-servers -p:NuGetAudit=false -v:q
dotnet bin/Debug/net8.0/Duel.dll "$@"
