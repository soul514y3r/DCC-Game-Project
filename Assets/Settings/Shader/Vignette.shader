Shader "Custom/Vignette"
{   Properties
    {
      _BaseTex("Texture", 2D) = "white" {}
      _Color ("Color", Color) = (0,0,0,255)
      _Mult ("Multiplier", Range(0, 1)) = 1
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
                
                return color;
            }
            
            ENDHLSL
        }
    }
}
