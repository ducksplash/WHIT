Shader "Hidden/ColourPreserver/Mask"
{
    Properties
    {
        _UseDepth("Use Depth", Float) = 1
    }

    SubShader
    {
        Tags { "RenderPipeline" = "HDRenderPipeline" }

        Pass
        {
            Name "ColourPreserverMask"
            ZWrite Off
            ZTest Always
            Cull Off
            Blend Off
            ColorMask R

            HLSLPROGRAM
            #pragma target 4.5
            #pragma only_renderers d3d11 vulkan metal
            #pragma vertex MaskVert
            #pragma fragment MaskFrag

            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl"
            #include "Packages/com.unity.render-pipelines.high-definition/Runtime/ShaderLibrary/ShaderVariables.hlsl"

            float _UseDepth;

            struct MaskAttributes
            {
                float3 positionOS : POSITION;
            };

            struct MaskVaryings
            {
                float4 positionCS : SV_POSITION;
            };

            MaskVaryings MaskVert(MaskAttributes input)
            {
                MaskVaryings output;
                output.positionCS = TransformObjectToHClip(input.positionOS);
                return output;
            }

            float4 MaskFrag(MaskVaryings input) : SV_Target
            {
                if (_UseDepth > 0.5)
                {
                    float sceneDepth = LOAD_TEXTURE2D_X(_CameraDepthTexture, uint2(input.positionCS.xy)).r;

                    if (input.positionCS.z < sceneDepth * 0.995)
                        discard;
                }

                return float4(1.0, 0.0, 0.0, 1.0);
            }
            ENDHLSL
        }
    }

    Fallback Off
}