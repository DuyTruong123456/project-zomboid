Shader "Greywood/Embers"
{
 SubShader {
  Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+1" "RenderType"="Transparent" }
  Pass {
   Blend SrcAlpha OneMinusSrcAlpha
   ZWrite Off
   Cull Off
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   struct V { float4 pos:SV_POSITION; half4 color:COLOR; float2 uv:TEXCOORD0; };
   V vert(float3 p:POSITION,half4 color:COLOR,float2 uv:TEXCOORD0)
   {
    V o;o.pos=TransformObjectToHClip(p);o.color=color;o.uv=uv;return o;
   }
   half4 frag(V i):SV_Target
   {
    float2 p=i.uv*2-1;
    float f=saturate(1-dot(p,p));
    float noise=sin(p.x*13+p.y*4)*sin(8*p.y-p.x*6);
    f=saturate(f+f*noise*.48);
    half4 c=i.color;c.a*=f*f;
    if(c.r>.4)c.rgb*=1.5+f;
    return c;
   }
   ENDHLSL
  }
 }
}
