Shader "Custom/Pixelate"
{   Properties
    {
        _Div ("Divisions", int) = 1920
        _UITexture ("UI Texture", 2D) = "black" {}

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
            Name "Pixelate"

            HLSLPROGRAM

            TEXTURE2D(_UITexture);

            CBUFFER_START(UnityPerMaterial)
            float _Div;
            
            CBUFFER_END
            
            #pragma vertex Vert
            #pragma fragment Frag

            float4 Frag (Varyings input) : SV_Target
            {
                float aspect = _ScreenParams.x / _ScreenParams.y;
                float2 grid = float2(_Div*aspect, _Div);

                float2 CorrectedGrid = ((floor(input.texcoord * grid)+ 0.5)/ grid);

                float4 UIcolor = SAMPLE_TEXTURE2D(_UITexture, sampler_LinearClamp, CorrectedGrid).rgba;
                float4 color = SAMPLE_TEXTURE2D(_BlitTexture, sampler_PointClamp, CorrectedGrid);
                return color * (1.0 - UIcolor.a) + UIcolor;
            }
            
            ENDHLSL
        }
    }
}
