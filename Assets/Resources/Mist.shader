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
 half4 f(O i):SV_Target{float2 p=i.uv*2-1;return half4(i.c.rgb,i.c.a*pow(saturate(1-dot(p,p)),3)*.52);}
 ENDHLSL
 }
 }
}
