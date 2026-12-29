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
 float4 _SkyMix;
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
   // Twist the fine breakup around a coherent core. The emitter spins
   // left and right wakes in opposite directions as they expand.
   float2 q=p+float2(-p.y,p.x)*(.68*dot(p,p));
   float core=billow(q*2.6);
   float cloud=core+.44*billow(q*6.8+core)+.14*billow(p*14);
   float weight=saturate(1-dot(p,p));
   float density=weight*sqrt(weight)*smoothstep(.21,1.06,cloud);
   half3 air=lerp(half3(1,1,1),half3(.24,.38,.54),_SkyMix.x);
   air*=lerp(half3(1,1,1),half3(1.13,.91,.72),_SkyMix.y);
   // Cool droplets catch more light than the neutral rubber plume.
   half water=smoothstep(.12,.29,i.c.b-i.c.r);
   air=lerp(air,half3(.81,.91,1.),water*_SkyMix.x);
   return half4(i.c.rgb*(.73+.31*cloud)*air,i.c.a*density*.81);
 }
 ENDHLSL
 }
 }
}
