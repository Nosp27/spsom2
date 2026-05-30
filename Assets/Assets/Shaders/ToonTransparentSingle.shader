Shader "Custom/URPToonOutlineBloom_FinalDepthFix"
{
    Properties
    {
        [Header(Base Color)]
        _MainTex ("Main Texture (Palette)", 2D) = "white" {}
        _Color ("Base Tint & Alpha", Color) = (1,1,1,1)
        _DitherSize ("Dither Dot Size", Range(1, 10)) = 1.0

        [Header(Toon Lighting)]
        _LightThreshold ("Light Threshold", Range(0, 1)) = 0.5
        _LightSmoothness ("Light Smoothness", Range(0.001, 0.5)) = 0.01
        _ShadowIntensity ("Shadow Intensity", Range(0, 1)) = 0.3

        [Header(Bloom or Emission)]
        [NoScaleOffset] _EmissionMap ("Emission Map (Glow Mask)", 2D) = "white" {}
        [HDR] _EmissionColor ("Emission Color (Bloom multiplier)", Color) = (0,0,0,0)

        [Header(Subtle Line Art)]
        _OutlineColor ("Outline Color", Color) = (0, 0, 0, 1)
        _OutlineThickness ("Outline Thickness", Range(0, 0.8)) = 0.02
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }
        LOD 100

        // ----------------------------------------------------------------
        // PASS 1: CORE OBJECT MESH
        // ----------------------------------------------------------------
        Pass
        {
            Name "ToonForward"
            Tags { "LightMode"="UniversalForward" }
            Cull Back
            ZWrite On
            ZTest LEqual

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile _ _SHADOWS_SOFT

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                float2 uv         : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 normalWS   : TEXCOORD0;
                float3 positionWS : TEXCOORD1;
                float2 uv         : TEXCOORD1_32;
                float4 screenPos  : TEXCOORD4;
            };

            Texture2D _MainTex;
            SamplerState sampler_MainTex;
            Texture2D _EmissionMap;
            SamplerState sampler_EmissionMap;

            float4 _Color; 
            float _DitherSize;
            float _LightThreshold;
            float _LightSmoothness;
            float _ShadowIntensity;
            float4 _EmissionColor;

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.uv = input.uv;
                output.screenPos = ComputeScreenPos(output.positionCS);
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                half4 texColor = _MainTex.Sample(sampler_MainTex, input.uv);
                
                float2 screenSpaceUV = (input.screenPos.xy / input.screenPos.w) * _ScreenParams.xy;
                screenSpaceUV /= max(1.0, _DitherSize);
                
                const float ditherMatrix[16] = {
                    1.0 / 17.0,  9.0 / 17.0,  3.0 / 17.0,  11.0 / 17.0,
                    13.0 / 17.0, 5.0 / 17.0,  15.0 / 17.0, 7.0 / 17.0,
                    4.0 / 17.0,  12.0 / 17.0, 2.0 / 17.0,  10.0 / 17.0,
                    16.0 / 17.0, 8.0 / 17.0,  14.0 / 17.0, 6.0 / 17.0
                };
                
                uint index = (uint(screenSpaceUV.x) % 4) * 4 + (uint(screenSpaceUV.y) % 4);
                clip((texColor.a * _Color.a) - ditherMatrix[index]);

                float4 shadowCoord = TransformWorldToShadowCoord(input.positionWS);
                Light mainLight = GetMainLight(shadowCoord);

                float3 normal = normalize(input.normalWS);
                float NdotL = dot(normal, mainLight.direction);
                float halfLambert = NdotL * 0.5 + 0.5;

                float toonLight = smoothstep(_LightThreshold - _LightSmoothness, _LightThreshold + _LightSmoothness, halfLambert);
                float finalLightStep = toonLight * mainLight.shadowAttenuation;

                float3 shadowColor = (texColor.rgb * _Color.rgb) * _ShadowIntensity;
                float3 diffuseColor = lerp(shadowColor, (texColor.rgb * _Color.rgb), finalLightStep) * mainLight.color;
                
                float3 emitTex = _EmissionMap.Sample(sampler_EmissionMap, input.uv).rgb;
                return half4(diffuseColor + (emitTex * _EmissionColor.rgb), 1.0);
            }
            ENDHLSL
        }

        // ----------------------------------------------------------------
        // PASS 2: SUBTLE OUTLINE
        // ----------------------------------------------------------------
        Pass
        {
            Name "Outline"
            Tags { "LightMode"="UniversalForwardOnly" }
            Cull Front 
            ZWrite On
            ZTest LEqual

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float4 screenPos  : TEXCOORD0;
            };

            float4 _OutlineColor;
            float _OutlineThickness;
            float4 _Color; 
            float _DitherSize;

            Varyings vert(Attributes input)
            {
                Varyings output;
                float3 positionWS = TransformObjectToWorld(input.positionOS.xyz);
                float3 positionVS = TransformWorldToView(positionWS);
                float3 normalVS = TransformWorldToViewDir(TransformObjectToWorldNormal(input.normalOS));
                
                normalVS.z = -0.1; 
                normalVS = normalize(normalVS);
                
                float3 extrudedVS = positionVS + (normalVS * _OutlineThickness * 0.1 * (-positionVS.z));
                output.positionCS = mul(glstate_matrix_projection, float4(extrudedVS, 1.0));
                
                #if defined(UNITY_REVERSED_Z)
                    output.positionCS.z -= 0.00003 * output.positionCS.w;
                #else
                    output.positionCS.z += 0.00003 * output.positionCS.w;
                #endif

                output.screenPos = ComputeScreenPos(output.positionCS);
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float2 screenSpaceUV = (input.screenPos.xy / input.screenPos.w) * _ScreenParams.xy;
                screenSpaceUV /= max(1.0, _DitherSize);
                
                const float ditherMatrix[16] = {
                    1.0 / 17.0,  9.0 / 17.0,  3.0 / 17.0,  11.0 / 17.0,
                    13.0 / 17.0, 5.0 / 17.0,  15.0 / 17.0, 7.0 / 17.0,
                    4.0 / 17.0,  12.0 / 17.0, 2.0 / 17.0,  10.0 / 17.0,
                    16.0 / 17.0, 8.0 / 17.0,  14.0 / 17.0, 6.0 / 17.0
                };
                
                uint index = (uint(screenSpaceUV.x) % 4) * 4 + (uint(screenSpaceUV.y) % 4);
                clip(_Color.a - ditherMatrix[index]);

                return half4(_OutlineColor.rgb, 1.0);
            }
            ENDHLSL
        }

        // ----------------------------------------------------------------
        // PASS 3: FORCED DEPTH ONLY PASS
        // ----------------------------------------------------------------
        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode"="DepthOnly" }

            Cull Back
            ZWrite On
            ColorMask 0

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS   : POSITION;
                float2 uv           : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS   : SV_POSITION;
                float2 uv           : TEXCOORD0;
            };

            Texture2D _MainTex;
            SamplerState sampler_MainTex;
            float4 _Color;

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                // FORCE COMPILER ACTION: Sampling the texture and clipping 
                // forces URP to retain this pass instead of optimizing it away.
                half4 c = _MainTex.Sample(sampler_MainTex, input.uv);
                clip(c.a * _Color.a - 0.01);
                return 0;
            }
            ENDHLSL
        }
    }
    FallBack "Universal Render Pipeline/SimpleLit"
}