Shader "Svit/Valley" {
Properties { _Fade("Cutaway", Float)=0 }
SubShader {
Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry"}
Cull Off
HLSLINCLUDE
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
TEXTURE2D(_Sprig); SAMPLER(sampler_Sprig);
TEXTURE2D(_GroundShade); SAMPLER(sampler_GroundShade);
float2 quadUV(uint id){return float2((id>>1)&1,(id^(id>>1))&1);}
ENDHLSL
Pass {
Tags {"LightMode"="UniversalForwardOnly"}
HLSLPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
#pragma multi_compile_fragment _ _SHADOWS_SOFT
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
struct V {float4 pos:SV_POSITION; float3 w:TEXCOORD0; half3 n:TEXCOORD1; half4 col:COLOR;float2 uv:TEXCOORD2;};
float4 _Driver,_Nose;
float _Fade;
V vert(float3 p:POSITION,float3 n:NORMAL,half4 c:COLOR,uint id:SV_VertexID){
 V o;o.uv=quadUV(id);o.w=TransformObjectToWorld(p);o.pos=TransformWorldToHClip(o.w);o.n=TransformObjectToWorldNormal(n);o.col=c;return o;
}
float hash(float2 p){float3 q=frac(p.xyx*.1031);q+=dot(q,q.yzx+33.33);return frac((q.x+q.y)*q.z);}
float noise(float2 p){
 float2 f=frac(p); f=f*f*(3-2*f);float2 i=floor(p);
 return lerp(lerp(hash(i),hash(i+float2(1,0)),f.x),lerp(hash(i+float2(0,1)),hash(i+1),f.x),f.y);
}
half4 frag(V i):SV_Target {
 bool leaf=abs(i.col.a-195./255.)<.003;
 half4 spray=SAMPLE_TEXTURE2D(_Sprig,sampler_Sprig,i.uv);
 if(leaf)clip(spray.a-.32);
 float3 view=normalize(_WorldSpaceCameraPos-i.w);
 float3 d=i.w-_Driver.xyz;
 if(_Fade>0 && d.y>1.3 && dot(d,view)>0)clip(length(cross(d,view))-lerp(1.9,3.4,hash(i.pos.xy)));
 float3 n=normalize(i.n);
 Light sun=GetMainLight(TransformWorldToShadowCoord(i.w));
 float shadow=sun.shadowAttenuation;
 half3 base=i.col.rgb;
 float2 p=i.w.xz;
 float spec=0;
 float2 map=(p+float2(100,70))*float2(5./1024.,5./1536.);
 float aoGround=SAMPLE_TEXTURE2D(_GroundShade,sampler_GroundShade,map).r;
 float groundY=max(0,p.y-30)*.105;
 float elevation=i.w.y-groundY;
 float grime=noise(p*2.35);
 if(_Fade>0)base*=1-aoGround*saturate(1.0-max(0,elevation-.1)*.84);

 if(i.col.a<.15){
 float a=noise(p*.47),b=noise(p*3.1),c=hash(floor(p*47));
 base*=.56+.42*a+.21*b+.42*c;
 float2 yard=abs(p);
 float patch=abs(noise(.42*p+.09*b)-.47);
 float road=21*sin((p.y-30)/18);
 float distanceToEdge=p.y>27?abs(p.x-road):abs(p.y+34.5);
 float wheel=abs(abs(distanceToEdge-2.45)-.78);
 float fade=smoothstep(.22,.72,wheel);
 if(p.y>27 || p.y<-29){
   base*=.79+.18*fade+.09*b;
   // Match the edge grime to the flared logging turnout. Leave faint paired
   // arcs on the old loading pad where trucks swing back downhill.
   if(p.y>148 && p.y<193){
     float widening=11*smoothstep(0.,1.,min((p.y-148)/20.,(193-p.y)/18.));
     distanceToEdge=max(road-p.x,p.x-road-widening);
     float radius=length((p-float2(24.8,170.1))*float2(1.,.96));
     float tread=abs(abs(radius-7.15+.18*a)-.79);
     base*=1-.24*(1-smoothstep(.04,.5,tread))*smoothstep(.17,.61,b)*smoothstep(165.,170.,p.y);
   }
   float verge=p.y>27?1:smoothstep(5.5,7,min(abs(p.x),abs(abs(p.x)-57.)));
   base=lerp(base,half3(.24,.18,.1),verge*.6*smoothstep(4.5,5.45,distanceToEdge+.45*(b-.5)));
 } else {
   float apron=step(13,yard.x)*step(yard.x,40)*step(7,yard.y)*step(yard.y,25.8);
   float2 tile=frac((p+float2(.7,.1))/3.35);
   float seam=min(min(tile.x,tile.y),min(1-tile.x,1-tile.y));
   float3 slab=half3(.28,.256,.213)*(.57+.17*a+.16*b+.24*c+.16*hash(floor((p+.7)/3.35)));
   slab*=.8+.28*noise(p*.87);
   base=lerp(base,slab*(.64+.36*smoothstep(.0,.018,seam)),apron);
   float sweep=1;
   for(int k=0;k<4;k++){
    float2 center=k<2?float2(57.5,0):float2(-1,1);
    float arc=length(p-center-float2(k*.55,cos(k*3.)*1.3));
    float track=abs(abs(arc-9.2-k*.72)-.79);
    sweep*=1-.14*(1-smoothstep(.05,.46,track))*smoothstep(.15,.55,a);
   }
   base*=sweep;
 }
 base*=.97+.1*grime;
 base*=1-.23*smoothstep(.72,.74,noise(p*.175+.04*b));
 base*=1-.36*(1-smoothstep(.002,.021,abs(b*.12+noise(p*.71)-.48)))*step(.66,a);
 // Pair of worn tyre paths through the river entrance and west chicane.
 if(p.x>47 && p.y< -23){
   float radius=length(p-float2(48.5,-25.1));
   float track=abs(abs(radius-8.55+.18*a)-.8);
   base*=1-.29*(1-smoothstep(.04,.44,track))*smoothstep(.15,.55,b)*smoothstep(47.,52.,p.x)*smoothstep(23.,26.,-p.y);
 }
 if(p.x< -39 && p.y> -8 && p.y<14){
   float radius=length((p-float2(-51.5,2))*float2(.86,1));
   float track=abs(abs(radius-8.85+.22*a)-.81);
   base*=1-.21*(1-smoothstep(.02,.58,track))*smoothstep(.2,.6,a)*smoothstep(-2.,6.,p.y);
 }
 float2 local=float2(dot(d.xz,_Nose.xz),dot(d.xz,float2(_Nose.z,-_Nose.x)));
 float ao=length(max(abs(local)-float2(1.65,.58),0));
 base*=lerp(.24,1,smoothstep(.02,.91,ao));
 spec=.05*a;
 }else if(i.col.a<.35){
 float grass=noise(p*.28)+.25*noise(p*5.2);
 base=lerp(half3(.068,.135,.033),half3(.39,.335,.075),smoothstep(.13,1.15,grass));
 base*=.62+.42*grime+.36*hash(floor(p*31));
 base*=1-.88*aoGround;
 }else if(i.col.a<.55){
 float2 uv=float2((p.x+p.y)*2.8,i.w.y*6.8);uv.x+=floor(uv.y)*.5;
 base*=.78+.34*hash(floor(uv))+.26*step(.91,max(frac(uv.x),frac(uv.y)));
 base*=.84+.16*noise(uv*.12)+.19*noise(float2(uv.x*.57,uv.y*.025));
 }else if(i.col.a<.75){
 float edge=abs(p.y+49.);
 float rip=noise(p*float2(.55,10.)+_Time.y*.64)+.5*noise(p*float2(2,18)-_Time.y*.47);
 float reflected=noise(float2(p.x*.27+rip*.16,p.y*.35));
 base=lerp(half3(.023,.16,.15),half3(.076,.29,.34),saturate(rip));
 base=lerp(base,half3(.018,.083,.061),smoothstep(3.,7.8,edge+rip*reflected*4));
 base+=smoothstep(1.17,1.4,rip)*half3(.97,.88,.67);
 }else if(leaf){
 float leafNoise=noise((p+i.w.y*.64)*9);
 base*=.26+spray.r*1.23+.62*leafNoise;
 base*=.79+.45*noise(p*1.55+i.w.y*.63);
 n=normalize(float3(n.x*.46,.82,n.z*.46)+float3(grime-.5,0,spray.r-.4));
 } else if(abs(i.col.a-230./255.)<.003){
   float2 stone=float2(p.y+p.x*.72,i.w.y+p.x*.21-p.y*.07);
   float strata=noise(stone*float2(.85,5.1)+.26*grime);
   float fault=noise(stone*float2(2.4,.74)+.12*strata);
   float grit=hash(floor(stone*53));
   base*=.43+.46*strata+.36*grit+.29*noise(p*6);
   base*=.61+.39*smoothstep(.005,.046,abs(fault-.54));
   float moss=smoothstep(.53,.87,noise(p*1.46)+.17*grit+.14*n.y);
   base=lerp(base,base*half3(.46,.69,.24),moss);
   base*=.54+.46*smoothstep(-.1,1.65,elevation);
 } else if(i.col.a<.95){spec=.43;if(base.b>base.r*1.6)base+=float3(.025,.055,.09)*smoothstep(.2,.8,noise(p*1.3));}
 else if(_Fade>0) {
 float finish=noise(float2(p.x+p.y,i.w.y)*float2(3.2,.31));
 base*=.78+.19*grime+.24*finish;
 if(elevation<.05 && base.r>base.b*.9){
   base*=.62+.4*grime;
   clip(.88-hash(floor(p*37))*noise(p*4));
 }
 }
 half3 col=base*(half3(.31,.38,.53)*(.83+.17*n.y)+half3(1.31,1.095,.795)*saturate(dot(n,sun.direction))*shadow);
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
struct ShadowV{float4 pos:SV_POSITION;float3 uv:TEXCOORD0;};
ShadowV v(float3 p:POSITION,float3 n:NORMAL,half4 c:COLOR,uint id:SV_VertexID){
 ShadowV o;o.uv=float3(quadUV(id),c.a);o.pos= TransformWorldToHClip(TransformObjectToWorld(p)-_LightDirection*.025-TransformObjectToWorldNormal(n)*.014);return o;
}
half4 f(ShadowV i):SV_Target{if(abs(i.uv.z-195./255.)<.003)clip(SAMPLE_TEXTURE2D(_Sprig,sampler_Sprig,i.uv.xy).a-.35);return 0;}
ENDHLSL
}
}}
