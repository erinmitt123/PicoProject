// Shadows on the real floor for mixed reality. Drawn on an invisible plane at the floor's height, it writes
// black with an alpha only where the key light is blocked, so passthrough is darkened under virtual
// furniture and left untouched elsewhere. With a texture it also draws a soft contact shadow (a blob under
// a piece's footprint), which grounds pieces where the shadow map is too coarse to.
Shader "PaletteRoom/Shadow Catcher"
{
    Properties
    {
        _MainTex ("Contact shape (alpha)", 2D) = "black" {}
        _ShadowAlpha ("Cast shadow darkness", Range(0, 1)) = 0.45
        _ContactAlpha ("Contact shadow darkness", Range(0, 1)) = 0
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-50" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }

        Pass
        {
            Name "ShadowCatcher"
            Tags { "LightMode" = "UniversalForward" }
            ZWrite Off
            ZTest LEqual
            Cull Off
            // Color goes to black; alpha is written as is, so passthrough behind is dimmed by exactly that much.
            Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
                half _ShadowAlpha;
                half _ContactAlpha;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float2 uv : TEXCOORD1;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings vert(Attributes input)
            {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                output.uv = TRANSFORM_TEX(input.uv, _MainTex);
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                half alpha = 0;
                if (_ShadowAlpha > 0)
                {
                    float4 shadowCoord = TransformWorldToShadowCoord(input.positionWS);
                    Light light = GetMainLight(shadowCoord, input.positionWS, half4(1, 1, 1, 1));
                    alpha = (1 - light.shadowAttenuation) * _ShadowAlpha;
                }
                if (_ContactAlpha > 0)
                    alpha = max(alpha, SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv).a * _ContactAlpha);
                return half4(0, 0, 0, alpha);
            }
            ENDHLSL
        }
    }
}
