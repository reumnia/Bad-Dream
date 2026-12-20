Shader "Custom/DistanceBlur"
{
    Properties
    {
        _BlurStart ("Blur Start (m)", Float) = 5
        _BlurEnd ("Blur End (m)", Float) = 14
        _MaxRadius ("Max Radius (pixel)", Range(0, 8)) = 3
        _FogColor ("Fog Color", Color) = (0.05, 0.05, 0.06, 1)
        _FogAmount ("Fog Amount", Range(0, 1)) = 0.35
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }
        ZWrite Off ZTest Always Cull Off

        Pass
        {
            Name "DistanceBlur"

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

            float _BlurStart, _BlurEnd, _MaxRadius, _FogAmount;
            float4 _FogColor;

            half4 Frag(Varyings i) : SV_Target
            {
                float2 uv = i.texcoord;
                float depth = LinearEyeDepth(SampleSceneDepth(uv), _ZBufferParams);
                float k = smoothstep(_BlurStart, _BlurEnd, depth);

                half4 col = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv);
                if (k <= 0.001) return col;

                float2 r = (_MaxRadius * k) / _ScreenParams.xy;

                // 12 sampel melingkar (ringan untuk M1)
                half3 sum = col.rgb;
                const float2 dirs[12] = {
                    float2(1,0), float2(0.87,0.5), float2(0.5,0.87), float2(0,1),
                    float2(-0.5,0.87), float2(-0.87,0.5), float2(-1,0), float2(-0.87,-0.5),
                    float2(-0.5,-0.87), float2(0,-1), float2(0.5,-0.87), float2(0.87,-0.5)
                };
                [unroll] for (int s = 0; s < 12; s++)
                {
                    float scale = (s % 2 == 0) ? 1.0 : 0.55;   // 2 cincin
                    sum += SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv + dirs[s] * r * scale).rgb;
                }
                col.rgb = sum / 13.0;

                // kabut tipis di kejauhan
                col.rgb = lerp(col.rgb, _FogColor.rgb, k * _FogAmount);
                return col;
            }
            ENDHLSL
        }
    }
}