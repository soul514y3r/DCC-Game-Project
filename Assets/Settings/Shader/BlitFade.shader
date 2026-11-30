Shader "Custom/BlitFade"
{   Properties
    {
    _Color ("Color", Color) = (0,0,0,255)
    _Intensity ("Intensity", Range(0, 1)) = 1
    }
    SubShader
    {
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
        ENDHLSL

        Tags { "RenderType"="Opaque" }
        LOD 100
        ZWrite Off Cull Off
        Pass
        {
            Name "BlitFade"

            HLSLPROGRAM

            CBUFFER_START(Post)
            float _Intensity;
            float4 _Color;
            CBUFFER_END
            
            #pragma vertex Vert
            #pragma fragment Frag

            float4 Frag (Varyings input) : SV_Target
            {
                float4 color = SAMPLE_TEXTURE2D(_BlitTexture, sampler_LinearClamp, input.texcoord).rgba;
                float3 rgb = color.a > 0 ? color.rgb / color.a : 0;
                rgb = lerp(rgb, _Color.rgb, _Intensity);
                return float4(rgb * color.a, color.a);
            }
            
            ENDHLSL
        }
    }
}
