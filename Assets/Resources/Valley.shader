Shader "Svit/Valley" {
Properties { _Fade("Cutaway", Float)=0
_TeamColor("Enamel",Vector)=(0,0,0,0)
_Vinyl("Print",Vector)=(0,0,0,0)
_TintCoat("Tint",Vector)=(1,1,1,1)
_Coat("Paint",2D)="white"{}
_Finish("Packed finish",2D)="white"{}
}
SubShader {
Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry"}
Cull Off
HLSLINCLUDE
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
TEXTURE2D(_Sprig); SAMPLER(sampler_Sprig);
TEXTURE2D(_QuayShade);
TEXTURE2D(_RidgeShade); SAMPLER(sampler_RidgeShade);
TEXTURE2D(_GroundShade); SAMPLER(sampler_GroundShade);
float2 quadUV(uint id){return float2((id>>1)&1,(id^(id>>1))&1);}
ENDHLSL
Pass {
Tags {"LightMode"="UniversalForwardOnly"}
HLSLPROGRAM
#pragma multi_compile_local _ FLEET_PBR
#ifdef FLEET_PBR
float4 _TintCoat;
TEXTURE2D(_Coat); SAMPLER(sampler_Coat);
TEXTURE2D(_Finish); SAMPLER(sampler_Finish);
#endif
float4 _TeamColor,_Vinyl;
#pragma vertex vert
#pragma fragment frag
#pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
#pragma multi_compile_fragment _ _SHADOWS_SOFT
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
struct V {float4 pos:SV_POSITION; float3 w:TEXCOORD0; half3 n:TEXCOORD1; half4 col:COLOR;float2 uv:TEXCOORD2;float4 panel:TEXCOORD3;};
float4 _Driver,_Nose,_Weather,_SkyMix,_Horizon;
float _RainClock;
float _Fade;
V vert(
#ifdef FLEET_PBR
 float2 atlas:TEXCOORD1,
#endif
 float4 panel:TEXCOORD0,float3 p:POSITION,float3 n:NORMAL,half4 c:COLOR,uint id:SV_VertexID){
 V o;o.panel=panel;o.uv=quadUV(id);
#ifdef FLEET_PBR
 o.uv=atlas;
#endif
 o.w=TransformObjectToWorld(p);o.pos=TransformWorldToHClip(o.w);o.n=TransformObjectToWorldNormal(n);o.col=c;return o;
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
 float rough=.82;
 float3 litView=normalize(view+sun.direction);
 float2 map=(p+float2(100,70))*float2(5./2048.,5./1536.)+float2(840./2048.,0);
 float aoGround=SAMPLE_TEXTURE2D(_GroundShade,sampler_GroundShade,map).r;
 if(p.x>86 && p.y<55)aoGround=lerp(aoGround,SAMPLE_TEXTURE2D(_QuayShade,sampler_RidgeShade,(p+float2(-80,200))*float2(1./576.,1./256.)).r,smoothstep(86,106,p.x));
 if(p.y>222)aoGround=lerp(aoGround,SAMPLE_TEXTURE2D(_RidgeShade,sampler_RidgeShade,(p+float2(128,-220))*float2(1./256.,1./768.)).r,smoothstep(222.,234.,p.y));
 float rise=max(0,p.y-244);
 float groundY=max(0,p.y-30)*.105-.056*(rise>24?rise-12:rise*rise/48);
 float elevation=i.w.y-groundY;
 float grime=noise(p*2.35);
 if(_Fade>0)base*=1-aoGround*saturate(1.0-max(0,elevation-.1)*.84);

 float finishId=round(i.col.a*255);
 bool damaged=finishId>=234 && finishId<=239;
 if(damaged)finishId-=24;
 half3 sheen=0;
 // The ridge uses fresh aggregate, sawn stone and turf. Wear follows the
 // physical shoulder meshes, leaving the central road free of broad stains.
 bool quayApron=finishId==18 && p.x>=80 && p.x<112 && p.y<0;
 bool ascent=finishId==18 && p.y>385 && p.y<465;
 if((finishId==18&&!quayApron&&!ascent) || finishId==19 || (finishId==20 && (p.y>436 || p.x>=140))){
   float grain=hash(floor(p*46));
   if(finishId==18){
     base*=.886+.15*grain+.085*grime;
     float seam=abs(frac((p.x+.13*p.y)*.19)-.5);
     base*=1-.045*smoothstep(.494,.5,seam);
     spec=.032;
   }else if(finishId==19){
     base*=.95+.07*grain+.035*noise(float2(p.y*.35,i.w.y*2));
     spec=.012;
   }else{
     float shoulder=max(smoothstep(435,467,p.y),smoothstep(140,167,p.x));
     base*=lerp(.75+.38*grime+.24*grain,.84+.2*noise(.089*p)+.11*grain,shoulder);
     if(p.y>436 && p.y<479){
       float grass=noise(p*.28)+.25*noise(p*5.2);
       half3 verge=lerp(half3(.068,.135,.033),half3(.39,.335,.075),smoothstep(.13,1.15,grass));
       verge*=(.62+.42*grime+.36*hash(floor(p*31)))*(1-.87*aoGround);
       float reach=p.y+5.*(grass-.65)+3.*sin(p.x*.29);
       base=lerp(verge,base,smoothstep(443.,469.,reach));
     }else if(p.x>=140){
       float grass=noise(p*.28)+.25*noise(p*5.2);
       half3 verge=lerp(half3(.068,.135,.033),half3(.39,.335,.075),smoothstep(.13,1.15,grass));
       verge*=(.62+.42*grime+.36*hash(floor(p*31)))*(1-.87*aoGround);
       base=lerp(verge,base,smoothstep(140.,183.,p.x+5.*(grass-.6)));
       base*=lerp(1.,.87+.22*noise(p*.27)+.05*grain,shoulder);
     }
   }
 }else if(i.col.a<.15){
 half3 fresh=base;
 if(ascent)base*=half3(.745,.75,.765);
 if(quayApron)base*=half3(.71,.727,.714);
 float a=noise(p*.47),b=noise(p*3.1),c=hash(floor(p*47));
 float aggregate=noise(p*19.7);
 float dry=noise(p*.118+float2(11.9,7.3));
 float repair=smoothstep(.57,.61,noise(p*float2(.092,.27)+.058*b));
 base*=.54+.34*a+.23*b+.35*c+.17*aggregate;
 base*=lerp(half3(.81,.85,.9),half3(1.11,1.05,.95),dry)*(1-.105*repair);
 float2 yard=abs(p);
 float affected=abs(noise(.42*p+.09*b)-.47);
 float road=21*sin((p.y-30)/18);
 float distanceToEdge=p.y>27?abs(p.x-road):abs(p.y+34.5);
 if(finishId==11||ascent)distanceToEdge*=1-smoothstep(220.,239.,p.y);
 float wheel=abs(abs(distanceToEdge-2.45)-.78);
 float fade=smoothstep(.22,.72,wheel);
 if(p.y>27 || p.y<-29){
   float gateBlend=p.y<0?1.:smoothstep(27.,38.,p.y);
   half3 forecourt=base;
   base*=.74+.25*fade+.11*b;
   rough=lerp(.49,.84,fade);
   // Match the edge grime to the flared logging turnout. Leave faint paired
   // arcs on the old loading pad where trucks swing back downhill.
   if(p.y>148 && p.y<193){
     float widening=11*smoothstep(0.,1.,min((p.y-148)/20.,(193-p.y)/18.));
     distanceToEdge=max(road-p.x,p.x-road-widening);
     float radius=length((p-float2(24.8,170.1))*float2(1.,.96));
     float tread=abs(abs(radius-7.15+.18*a)-.79);
     base*=1-.24*(1-smoothstep(.04,.5,tread))*smoothstep(.17,.61,b)*smoothstep(165.,170.,p.y);
   }
   float margin=smoothstep(3.55,5.56,distanceToEdge+.4*(a+b-1));
   float opening=p.y>27 || p.y< -34?1:smoothstep(5.5,7,min(abs(p.x),abs(abs(p.x)-57.)));
   float sand=opening*smoothstep(.38,.84,margin*.7+.4*aggregate+.15*b);
   base=lerp(base,half3(.26,.205,.135)*(.42+.74*c+.24*aggregate),.68*sand);
   float verge=opening;
   base=lerp(base,half3(.24,.18,.1),verge*.6*smoothstep(4.5,5.45,distanceToEdge+.45*(b-.5)));
   base=lerp(forecourt,base,gateBlend);
   rough=lerp(.82,rough,gateBlend);
 } else {
   float apron=step(13,yard.x)*step(yard.x,40)*step(7,yard.y)*step(yard.y,25.8);
   float2 tile=frac((p+float2(.7,.1))/3.35);
   float seam=min(min(tile.x,tile.y),min(1-tile.x,1-tile.y));
   float3 slab=half3(.28,.256,.213)*(.57+.17*a+.16*b+.24*c+.16*hash(floor((p+.7)/3.35)));
   slab*=.8+.28*noise(p*.87);
   base=lerp(base,slab*(.64+.36*smoothstep(.0,.018,seam)),apron);
   float sweep=1;
   if(p.x< -214){
     float r=length(p-float2(-215,-2));
     float track=min(abs(abs(r-17.4+.22*a)-.8),abs(abs(r-19.7+.35*a)-.76));
     sweep-=.26*(1-smoothstep(.04,.61,track))*smoothstep(214.,222.,-p.x)*(.42+.64*b);
   }
   for(int k=0;k<4;k++){
    float2 center=k<2?float2(57.5,0):float2(-1,1);
    float arc=length(p-center-float2(k*.55,cos(k*3.)*1.3));
    float track=abs(abs(arc-9.2-k*.72)-.79);
    sweep*=1-.14*(1-smoothstep(.05,.46,track))*smoothstep(.15,.55,a);
   }
   base*=sweep;
   // Rectangular patches and tar seams along the factory service trench.
   float2 tilePos=float2(p.x+grime*.066,p.y+.065*grime);
   float trench=abs(abs(tilePos.x)-10.96);
   float mm=abs(abs(tilePos.y)-8.19);
   float steel=length(float2(trench,mm));
   float patchEdge=abs(max(trench-.72,mm-.8));
   float area=1-smoothstep(.72,.76,max(trench,mm-.08));
   base*=1-.15*area-.17*(1-smoothstep(0,.067,patchEdge))-.23*(1-smoothstep(.41,.89,steel));
   float apronEdge=abs(yard.x-13);
   base*=1-.25*(1-smoothstep(.08,.58,apronEdge))*smoothstep(6.7,7.3,yard.y)*step(yard.y,21.2);
 }
 // Aggregate, repaired tar and the darker polished wheel tracks have
 // different micro-normal distributions under the same low sun.
 rough=clamp(rough-.15*repair-.095*b,.36,.91);
 n=normalize(n+float3(aggregate-.5,0,grime-.5)*.24);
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
 float nh=saturate(dot(n,litView));
 float ag=rough*rough; ag*=ag;
 float den=nh*nh*(ag-1)+1;
 float D=ag/(3.14159*den*den+.0001);
 float F=.034+.966*pow(1-saturate(dot(view,litView)),5);
 base+=min(.055,D*F*.52)*shadow;
 spec=.034*(1-rough);
 if(quayApron||ascent){
   float t=ascent?smoothstep(426.,463.,p.y+2.*(a-.5)):smoothstep(81.,111.,p.x+2.*(a-.5));
   base=lerp(base,fresh*(.886+.15*hash(floor(p*46))+.085*grime),t);
   spec=lerp(spec,.032,t);
   rough=lerp(rough,.82,t);
 }
 }else if(i.col.a<.35){
 float grass=noise(p*.28)+.25*noise(p*5.2);
 base=lerp(half3(.068,.135,.033),half3(.39,.335,.075),smoothstep(.13,1.15,grass));
 base*=.62+.42*grime+.36*hash(floor(p*31));
 if(abs(i.col.a-74./255.)<.003){
   half3 turf=base;
   float wet=i.col.r;
   float incline=1-saturate(n.y);
   float rock=smoothstep(.12,.38,incline+.16*(grime-.5));
   float grit=hash(floor(p*41));
   float verdure=smoothstep(.23,.72,grass+.11*grime-.28*wet);
   half3 sod=lerp(half3(.105,.142,.043),half3(.39,.32,.081),verdure);
   half3 mud=half3(.163,.107,.061)*(.57+.55*grime+.32*grit);
   half3 stone=half3(.32,.276,.235)*(.44+.43*grit+.29*noise(p*2.7));
   base=lerp(sod*(.51+.58*grime+.34*grit),mud,saturate(.89*wet+.29*(1-verdure)));
   base=lerp(base,stone,rock);
   base=lerp(mud,base,saturate(i.col.g*1.4));
   base*=.76+.31*noise(p*.67)+.19*grass;
   float garden=smoothstep(218.,244.,p.y);
   base=lerp(base,turf,garden);
   n=normalize(n+float3(grit-.5,0,grime-.5)*.26*(1-garden));
 }
 base*=1-.87*aoGround;
 }else if(i.col.a<.55){
 float2 uv=float2((p.x+p.y)*2.8,i.w.y*6.8);uv.x+=floor(uv.y)*.5;
 base*=.78+.34*hash(floor(uv))+.26*step(.91,max(frac(uv.x),frac(uv.y)));
 base*=.84+.16*noise(uv*.12)+.19*noise(float2(uv.x*.57,uv.y*.025));
 }else if(i.col.a<.75){
 float riverTime=_Weather.w>.5?_RainClock:_Time.y;
 float edge=abs(p.y+49.);
 float rip=noise(p*float2(.55,10.)+riverTime*.64)+.5*noise(p*float2(2,18)-riverTime*.47);
 float reflected=noise(float2(p.x*.27+rip*.16,p.y*.35));
 base=lerp(half3(.023,.16,.15),half3(.076,.29,.34),saturate(rip));
 base=lerp(base,half3(.018,.083,.061),smoothstep(3.,7.8,edge+rip*reflected*4));
 base+=smoothstep(1.17,1.4,rip)*half3(.97,.88,.67);
   if(p.x>130){
     float shade=min(min(abs(p.x-215.),abs(p.x-541.)),abs(p.x-365.)*1.6);
     base*=.55+.45*smoothstep(4.,8.,shade+rip);
   }
   if(p.y< -40){
     float2 current=float2(p.x-riverTime*1.72,p.y);
     float wake=noise(current*float2(.89,3.8)+rip*.35);
     float gate=1-smoothstep(.35,2.4,abs(frac((p.y+41.8)/4.65)-.5)*4.65);
     float foam=saturate(1-abs(p.x+9.9-.94*wake)/4.45)*gate;
     base*=.7+.3*noise(p*.23)+.22*wake;
     base=lerp(base,half3(.7,.82,.77),saturate(foam*(.37+1.24*wake)));
     base*=1-.62*smoothstep(5.2,7.44,edge+.73*wake);
     float plant=1-smoothstep(0,1.9,max(abs(p.x-28.25)-3.4,abs(p.y+43.5)-3.2));
     base*=1-.58*plant;
   }
   if(p.y>44){
     float2 flow=float2(p.x-21*sin((p.y-30)/18)+15.6+1.65*sin(p.y*.31)+.59*sin(p.y*.74),p.y);
     float ripple=noise(flow*float2(6.7,1.6)+float2(0,riverTime*2.3));
     float froth=noise(flow*float2(3.4,6.2)+float2(ripple,riverTime*4.6));
     float deep=1-smoothstep(.57,2.4,abs(flow.x)+.31*ripple);
     base=lerp(half3(.029,.069,.056),half3(.035,.186,.174),deep)*(.62+.52*ripple);
     base+=half3(.033,.06,.076)*smoothstep(.42,.85,noise(p*.56+.29*ripple));
     base+=half3(.37,.5,.46)*smoothstep(.83,1.15,froth+.25*ripple)*(.26+.74*deep);
     base*=.71+.29*smoothstep(0,1.1,2.4-abs(flow.x));
   }
 }else if(leaf){
 float leafNoise=noise((p+i.w.y*.64)*9);
 base*=.35+spray.r*1.07+.59*leafNoise;
 base*=lerp(half3(.69,.87,.96),half3(1.18,1.08,.88),smoothstep(.02,.88,noise(p*.35+i.w.y*.15)));
 base+=base*half3(.44,.34,.065)*saturate(dot(-n,sun.direction))*shadow;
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
   base*=.67+.33*smoothstep(-1.4,1.65,elevation);
 } else if(abs(i.col.a-205./255.)<.003){
   // Project a second mullion plane and clerestory lights behind the glazing.
   float2 glass=float2(p.x,i.w.y);
   float2 room=glass-.96*view.xy/max(.22,abs(view.z));
   float2 cell=frac(room*float2(.53,.73));
   float structure=step(.061,cell.x)*step(.09,cell.y);
   float lamp=step(.89,cell.y)*step(.41,cell.x)*step(.52,hash(floor(room*.73)));
   base=base*(.32+.46*structure+.32*grime)+half3(.52,.38,.16)*lamp;
   base+=half3(.064,.12,.17)*smoothstep(.27,.75,noise(glass*.64+view.xy));
   spec=.48;
 } else if(finishId>=210 && finishId<=215){
   #ifdef FLEET_PBR
   half4 packed=SAMPLE_TEXTURE2D(_Finish,sampler_Finish,i.uv);
   half3 dye=SAMPLE_TEXTURE2D(_Coat,sampler_Coat,i.uv).rgb;
   float3 dx=ddx(i.w),dy=ddy(i.w);
   float2 du=ddx(i.uv),dv=ddy(i.uv);
   float3 T=cross(dy,n)*du.x+cross(n,dx)*dv.x;
   float3 B=cross(dy,n)*du.y+cross(n,dx)*dv.y;
   float scale=rsqrt(max(1e-14,max(dot(T,T),dot(B,B))));
   if(i.uv.x>=0){
     float2 bump=packed.rg*2-1;
     n=normalize(n+.68*scale*(T*bump.x+B*bump.y));
     half neutral=dot(dye,half3(.2126,.7152,.0722));
     base=max(0,lerp(neutral.xxx,dye,1.22))*_TintCoat.rgb;
     if(_TeamColor.a>0 && finishId==215){
       half mask=smoothstep(.03,.13,max(dye.r,max(dye.g,dye.b)));
       base=lerp(base,_TeamColor.rgb*(.62+.58*sqrt(neutral)),mask);
     }
   }
   #endif
   if(_Vinyl.x>0 && finishId==215){
     float3 p=TransformWorldToObject(i.w);
     float x=p.x/_Vinyl.y;
     bool door=abs(x)>.76 && abs(p.z)<.88 && p.y>.32 && p.y<.79;
     bool bonnet=p.z>_Vinyl.z && p.z<_Vinyl.w && abs(x)<.79 && p.y>.59;
     bool roof=abs(p.z+.23)<.36 && p.y>1.02 && abs(x)<.59;
     if(door || bonnet || roof){
       float u=door?p.z-.71*(p.y-.56):x+.26*(p.z-(roof?-.23:_Vinyl.z));
       float d=_Vinyl.x<1.5?abs(u+.21):abs(abs(u)-.355);
       float stripe=_Vinyl.x<1.5?.14:.068;
       if(d<stripe+.066)base=d>stripe+.036?half3(.94,.88,.71):d>stripe?half3(.01,.02,.034):half3(.96,.045,.008);
     }
   }
   float3 r=reflect(-view,n);
   float rim=pow(1-saturate(abs(dot(n,view))),3);
   float sky=smoothstep(.03,.25,r.y);
   float band=1-smoothstep(.02,.18,abs(r.y-.31-.08*r.x));
   half3 env=half3(.33,.56,.81)*sky+half3(.84,.9,1)*band;
   spec=.31;
   if(finishId==210 || finishId==214)spec=.044;
   else if(finishId==211){spec=.65;sheen=env*.19;}
   else if(finishId==212){
     spec=.32;
     sheen=env*(.09+.25*rim)+half3(.005,.011,.016);
     sheen+=.064*smoothstep(.74,.82,r.y+.24*r.z);
     base*=.5+.45*smoothstep(.08,.51,r.y);
   }
   else if(finishId==213)sheen=base*.39;
   else sheen=env*(.052+.25*rim);
   #ifdef FLEET_PBR
   if(i.uv.x>=0){
     half gloss=1-packed.b;
     spec=.045+gloss*(.19+.23*packed.a);
     sheen=env*(.023+.18*rim+.076*packed.a)*(.28+gloss)*lerp(half3(1,1,1),base+.2,.56*packed.a);
   }
   #endif
 } else if(i.col.a<.95){spec=.43;if(base.b>base.r*1.6)base+=float3(.025,.055,.09)*smoothstep(.2,.8,noise(p*1.3));}
 else if(abs(i.col.a-248./255.)<.003){
   float enamel=hash(floor(p*49))*.5+noise(p*6.4)*.5;
   clip(enamel-.32);
   base*=.43+.4*enamel;
 }
 else if(_Fade>0) {
 float finish=noise(float2(p.x+p.y,i.w.y)*float2(3.2,.31));
 base*=.78+.19*grime+.24*finish;
 if(elevation<.05 && base.r>base.b*.9){
   base*=.62+.4*grime;
   clip(.88-hash(floor(p*37))*noise(p*4));
 }
 }
 // Painted-metal transfer, exposed primer and dark compression folds.
 if(damaged && i.panel.w>.5){
   float3 q=i.panel.xyz;
   float crush=i.panel.w-1;
   float edge=noise(q.xy*float2(31,83)+q.z*9);
   float fall=length(q*float3(1.,1.32,1.14));
   float affected=1-smoothstep(.22,.81+.42*crush,fall+.12*edge);
   float y=q.y+.085*q.x+.017*sin(q.x*10)+.014*(edge-.5);
   float rag=noise(float2(q.x*9,y*160));
   float edgeDistance=min(abs(y-.074),min(abs(y-.119),abs(y+.036)));
   float tears=(1-smoothstep(.008,.025+.018*crush,edgeDistance))*smoothstep(.15,.43,rag);
   float dent=crush*(1-smoothstep(.38,1.06,fall+.23*edge));
   float chips=smoothstep(.57,.74,edge)*dent;
   half3 metal=lerp(half3(.048,.051,.056),half3(.72,.74,.72),rag);
   base*=1-.56*dent;
   base=lerp(base,metal,saturate(tears*affected*1.6+chips));
   if(crush>.4 && fall<.84 && (base.r>.63 || base.b>.61) && abs(q.z)<.18)base*=.37;
   sheen*=1-saturate(2*dent);
   spec*=1-.82*max(affected*tears,dent);
 }
 half3 bounce=lerp(half3(.29,.226,.139),half3(.311,.407,.566),saturate(.55+.45*n.y));
 half3 col=base*(bounce+half3(1.38,1.13,.804)*saturate(dot(n,sun.direction))*shadow);
 col+=sheen;
 col+=spec*shadow*(pow(saturate(dot(n,normalize(sun.direction+view))),24)+.17*pow(1-saturate(dot(n,view)),3));
 float farPath=max(0,distance(_WorldSpaceCameraPos,i.w)-36);
 half3 transmission=exp(-farPath*farPath*half3(.000114,.000156,.000221));
 if(_Weather.w>.5){
   float night=_SkyMix.x,gold=_SkyMix.y,cloud=_SkyMix.z,fog=_SkyMix.w;
   float wet=_Weather.x;
   float2 carSpace=float2(dot(d.xz,_Nose.xz),abs(dot(d.xz,float2(_Nose.z,-_Nose.x))));
   half3 over=lerp(half3(1,1,1),half3(.66,.78,.95),cloud);
   over*=lerp(half3(1,1,1),half3(1.33,.81,.56),gold);
   half3 lit=lerp(col,base*half3(.83,.88,.94)+sheen,cloud*.65);
   col=lit*over*lerp(half3(1,1,1),half3(.105,.18,.35),night);
   float dark=saturate(night+.24*cloud+.23*gold);
   if(finishId<38&&finishId!=19&&finishId!=20){
     float f=carSpace.x,side=carSpace.y;
     float beam=smoothstep(1.68,3.8,f)*(1-smoothstep(7.,20.,f));
     float width=.81+max(0,f)*.32;
     beam*=1-smoothstep(.03,1.,abs(side-.72)/width);
     float tail=saturate(1-abs(side-.65)*.78)*smoothstep(1.6,2.52,-f)*(1-smoothstep(2.6,5.6,-f));
     col+=half3(.94,.84,.59)*beam*dark*(.16+.64*base);
     col+=half3(.58,.018,.006)*tail*(.09*dark+.49*_Weather.z);
     if(abs(p.x)<81 && p.y< -14 && p.y> -33){
       float2 poolUV=float2(frac(p.x/24+.5)-.5,(p.y+23.6)/24);
       float lamp=1-smoothstep(.03,.31,length(poolUV));
       col+=dark*lamp*half3(.22,.122,.043)*(.74+.32*grime);
     }
     if(wet>.01){
       float pool=smoothstep(.32,.68,noise(p*.41)+.22*grime);
       float glint=smoothstep(.61,.99,noise(p*float2(1.4,6.1)+.09*grime));
       col*=1-wet*(.25+.29*pool);
       col+=wet*(.13+.48*pool+.35*glint)*(_Horizon.rgb*.31+half3(.023,.04,.062));
       col+=wet*pool*beam*half3(.14,.12,.08)*(.55+grime);
     }
   }else if(finishId==205 || finishId==204){
     float pane=hash(floor(float2((p.x+p.y)/2.25,i.w.y/3.9)));
     if(finishId==204 || pane>.46)col+=dark*dark*half3(1,.51,.17)*(.42+.75*pane);
   }else if(finishId==213){
     float rear=step(base.b*1.65,base.r);
     col+=base*(dark*1.65+rear*_Weather.z*2.35*step(length(d),3.2));
   }else if(finishId==170){
     if(p.x>130){
       float bank=min(abs(p.x-214),abs(p.x-540));
       col+=night*half3(.21,.105,.038)*smoothstep(.42,.85,grime)*(1-smoothstep(.35,2.1,abs(bank-6.1)));
     }
     col+=half3(.018,.056,.11)*night*(.66+.48*grime);
   }
   if(finishId>=210&&finishId<=215)col+=base*night*.135;
   float veil=fog*smoothstep(19.,69.,distance(_WorldSpaceCameraPos,i.w))*.77;
   return half4(lerp(_Horizon.rgb,col,transmission*(1-veil)),1);
 }
 return half4(lerp(half3(.59,.715,.84),col,transmission),1);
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
