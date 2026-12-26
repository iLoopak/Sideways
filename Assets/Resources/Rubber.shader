Shader "Svit/Rubber"{
 SubShader{
 Tags{"Queue"="Transparent-20" "RenderType"="Transparent"}
 Pass{
 Blend DstColor Zero
 ZWrite Off Cull Off
 HLSLPROGRAM
 #pragma vertex v
 #pragma fragment f
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 struct O{float4 p:SV_POSITION; float2 xz:TEXCOORD0; half2 pressure:TEXCOORD1;};
 O v(float3 p:POSITION,half4 c:COLOR,uint id:SV_VertexID){
   O o;o.p=TransformObjectToHClip(p);o.xz=TransformObjectToWorld(p).xz;o.pressure=half2(c.a,(id>>1)&1);return o;
 }
 half4 f(O i):SV_Target{
   float x=i.pressure.y;
   float tread=smoothstep(.0,.17,min(x,1-x))*(.89+.11*cos(55*x));
   float grit=frac(52.982*frac(dot(floor(i.xz*65),float2(.06711056,.00583715))));
   float strength=tread*(.56+.21*grit)*i.pressure.x;
   return half4(1-strength,1-strength,1-strength*.95,1);
 }
 ENDHLSL
 }
 }
}
