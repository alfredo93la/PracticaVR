Shader "Practica/Espejo"
{
    Properties
    {
        _MainTex ("Reflejo", 2D) = "white" {}
        _Tint ("Tinte", Color) = (0.92, 0.95, 0.97, 1)
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" }

        Pass
        {
            Name "Espejo"

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float4 positionNDC : TEXCOORD0;
            };

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
                half4 _Tint;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                VertexPositionInputs pos = GetVertexPositionInputs(IN.positionOS.xyz);
                Varyings OUT;
                OUT.positionCS = pos.positionCS;
                OUT.positionNDC = pos.positionNDC;
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                // Se voltea en X porque la cámara del reflejo no está invertida.
                float2 uv = IN.positionNDC.xy / IN.positionNDC.w;
                uv.x = 1.0 - uv.x;
                return SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv) * _Tint;
            }
            ENDHLSL
        }
    }
}
