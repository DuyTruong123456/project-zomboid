Shader "Greywood/Mist"
{
 SubShader {
  Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+2" "RenderType"="Transparent" }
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
    float grain=.83+.17*sin(p.x*15+p.y*9)*sin(p.x*8-p.y*12);
    half4 c=i.color;c.a*=f*f*grain;return c;
   }
   ENDHLSL
  }
 }
}
