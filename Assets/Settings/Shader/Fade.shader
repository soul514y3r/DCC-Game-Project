Shader "Custom/Fade"
{   
    Properties
    {
        _MainTex ("Texture", 2D) = "White" {}
        _Color ("Color", Color) = (0,0,0,255)
        _Intensity ("Intensity", Range(0, 1)) = 1
    }
    SubShader
    {
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            #include "UnityUIEFilter.cginc"


            CBUFFER_START(Post)
            sampler2D _MainTex;
            float _Intensity;
            float4 _Color;
            CBUFFER_END

            struct appdata {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            v2f vert(appdata v) {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
        
                o.uv = v.uv; 
                return o;
            }

            fixed4 frag(v2f i) : SV_Target {
                
                fixed4 col = tex2D(_MainTex, i.uv);
                float3 rgb = col.a > 0 ? col.rgb / col.a : 0;
                rgb = lerp(rgb, _Color, _Intensity);
                return fixed4(rgb * col.a, col.a);
            }
            ENDCG
        }
    } 
}
