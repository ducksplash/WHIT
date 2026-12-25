Shader "Custom/HDRP/DanceFloor"
{
    Properties
    {
        _CellMap("Cell Map", 2D) = "black" {}
        _GridSize("Grid Size (Columns, Rows)", Vector) = (8, 4, 0, 0)
        _Intensity("Intensity", Float) = 2
        _GapWidth("Gap Width", Range(0, 0.45)) = 0.04
        _EdgeSoftness("Edge Softness", Range(0.0001, 0.2)) = 0.01
        _GapColor("Gap Color", Color) = (0.02, 0.02, 0.02, 1)
    }

    SubShader
    {
        Tags { "RenderPipeline" = "HDRenderPipeline" "RenderType" = "Opaque" "Queue" = "Geometry" }

        Pass
        {
            Name "ForwardOnly"
            Tags { "LightMode" = "ForwardOnly" }

            Cull Back
            ZWrite On
            ZTest LEqual

            HLSLPROGRAM
            #pragma target 4.5
            #pragma only_renderers d3d11 playstation xboxone xboxseries vulkan metal switch
            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl"
            #include "Packages/com.unity.render-pipelines.high-definition/Runtime/ShaderLibrary/ShaderVariables.hlsl"

            TEXTURE2D(_CellMap);

            CBUFFER_START(UnityPerMaterial)
                float4 _CellMap_ST;
                float4 _GridSize;
                float4 _GapColor;
                float _Intensity;
                float _GapWidth;
                float _EdgeSoftness;
            CBUFFER_END

            struct Attributes
            {
                float3 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                float3 positionRWS = TransformObjectToWorld(input.positionOS);
                output.positionCS = TransformWorldToHClip(positionRWS);
                output.uv = input.uv;
                return output;
            }

            float4 Frag(Varyings input) : SV_Target
            {
                float2 grid = max(_GridSize.xy, 1.0);
                float2 scaledUV = saturate(input.uv) * grid;
                float2 cellFloat = min(floor(scaledUV), grid - 1.0);
                float2 local = scaledUV - cellFloat;

                float2 edge = min(local, 1.0 - local);
                float edgeDistance = min(edge.x, edge.y);
                float cellMask = smoothstep(_GapWidth, _GapWidth + _EdgeSoftness, edgeDistance);

                uint2 cellCoord = uint2(cellFloat);
                float3 cellColor = LOAD_TEXTURE2D(_CellMap, cellCoord).rgb * _Intensity;

                float3 finalColor = lerp(_GapColor.rgb, cellColor, cellMask);
                finalColor *= GetCurrentExposureMultiplier();

                return float4(finalColor, 1.0);
            }
            ENDHLSL
        }
    }
}