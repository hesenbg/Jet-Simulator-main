Shader "Custom/Ocean"
{
    Properties
    {
        _WaveA ("Wave A (dir X, dir Z, steepness, length)", Vector) = (1, 0.2, 0.2, 120)
        _WaveB ("Wave B (dir X, dir Z, steepness, length)", Vector) = (0.6, 1, 0.15, 70)
        _WaveC ("Wave C (dir X, dir Z, steepness, length)", Vector) = (-0.3, 1, 0.1, 35)
        _DeepColor ("Deep Color", Color) = (0.01, 0.09, 0.16, 1)
        _ShallowColor ("Facing Color", Color) = (0.02, 0.22, 0.28, 1)
        _WaveScale ("Wave Size (m)", Float) = 40
        _WaveStrength ("Wave Strength", Range(0, 2)) = 0.5
        _WaveSpeed ("Wave Speed", Float) = 0.15
        _FadeDistance ("Wave Fade Distance", Float) = 4000
        _Reflection ("Reflection", Range(0, 1)) = 0.8
        _SunSharpness ("Sun Sharpness", Float) = 300
        _SunStrength ("Sun Strength", Float) = 2
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _WaveA;
                float4 _WaveB;
                float4 _WaveC;
                half4 _DeepColor;
                half4 _ShallowColor;
                float _WaveScale;
                float _WaveStrength;
                float _WaveSpeed;
                float _FadeDistance;
                float _Reflection;
                float _SunSharpness;
                float _SunStrength;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float fogFactor : TEXCOORD1;
                float3 normalWS : TEXCOORD2;
            };

            float Hash(float2 p)
            {
                float3 q = frac(p.xyx * 0.1031);
                q += dot(q, q.yzx + 33.33);
                return frac((q.x + q.y) * q.z);
            }

            float2 NoiseGradient(float2 p)
            {
                float2 i = floor(p);
                float2 f = frac(p);
                float2 u = f * f * (3 - 2 * f);
                float2 du = 6 * f * (1 - f);

                float a = Hash(i);
                float b = Hash(i + float2(1, 0));
                float c = Hash(i + float2(0, 1));
                float d = Hash(i + float2(1, 1));

                return du * (float2(b - a, c - a) + (a - b - c + d) * u.yx);
            }

            float3 Gerstner(float4 wave, float2 position, inout float3 tangent, inout float3 binormal)
            {
                float2 d = normalize(wave.xy);
                float s = wave.z;
                float k = TWO_PI / wave.w;
                float phase = k * (dot(d, position) - sqrt(9.81 / k) * _Time.y);
                float sine, cosine;
                sincos(phase, sine, cosine);

                tangent += float3(-d.x * d.x * s * sine, d.x * s * cosine, -d.x * d.y * s * sine);
                binormal += float3(-d.x * d.y * s * sine, d.y * s * cosine, -d.y * d.y * s * sine);

                float a = s / k;
                return float3(d.x * a * cosine, a * sine, d.y * a * cosine);
            }

            Varyings vert(Attributes input)
            {
                Varyings output;
                float3 positionWS = TransformObjectToWorld(input.positionOS.xyz);
                float3 tangent = float3(1, 0, 0);
                float3 binormal = float3(0, 0, 1);
                float3 offset = Gerstner(_WaveA, positionWS.xz, tangent, binormal);
                offset += Gerstner(_WaveB, positionWS.xz, tangent, binormal);
                offset += Gerstner(_WaveC, positionWS.xz, tangent, binormal);

                output.positionWS = positionWS + offset;
                output.normalWS = normalize(cross(binormal, tangent));
                output.positionCS = TransformWorldToHClip(output.positionWS);
                output.fogFactor = ComputeFogFactor(output.positionCS.z);
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float2 p = input.positionWS.xz / _WaveScale;
                float t = _Time.y * _WaveSpeed;

                float2 slope = NoiseGradient(p + t * float2(1, 0.6));
                slope += NoiseGradient(p * 2.3 - t * float2(0.8, 1.7)) * 0.6;
                slope += NoiseGradient(p * 5.1 + t * float2(-2.1, 1.3)) * 0.3;

                float distanceToCamera = distance(_WorldSpaceCameraPos, input.positionWS);
                slope *= _WaveStrength * saturate(1 - distanceToCamera / _FadeDistance);

                float3 normal = normalize(normalize(input.normalWS) + float3(-slope.x, 0, -slope.y));
                float3 view = GetWorldSpaceNormalizeViewDir(input.positionWS);

                float facing = saturate(dot(normal, view));
                float fresnel = 0.02 + 0.98 * pow(1 - facing, 5);

                Light light = GetMainLight();
                half3 water = lerp(_DeepColor.rgb, _ShallowColor.rgb, facing);
                water *= light.color * saturate(dot(normal, light.direction)) + SampleSH(normal);

                float3 reflected = reflect(-view, normal);
                reflected.y = abs(reflected.y);
                half3 sky = GlossyEnvironmentReflection(reflected, 0.05, 1);

                float3 halfway = SafeNormalize(light.direction + view);
                half3 sun = light.color * pow(saturate(dot(normal, halfway)), _SunSharpness) * _SunStrength;

                half3 color = lerp(water, sky, fresnel * _Reflection) + sun;
                color = MixFog(color, input.fogFactor);
                return half4(color, 1);
            }
            ENDHLSL
        }
    }
}
