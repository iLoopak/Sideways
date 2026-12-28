Shader "Svit/Drizzle" {
 SubShader {
 Tags{"Queue"="Transparent+10" "RenderType"="Transparent"}
 Pass{
 Blend SrcAlpha OneMinusSrcAlpha
 ZWrite Off Cull Off
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 float4 _Weather;
 float _RainClock;
 struct O{float4 pos:SV_POSITION;half opacity:COLOR;};
 O vert(float3 p:POSITION,uint id:SV_VertexID){
   float3 origin=TransformObjectToWorld(float3(0,0,0));
   float speed=14+4*frac(p.y*11);
   float t=_RainClock;
   float x=frac((p.x-origin.x+t*2.7)/52)*52-26;
   float z=frac((p.z-origin.z-t*.63)/48)*48-24;
   float y=frac((p.y-speed*t-origin.y)/18)*18;
   float h=abs((id&3)-1.5)-.5;
   float3 d=float3(x,y,z)+float3(-.085,.46,.02)*h;
   d+=UNITY_MATRIX_V[0].xyz*((id&2)==0?-.014:.014);
   O o;o.pos=TransformWorldToHClip(origin+d);
   o.opacity=_Weather.y*.34*saturate(y*.8)*saturate((15-y)*.25);return o;
 }
 half4 frag(O i):SV_Target{return half4(.66,.8,.93,i.opacity);}
 ENDHLSL
 }
 }
}
