#!/bin/bash
set -eu
cd Tools/Freight
# Extract the real edge solver without civilian traffic or hub buildings.
{ echo 'using UnityEngine;using static UnityEngine.Mathf;using V=UnityEngine.Vector3;public class Valley {bool banksOpen=false;bool estateRace=false;bool estateOpen=false;bool freightOpen=true;'
sed -n '/public static float Road(/,/public Material/{ /public Material/!p; }' ../../Assets/Drive/Valley.cs
sed -n '/public float Resolve(/,/int wallId=13/{ /int wallId=13/!p; }' ../../Assets/Drive/Valley.cs | sed '/street/d'
echo '}return impact;} }'; } > Road.cs
cp Coach.txt Coach.cs
sed -e "/public static bool Unlocked/,/^    static V Pose/{ /^    static V Pose/!d; }" -e "s/best=Read(id,m.spec)/best=null/" -e "/public void Save(/,/public static float Angle/{ /public static float Angle/!d; }" ../../Assets/Drive/Mastery.cs > Mastery.cs
dotnet build --disable-build-servers -p:NuGetAudit=false -v:q
dotnet bin/Debug/net8.0/Freight.dll "$@"
