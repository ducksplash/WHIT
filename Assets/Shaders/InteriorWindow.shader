Shader "Custom/HDRP/InteriorWindow"
{
    Properties
    {
        _Cube("Room Cubemap", Cube) = "" {}
        _RoomDepth("Room Depth", Range(0.1, 4)) = 1
        _Brightness("Brightness", Float) = 1
        _Tint("Tint", Color) = (1, 1, 1, 1)
        _RotationX("Cubemap Rotation X", Range(-180, 180)) = 0
        _RotationY("Cubemap Rotation Y", Range(-180, 180)) = 0
        _RotationZ("Cubemap Rotation Z", Range(-180, 180)) = 0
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

            TEXTURECUBE(_Cube);
            SAMPLER(sampler_Cube);

            CBUFFER_START(UnityPerMaterial)
                float4 _Tint;
                float _RoomDepth;
                float _Brightness;
                float _RotationX;
                float _RotationY;
                float _RotationZ;
            CBUFFER_END

            struct Attributes
            {
                float3 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionOS : TEXCOORD0;
            };

            float3 RotateLookup(float3 v)
            {
                float3 angles = radians(float3(_RotationX, _RotationY, _RotationZ));

                float sx, cx, sy, cy, sz, cz;
                sincos(angles.x, sx, cx);
                sincos(angles.y, sy, cy);
                sincos(angles.z, sz, cz);

                float3x3 rotY = float3x3(
                    cy, 0.0, sy,
                    0.0, 1.0, 0.0,
                    -sy, 0.0, cy);

                float3x3 rotX = float3x3(
                    1.0, 0.0, 0.0,
                    0.0, cx, -sx,
                    0.0, sx, cx);

                float3x3 rotZ = float3x3(
                    cz, -sz, 0.0,
                    sz, cz, 0.0,
                    0.0, 0.0, 1.0);

                return mul(rotZ, mul(rotX, mul(rotY, v)));
            }

            Varyings Vert(Attributes input)
            {
                Varyings output;
                float3 positionRWS = TransformObjectToWorld(input.positionOS);
                output.positionCS = TransformWorldToHClip(positionRWS);
                output.positionOS = input.positionOS;
                return output;
            }

            float4 Frag(Varyings input) : SV_Target
            {
                float3 cameraOS = TransformWorldToObject(float3(0.0, 0.0, 0.0));
                float3 origin = input.positionOS;
                float3 direction = origin - cameraOS;

                float3 boxMin = float3(-0.5, -0.5, 0.0);
                float3 boxMax = float3(0.5, 0.5, _RoomDepth);

                float3 tA = (boxMin - origin) / direction;
                float3 tB = (boxMax - origin) / direction;
                float3 tFar = max(tA, tB);
                float t = min(min(tFar.x, tFar.y), tFar.z);

                float3 hit = origin + direction * t;
                float3 center = (boxMin + boxMax) * 0.5;
                float3 halfExtents = (boxMax - boxMin) * 0.5;
                float3 lookup = RotateLookup((hit - center) / halfExtents);

                float3 color = SAMPLE_TEXTURECUBE_LOD(_Cube, sampler_Cube, lookup, 0).rgb;
                color *= _Tint.rgb * _Brightness;
                color *= GetCurrentExposureMultiplier();

                return float4(color, 1.0);
            }
            ENDHLSL
        }
    }
}