Shader "Greywood/Rain"
{
 SubShader
 {
  Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
  Pass
  {
   Blend SrcAlpha OneMinusSrcAlpha
   ZWrite Off
   Cull Off
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   struct V { float4 pos : SV_POSITION; half opacity : TEXCOORD0; };
   V vert(float3 p:POSITION, half4 color:COLOR)
   {
    V o;
    o.pos=TransformObjectToHClip(p);
    o.opacity=color.a;
    return o;
   }
   half4 frag(V i):SV_Target {return half4(.44,.60,.76,i.opacity);}
   ENDHLSL
  }
 }
}
