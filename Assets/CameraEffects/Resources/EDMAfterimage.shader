Shader "Hidden/IMDM327/BuiltIn/EDMAfterimage"
{
    Properties
    {
        _MainTex ("Current Frame", 2D) = "black" {}
        _History ("Previous Frame", 2D) = "black" {}
        _Decay ("Decay", Float) = 0
    }

    SubShader
    {
        Cull Off
        ZWrite Off
        ZTest Always

        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment Frag
            #include "UnityCG.cginc"

            sampler2D_half _MainTex;
            sampler2D_half _History;
            float4 _MainTex_TexelSize;
            float _Decay;

            half4 Frag(v2f_img input) : SV_Target
            {
                float2 sourceUV = input.uv;
                #if UNITY_UV_STARTS_AT_TOP
                if (_MainTex_TexelSize.y < 0)
                    sourceUV.y = 1 - sourceUV.y;
                #endif

                half4 current = tex2D(_MainTex, sourceUV);
                if (_Decay <= 0)
                    return current;

                half3 previous = tex2D(_History, input.uv).rgb;
                return half4(max(current.rgb, previous * _Decay), current.a);
            }
            ENDCG
        }
    }
}
