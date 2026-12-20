Shader "Greywood/Decay"
{
 Properties
 {
  _BaseMap("Albedo",2D)="white"{}
  _BaseColor("Tint",Color)=(1,1,1,1)
  _BumpMap("Normal",2D)="bump"{}
  _BumpScale("Detail",Float)=1
  _Smoothness("Smoothness",Range(0,1))=.18
  _Metallic("Metallic",Float)=0
  _Cull("Cull",Float)=2
 }
 SubShader
 {
  Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
  Cull [_Cull]
  Pass
  {
   Tags {"LightMode"="UniversalForwardOnly"}
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
   #pragma multi_compile_fragment _ _SHADOWS_SOFT
   #pragma multi_compile _ _ADDITIONAL_LIGHTS
   #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
   #define _NORMALMAP 1
   #include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
   struct A {float4 p:POSITION; float3 n:NORMAL; float4 t:TANGENT; float2 uv:TEXCOORD0; half4 decay:COLOR;};
   struct V {float4 p:SV_POSITION; float3 world:TEXCOORD0; half3 n:TEXCOORD1; half3 t:TEXCOORD2; half3 b:TEXCOORD3; float2 uv:TEXCOORD4; half3 decay:COLOR;};
   V vert(A a)
   {
    V v;
    v.world=TransformObjectToWorld(a.p.xyz);v.p=TransformWorldToHClip(v.world);
    VertexNormalInputs basis=GetVertexNormalInputs(a.n,a.t);
    v.n=basis.normalWS;v.t=basis.tangentWS;v.b=basis.bitangentWS;
    v.uv=a.uv;v.decay=a.decay.rgb;return v;
   }
   half4 frag(V v):SV_Target
   {
    SurfaceData s;
    InitializeStandardLitSurfaceData(v.uv,s);
    half blotch=saturate((v.decay.r-v.decay.g)*3);
    s.albedo=lerp(s.albedo*v.decay,half3(.119,.009,.005)*(.65+s.albedo.r),blotch);
    s.smoothness+=blotch*.23;
    InputData d=(InputData)0;
    d.positionWS=v.world;
    d.normalWS=normalize(TransformTangentToWorld(s.normalTS,half3x3(v.t,v.b,v.n)));
    d.viewDirectionWS=GetWorldSpaceNormalizeViewDir(v.world);
    d.shadowCoord=TransformWorldToShadowCoord(v.world);
    d.bakedGI=SampleSH(d.normalWS);
    d.normalizedScreenSpaceUV=GetNormalizedScreenSpaceUV(v.p);
    d.shadowMask=1;
    return UniversalFragmentPBR(d,s);
   }
   ENDHLSL
  }
  UsePass "Universal Render Pipeline/Lit/ShadowCaster"
  UsePass "Universal Render Pipeline/Lit/DepthOnly"
  UsePass "Universal Render Pipeline/Lit/DepthNormals"
 }
}
