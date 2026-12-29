// The eye pulls back at speed. Start the depth falloff beyond the subject,
// otherwise a fast car becomes blue as the crane recedes.
half3 ValleyAir(half3 radiance,float3 world,float3 eye,float3 towardsSun,float shadow){
    float range=distance(world,_WorldSpaceCameraPos);
    float subject=distance(_WorldSpaceCameraPos,_Driver.xyz);
    float beyond=max(0.,range-max(12.,subject-3.));
    float grazing=1.-saturate(abs(eye.y));


    float amber=_SkyMix.y;
    float damp=_SkyMix.w;
    // Short wavelengths scatter more strongly. Wind-sheltered lowlands
    // retain more moisture than the upper cuttings.
    float valley=1.-smoothstep(8.,42.,world.y);
    float field=beyond*(.0058+.0021*grazing+.0011*valley);
    float optical=field*(.17+field*1.62)*smoothstep(0.,18.,beyond);
    half3 transmission=exp2(-optical*half3(.91,1.27,1.74));
    half3 sky=_Weather.w>.5?_Horizon.rgb:half3(.59,.715,.84);
    half3 air=sky*lerp(half3(.61,.76,.98),half3(.96,.95,1.),smoothstep(8.,112.,beyond));

    float veil=damp*(.035+.78*smoothstep(1.,38.,beyond+.21*range))*(.81+.19*valley);
    transmission*=1.-smoothstep(101.,165.,range);
    air=lerp(air,sky,smoothstep(106.,166.,range));
    half3 result=lerp(air,radiance,transmission*(1.-veil));
    UNITY_BRANCH if(amber<.002)return result;
    float forward=saturate(dot(-eye,towardsSun));
    float sunward=forward*forward*forward;
    result+=half3(.205,.092,.032)*amber*(.35+.65*sunward)*(1.-transmission*(1.-veil))*(1.-smoothstep(106.,166.,range));
#if defined(MAIN_LIGHT_CALCULATE_SHADOWS)
    // Only a low, visible sun lights this shallow layer of air. Integrate
    // along the actual sight line through the directional shadow atlas.
    float strength=amber*(1.-_SkyMix.x)*(1.-_SkyMix.z)*smoothstep(.06,.19,towardsSun.y);
    if(strength>.002){
        float reach=min(10.,range*.63);
        float light=0;
        UNITY_LOOP for(int j=0;j<6;j++){
            float3 samplePoint=world+eye*reach*((j+.5)/6.);
            float4 uv=TransformWorldToShadowCoord(samplePoint);
            light+=SAMPLE_TEXTURE2D_SHADOW(_MainLightShadowmapTexture,sampler_LinearClampCompare,uv.xyz);
        }
        // Open ground already has direct light. Lift only illuminated
        // air in front of shade, preserving the contrast of the road.
        float openSky=light/6.;
        float shaft=smoothstep(.08,.58,openSky)*(1.-smoothstep(.64,.99,openSky))*(1.-shadow*.71);
        float clear=smoothstep(2.,8.,length(world-_Driver.xyz));
        result+=half3(.123,.067,.028)*shaft*strength*clear*(.67+sunward)*saturate(reach*.17);
    }
#endif
    return result;
}

// See a recessed plane through the face that actually carries the window.
// Domestic drapes and workshop transoms share the same world-sized room grid.
half3 WindowLight(float3 world,float3 n,float3 view,half3 glass,bool domestic,out half3 emission){
    float2 tangent=abs(n.x)>abs(n.z)?float2(0,1):float2(1,0);
    float2 panel=float2(dot(world.xz,tangent),world.y);
    float2 eye=float2(dot(view.xz,tangent),view.y);
    float facing=max(.25,abs(dot(view,n)));
    float2 bay=domestic?float2(2.94,3.06):float2(4.5,3.9);
    float2 grid=(panel+float2(.7,.19))/bay;
    float seed=hash(floor(grid)+floor(dot(world.xz,tangent.yx))*.73);
    float2 room=frac(grid-eye*(domestic?.55:1.04)/facing/bay);
    float stripe=smoothstep(.04,.09,room.x)*(1.-smoothstep(.92,.97,room.x));
    float shutter=1.-smoothstep(.5+.32*seed,.55+.32*seed,room.y);
    float lamp=smoothstep(.62,.67,room.y)*(1.-smoothstep(.72,.76,room.y))*smoothstep(.1,.18,room.x)*(1.-smoothstep(.76,.83,room.x));
    float curtain=.79+.16*sin(26.*panel.x+seed);
    float bounce=.19+.64*stripe*(domestic?lerp(curtain,.72,shutter):shutter);
    float lit=smoothstep(.39,.5,seed);
    emission=lerp(half3(1.,.51,.19),half3(1.,.74,.44),seed)*lit*(.21+bounce*.72+lamp*.62);
    half3 reflected=half3(.082,.156,.208)*(.38+.55*(1.-facing)+.27*smoothstep(.29,.74,noise(panel*.64+eye)));
    return glass*bounce+reflected+half3(.45,.32,.16)*lamp*lit*.45;
}
