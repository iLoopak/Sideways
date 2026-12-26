Shader "Svit/Trace" {
 Properties { _Tint("Tint",Color)=(.16,1,.74,.3) }
 SubShader {
 Tags { "Queue"="Transparent-5" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
 Pass {
 ZWrite Off Cull Back Blend SrcAlpha OneMinusSrcAlpha
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 struct O {float4 p:SV_POSITION; float3 w:TEXCOORD0; float3 n:TEXCOORD1;};
 half4 _Tint;
 O vert(float3 p:POSITION,float3 n:NORMAL){
    O o;o.w=TransformObjectToWorld(p);o.p=TransformWorldToHClip(o.w);o.n=TransformObjectToWorldNormal(n);return o;
 }
 half4 frag(O i):SV_Target{
    float rim=1-saturate(dot(normalize(i.n),normalize(_WorldSpaceCameraPos-i.w)));
    return half4(_Tint.rgb,_Tint.a*(.37+.63*rim));
 }
 ENDHLSL
 }
 }
}
