Shader "Warownia/URP2D/WaterReflection"
{
    Properties
    {
        [MainTexture] _MainTex ("Sprite Texture", 2D) = "white" {}
        [MainColor] _Color ("Reflection Tint", Color) = (0.03, 0.07, 0.10, 0.65)
        _WaveSpeed ("Wave Speed", Float) = 1.4
        _WaveFreq ("Wave Frequency", Float) = 11.0
        _WaveAmp ("Wave Amplitude", Float) = 0.011
        _IsFire ("Fire Shimmer Mode (0=Dark Silhouette, 1=Fire Bars)", Float) = 0.0
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "RenderType" = "Transparent"
            "RenderPipeline" = "UniversalPipeline"
            "IgnoreProjector" = "True"
        }

        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        Pass
        {
            Name "Universal2D"
            Tags { "LightMode" = "Universal2D" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float3 positionOS : POSITION;
                float4 color      : COLOR;
                float2 uv         : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv         : TEXCOORD0;
                float3 positionWS : TEXCOORD1;
            };

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _Color;
                float _WaveSpeed;
                float _WaveFreq;
                float _WaveAmp;
                float _IsFire;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                VertexPositionInputs pos = GetVertexPositionInputs(IN.positionOS);
                OUT.positionCS = pos.positionCS;
                OUT.positionWS = pos.positionWS;
                OUT.uv = IN.uv;
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float t = _Time.y * _WaveSpeed;
                float wobble = sin(IN.positionWS.y * _WaveFreq + t) * _WaveAmp;
                wobble += sin(IN.positionWS.y * (_WaveFreq * 1.85) - t * 1.25) * (_WaveAmp * 0.42);
                float2 warpedUv = IN.uv + float2(wobble, 0.0);

                half4 tex = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, warpedUv);

                if (_IsFire > 0.5)
                {
                    // Warm flickering amber firelight bars dancing on dark lake ripples
                    float bars = sin(IN.positionWS.y * 15.0 + sin(IN.positionWS.x * 2.2 + t) * 2.2 + t * 1.35);
                    float shimmer = smoothstep(0.18, 0.84, bars * 0.5 + 0.5);
                    float flicker = 0.80 + 0.20 * sin(_Time.y * 5.8 + IN.positionWS.x) * cos(_Time.y * 3.7);
                    half3 col = _Color.rgb * (0.75 + 0.55 * shimmer) * flicker;
                    half alpha = tex.a * _Color.a * (0.28 + 0.72 * shimmer) * flicker;
                    return half4(col, alpha);
                }
                else
                {
                    // Deep dark wavy tree reflection silhouette over steel-blue water
                    float band = 0.72 + 0.28 * sin(IN.positionWS.y * 14.0 + t * 1.1);
                    half lum = dot(tex.rgb, half3(0.299, 0.587, 0.114));
                    half3 col = _Color.rgb * (0.45 + 0.55 * lum);
                    half alpha = tex.a * _Color.a * band;
                    return half4(col, alpha);
                }
            }
            ENDHLSL
        }
    }
}
