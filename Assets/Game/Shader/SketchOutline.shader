Shader "Custom/SketchOutline"
{
    Properties
    {
        _Thickness ("Thickness", Range(0.5, 4)) = 1.2
        _DepthThreshold ("Depth Threshold", Range(0.001, 1)) = 0.06
        _NormalThreshold ("Normal Threshold", Range(0.01, 2)) = 0.4
        _LineColor ("Line Color", Color) = (0.08, 0.07, 0.06, 1)
        _FadeDistance ("Fade Distance", Float) = 25
        _Wobble ("Wobble (pixel)", Range(0, 3)) = 1
        _WobbleFps ("Wobble FPS", Range(1, 24)) = 8
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }
        ZWrite Off ZTest Always Cull Off

        Pass
        {
            Name "SketchOutline"

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareNormalsTexture.hlsl"

            float _Thickness, _DepthThreshold, _NormalThreshold, _FadeDistance, _Wobble, _WobbleFps;
            float4 _LineColor;

            float Hash(float2 p) { return frac(sin(dot(p, float2(12.9898, 78.233))) * 43758.5453); }

            float Depth(float2 uv) { return LinearEyeDepth(SampleSceneDepth(uv), _ZBufferParams); }

            half4 Frag(Varyings i) : SV_Target
            {
                float2 uv = i.texcoord;
                half4 col = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv);

                // goyang garis ala sketsa (berubah per "frame gambar")
                float t = floor(_Time.y * _WobbleFps);
                float2 cell = floor(uv * 60.0);
                float2 wob = float2(Hash(cell + t), Hash(cell + t + 7.3)) - 0.5;
                float2 suv = uv + wob * _Wobble / _ScreenParams.xy;

                float2 px = _Thickness / _ScreenParams.xy;
                float2 o1 = float2(px.x, 0), o2 = float2(0, px.y);

                // tepi dari depth
                float d0 = Depth(suv);
                float dSum = abs(Depth(suv + o1) - d0) + abs(Depth(suv - o1) - d0)
                           + abs(Depth(suv + o2) - d0) + abs(Depth(suv - o2) - d0);
                float depthEdge = step(_DepthThreshold, dSum / max(d0, 0.001));

                // tepi dari normal (sudut dinding/lantai)
                float3 n0 = SampleSceneNormals(suv);
                float nSum = (1 - dot(n0, SampleSceneNormals(suv + o1)))
                           + (1 - dot(n0, SampleSceneNormals(suv - o1)))
                           + (1 - dot(n0, SampleSceneNormals(suv + o2)))
                           + (1 - dot(n0, SampleSceneNormals(suv - o2)));
                float normalEdge = step(_NormalThreshold, nSum);

                float edge = saturate(depthEdge + normalEdge);
                edge *= saturate(1 - d0 / _FadeDistance);   // makin jauh makin tipis

                col.rgb = lerp(col.rgb, _LineColor.rgb, edge * _LineColor.a);
                return col;
            }
            ENDHLSL
        }
    }
}