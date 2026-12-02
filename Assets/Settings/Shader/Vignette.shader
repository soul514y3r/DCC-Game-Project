Shader "Custom/Vignette"
{   Properties
    {
      _BaseTex("Texture", 2D) = "white" {}
      _Color ("Color", Color) = (0,0,0,255)
      _Mult ("Multiplier", Range(0.25, 0.5)) = 1
    }
    SubShader
    {
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
        ENDHLSL

        Tags { "RenderType"="Transparent" }
        LOD 100
        ZWrite Off Cull Off
        Pass
        {
            Name "Vignette"

            HLSLPROGRAM
            CBUFFER_START(post)
            Texture2D _BaseTex;
            float4 _Color;
            float _Mult;
            CBUFFER_END
            
            #pragma vertex Vert
            #pragma fragment Frag

            float4 Frag (Varyings input) : SV_Target
            {
                
                float4 color = SAMPLE_TEXTURE2D(_BlitTexture, sampler_LinearClamp, input.texcoord).rgba;

                float CloseEdge = min(min(input.texcoord.x + 0.3f, 1.3f- input.texcoord.x), min(input.texcoord.y + 0.3f, 1.3f- input.texcoord.y));
                float borderMask = smoothstep(0.0, _Mult, CloseEdge);
                float4 colour = lerp(_Color, color, borderMask);
                
                return colour;
            }
            
            ENDHLSL
        }
    }
}
