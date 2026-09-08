Shader "Custom/PSXVertexLit"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        [HDR] _AmbientColor ("Ambient/Shadow Color", Color) = (0.2,0.2,0.25,1)
        _GeoResolution ("Vertex Snap Resolution", Float) = 100
        [Toggle] _SnapEnabled ("Enable Vertex Snapping", Float) = 1
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "LightMode"="UniversalForward" }
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS_CASCADE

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
                float4 positionHCS : SV_POSITION;
                noperspective float2 uv : TEXCOORD0; // affine UVs, PS1-style
                float3 color : COLOR;                // baked per-vertex lighting
            };

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            float4 _MainTex_ST;
            float4 _Color;
            float4 _AmbientColor;
            float _GeoResolution;
            float _SnapEnabled;

            Varyings vert(Attributes IN)
            {
                Varyings OUT;

                // --- vertex position ---
                VertexPositionInputs posInputs = GetVertexPositionInputs(IN.positionOS.xyz);
                float4 clipPos = posInputs.positionCS;

                // --- PS1 vertex snapping (jitter) ---
                if (_SnapEnabled > 0.5)
                {
                    float4 snapped = clipPos;
                    snapped.xyz = clipPos.xyz / clipPos.w; // to NDC
                    snapped.xy = floor(snapped.xy * _GeoResolution) / _GeoResolution;
                    snapped.xyz *= clipPos.w; // back to clip space
                    clipPos = snapped;
                }
                OUT.positionHCS = clipPos;

                // --- affine UVs ---
                OUT.uv = TRANSFORM_TEX(IN.uv, _MainTex);

                // --- per-vertex lighting ---
                float3 worldPos = posInputs.positionWS;
                float3 worldNormal = TransformObjectToWorldNormal(IN.normalOS);

                Light mainLight = GetMainLight();
                float3 lighting = mainLight.color * saturate(dot(worldNormal, mainLight.direction));

                #ifdef _ADDITIONAL_LIGHTS
                int additionalLightsCount = GetAdditionalLightsCount();
                for (int i = 0; i < additionalLightsCount; i++)
                {
                    Light light = GetAdditionalLight(i, worldPos);
                    float atten = light.distanceAttenuation * light.shadowAttenuation;
                    lighting += light.color * saturate(dot(worldNormal, light.direction)) * atten;
                }
                #endif

                lighting += _AmbientColor.rgb; // flat ambient, no SH gradients (keeps it flat-shaded/retro)

                OUT.color = lighting;
                return OUT;
            }

            float4 frag(Varyings IN) : SV_Target
            {
                float4 tex = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, IN.uv);
                float3 finalColor = tex.rgb * IN.color * _Color.rgb;
                return float4(finalColor, tex.a * _Color.a);
            }
            ENDHLSL
        }
    }
}