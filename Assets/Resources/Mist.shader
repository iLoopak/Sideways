Shader "Svit/Mist"{
 SubShader{
 Tags{"Queue"="Transparent" "RenderType"="Transparent"}
 Pass{
 Blend SrcAlpha OneMinusSrcAlpha
 ZWrite Off Cull Off
 HLSLPROGRAM
 #pragma vertex v
 #pragma fragment f
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 struct O{float4 p:SV_POSITION;float2 uv:TEXCOORD0;half4 c:COLOR;};
 O v(float3 p:POSITION,float2 uv:TEXCOORD0,half4 c:COLOR){O o;o.p=TransformObjectToHClip(p);o.c=c;o.uv=uv;return o;}
 float random2(float2 v){
   float3 p=frac(float3(v.xyx)*.1031);
   p+=dot(p,p.yzx+33.33);
   return frac((p.x+p.y)*p.z);
 }
 float billow(float2 p){
   float2 i=floor(p),f=frac(p);
   f=f*f*(3-2*f);
   return lerp(lerp(random2(i),random2(i+float2(1,0)),f.x),
     lerp(random2(i+float2(0,1)),random2(i+1),f.x),f.y);
 }
 half4 f(O i):SV_Target{
   float2 p=i.uv*2-1;
   float cloud=billow(p*3.1)+.52*billow(p*7.4)+.23*billow(p*16);
   float weight=saturate(1-dot(p,p));
   float density=weight*weight*smoothstep(.29,1.26,cloud);
   return half4(i.c.rgb*(.82+.17*cloud),i.c.a*density*.76);
 }
 ENDHLSL
 }
 }
}
