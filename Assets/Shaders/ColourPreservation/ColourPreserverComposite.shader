Shader "Hidden/ColourPreserver/Composite"
{
    Properties
    {
        _MainTex("Main Texture", 2DArray) = "grey" {}
    }

    HLSLINCLUDE

    #pragma target 4.5
    #pragma only_renderers d3d11 vulkan metal

    #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl"
    #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
    #include "Packages/com.unity.render-pipelines.high-definition/Runtime/ShaderLibrary/ShaderVariables.hlsl"
    #include "Packages/com.unity.render-pipelines.high-definition/Runtime/PostProcessing/Shaders/FXAA.hlsl"
    #include "Packages/com.unity.render-pipelines.high-definition/Runtime/PostProcessing/Shaders/RTUpscale.hlsl"

    TEXTURE2D_X(_MainTex);
    TEXTURE2D_X(_PreserveMask);

    float _Intensity;
    float _DebugMask;

    struct Attributes
    {
        uint vertexID : SV_VertexID;
        UNITY_VERTEX_INPUT_INSTANCE_ID
    };

    struct Varyings
    {
        float4 positionCS : SV_POSITION;
        float2 texcoord : TEXCOORD0;
        UNITY_VERTEX_OUTPUT_STEREO
    };

    Varyings Vert(Attributes input)
    {
        Varyings output;

        UNITY_SETUP_INSTANCE_ID(input);
        UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

        output.positionCS = GetFullScreenTriangleVertexPosition(input.vertexID);
        output.texcoord = GetFullScreenTriangleTexCoord(input.vertexID);

        return output;
    }

    float4 CustomPostProcess(Varyings input) : SV_Target
    {
        UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

        float2 uv = ClampAndScaleUVForBilinearPostProcessTexture(input.texcoord);

        float3 sourceColor = SAMPLE_TEXTURE2D_X(
            _MainTex,
            s_linear_clamp_sampler,
            uv
        ).rgb;

        uint2 pixelCoord = uint2(input.positionCS.xy);

        float rawMask = LOAD_TEXTURE2D_X(_PreserveMask, pixelCoord).r;

        if (_DebugMask > 0.5)
            return float4(rawMask.xxx, 1.0);

        float preserveMask = step(0.5, rawMask);

        float3 greyColor = dot(sourceColor, float3(0.2126, 0.7152, 0.0722)).xxx;

        float greyscaleAmount = saturate(_Intensity) * (1.0 - preserveMask);

        float3 finalColor = lerp(sourceColor, greyColor, greyscaleAmount);

        return float4(finalColor, 1.0);
    }

    ENDHLSL

    SubShader
    {
        Pass
        {
            Name "ColourPreserverComposite"

            ZWrite Off
            ZTest Always
            Blend Off
            Cull Off

            HLSLPROGRAM
                #pragma vertex Vert
                #pragma fragment CustomPostProcess
            ENDHLSL
        }
    }

    Fallback Off
}