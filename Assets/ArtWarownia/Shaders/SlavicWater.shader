Shader "Warownia/URP2D/SlavicWater"
{
    Properties
    {
        [MainTexture] _MainTex ("Sprite Texture", 2D) = "white" {}
        [MainColor] _Color ("Tint", Color) = (1,1,1,1)
        _DeepColor ("Deep Water Color", Color) = (0.06, 0.11, 0.16, 1)
        _ShallowColor ("Shallow / Crest Color", Color) = (0.18, 0.28, 0.35, 1)
        _HighlightColor ("Wave Glint Color", Color) = (0.38, 0.50, 0.58, 1)
        _WaveSpeed ("Wave Speed", Float) = 0.48
        _WaveScale ("Wave Scale", Float) = 1.75
        _CampfirePos ("Campfire World Pos", Vector) = (0.4, 0.55, 0, 0)
        _CampfireColor ("Campfire Reflection Color", Color) = (1.0, 0.52, 0.16, 1)
        _CampfireStrength ("Campfire Reflection Strength", Float) = 0.72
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
                float4 color      : COLOR;
                float2 uv         : TEXCOORD0;
                float3 positionWS : TEXCOORD1;
            };

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _Color;
                float4 _DeepColor;
                float4 _ShallowColor;
                float4 _HighlightColor;
                float _WaveSpeed;
                float _WaveScale;
                float4 _CampfirePos;
                float4 _CampfireColor;
                float _CampfireStrength;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                VertexPositionInputs pos = GetVertexPositionInputs(IN.positionOS);
                OUT.positionCS = pos.positionCS;
                OUT.positionWS = pos.positionWS;
                OUT.uv = IN.uv;
                OUT.color = IN.color * _Color;
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                half4 tex = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, IN.uv);
                float t = _Time.y * _WaveSpeed;
                float2 p = IN.positionWS.xy * _WaveScale;

                // Slow organic multi-layered lake swells (seamless world-space)
                float w1 = sin(p.x * 1.10 + p.y * 0.55 + t * 1.10);
                float w2 = sin(p.x * -0.72 + p.y * 1.60 - t * 0.80 + w1 * 0.65);
                float w3 = sin((p.x * 0.42 + p.y * 2.35) + t * 0.55);
                float wave = (w1 * 0.42 + w2 * 0.38 + w3 * 0.20) * 0.5 + 0.5;

                // Soft wave crests + crisp slender specular glints
                float crest = smoothstep(0.64, 0.85, wave);
                float thinHighlight = smoothstep(0.81, 0.94, wave) * 0.55;

                // Lighter cold steel near island shores, darker abyss further out
                float distCenter = length(IN.positionWS.xy * float2(0.062, 0.095));
                float depthFactor = saturate(distCenter);

                float3 waterCol = lerp(_ShallowColor.rgb, _DeepColor.rgb, saturate(depthFactor * 0.62 + (1.0 - wave) * 0.42));
                waterCol = lerp(waterCol, _HighlightColor.rgb, crest * 0.34 + thinHighlight * 0.42);

                // Horizontal animated ripple bands
                float fineRipple = sin(IN.positionWS.y * 13.0 + sin(IN.positionWS.x * 1.9 + t * 1.2) * 2.4 + t * 1.3);
                float rippleLine = smoothstep(0.84, 0.98, fineRipple);
                waterCol += _HighlightColor.rgb * rippleLine * 0.14;

                // Warm flickering campfire shimmer dancing along wave crests on nearby water
                float2 toFire = IN.positionWS.xy - _CampfirePos.xy;
                float fireDist = length(toFire * float2(0.75, 0.95));
                float fireFalloff = exp(-fireDist * 0.095);
                float flicker = 0.80 + 0.20 * sin(_Time.y * 5.8) * cos(_Time.y * 3.4);
                float fireRipple = smoothstep(0.45, 0.88, fineRipple * 0.5 + 0.5) * smoothstep(0.50, 0.86, wave);
                waterCol += _CampfireColor.rgb * fireRipple * fireFalloff * _CampfireStrength * flicker;

                return half4(waterCol, tex.a * IN.color.a);
            }
            ENDHLSL
        }
    }
}
