// A vertical gradient for the sky quad: top colour at the top edge, bottom colour at the bottom edge.
Shader "RadialPrototype/Sky Gradient"
{
    Properties
    {
        _TopColor ("Top", Color) = (0.36, 0.58, 0.55, 1)
        _BottomColor ("Bottom", Color) = (0.8, 0.86, 0.56, 1)
    }

    SubShader
    {
        Tags { "RenderType" = "Background" "Queue" = "Background" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
        ZWrite Off
        Cull Off

        Pass
        {
            Name "Sky"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _TopColor;
                half4 _BottomColor;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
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
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                return lerp(_BottomColor, _TopColor, saturate(input.uv.y));
            }
            ENDHLSL
        }
    }
}
