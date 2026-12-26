Shader "Svit/Valley" {
Properties { _Fade("Cutaway", Float)=0 }
SubShader {
Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry"}
Cull Off
Pass {
Tags {"LightMode"="UniversalForwardOnly"}
HLSLPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
#pragma multi_compile_fragment _ _SHADOWS_SOFT
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
struct V {float4 pos:SV_POSITION; float3 w:TEXCOORD0; half3 n:TEXCOORD1; half4 col:COLOR;};
float4 _Driver,_Nose;
float _Fade;
V vert(float3 p:POSITION,float3 n:NORMAL,half4 c:COLOR){
 V o;o.w=TransformObjectToWorld(p);o.pos=TransformWorldToHClip(o.w);o.n=TransformObjectToWorldNormal(n);o.col=c;return o;
}
float hash(float2 p){float3 q=frac(p.xyx*.1031);q+=dot(q,q.yzx+33.33);return frac((q.x+q.y)*q.z);}
float noise(float2 p){
 float2 f=frac(p); f=f*f*(3-2*f);float2 i=floor(p);
 return lerp(lerp(hash(i),hash(i+float2(1,0)),f.x),lerp(hash(i+float2(0,1)),hash(i+1),f.x),f.y);
}
half4 frag(V i):SV_Target {
 float3 view=normalize(_WorldSpaceCameraPos-i.w);
 float3 d=i.w-_Driver.xyz;
 if(_Fade>0 && d.y>1.3 && dot(d,view)>0)clip(length(cross(d,view))-lerp(1.9,3.4,hash(i.pos.xy)));
 float3 n=normalize(i.n);
 Light sun=GetMainLight(TransformWorldToShadowCoord(i.w));
 float shadow=sun.shadowAttenuation;
 half3 base=i.col.rgb;
 float2 p=i.w.xz;
 float spec=0;
 if(i.col.a<.15){
 float a=noise(p*.47),b=noise(p*3.1),c=hash(floor(p*47));
 base*=.59+.42*a+.23*b+.35*c;
 base*=1-.23*smoothstep(.72,.74,noise(p*.175+.04*b));
 base*=1-.36*(1-smoothstep(.002,.021,abs(b*.12+noise(p*.71)-.48)))*step(.66,a);
 float2 local=float2(dot(d.xz,_Nose.xz),dot(d.xz,float2(_Nose.z,-_Nose.x)));
 float ao=length(max(abs(local)-float2(1.65,.58),0));
 base*=lerp(.24,1,smoothstep(.02,.91,ao));
 spec=.05*a;
 }else if(i.col.a<.35){
 base*=.55+.6*noise(p*.4)+.4*noise(p*6);
 }else if(i.col.a<.55){
 float2 uv=float2((p.x+p.y)*2.8,i.w.y*6.8);uv.x+=floor(uv.y)*.5;
 base*=.85+.28*hash(floor(uv))+.32*step(.91,max(frac(uv.x),frac(uv.y)));
 }else if(i.col.a<.75){
 base+=float3(.025,.08,.105)*(noise(p*float2(.7,12)+_Time.y*.7)+noise(p*float2(.2,5)-_Time.y));
 }else if(i.col.a<.81){float2 leaf=p+i.w.y*.53;float t=noise(leaf*6);base*=.49+.58*noise(leaf*1.9)+.58*t+.22*hash(floor(leaf*19));n=normalize(n+float3(t-.5,.32,noise(leaf*7)-.5));}
 else if(i.col.a<.95){spec=.43;if(base.b>base.r*1.6)base+=float3(.025,.055,.09)*smoothstep(.2,.8,noise(p*1.3));}
 half3 col=base*(half3(.39,.46,.58)*(.83+.17*n.y)+half3(1.13,.97,.72)*saturate(dot(n,sun.direction))*shadow);
 col+=spec*shadow*(pow(saturate(dot(n,normalize(sun.direction+view))),24)+.17*pow(1-saturate(dot(n,view)),3));
 return half4(lerp(col,half3(.63,.77,.83),smoothstep(42,138,distance(_WorldSpaceCameraPos,i.w))),1);
}
ENDHLSL
}
Pass {
Tags {"LightMode"="ShadowCaster"}
ZWrite On ColorMask 0
HLSLPROGRAM
#pragma vertex v
#pragma fragment f
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
float3 _LightDirection;
float4 v(float3 p:POSITION,float3 n:NORMAL):SV_POSITION{
 return TransformWorldToHClip(TransformObjectToWorld(p)-_LightDirection*.025-TransformObjectToWorldNormal(n)*.014);
}
half4 f():SV_Target{return 0;}
ENDHLSL
}
}}
