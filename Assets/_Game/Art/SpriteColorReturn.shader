// The painting in the boss room: a mix of the grey and the colored picture.
// It is Unity's Sprite-Lit-Default with one difference: _Returned says how much of the color is
// back, from 0 (the grey picture) to 1 (the sprite itself). Both pictures have the same size.
Shader "Painter Journey/Sprite Color Return"
{
    Properties
    {
        _MainTex("Sprite", 2D) = "white" {}
        _GreyTex("Grey picture", 2D) = "black" {}
        _Returned("Returned color", Range(0, 1)) = 0
        [HideInInspector] _Color("Tint", Color) = (1,1,1,1)
    }

    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" }

        Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        Pass
        {
            Tags { "LightMode" = "Universal2D" }

            HLSLPROGRAM
            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"

            #pragma vertex ReturnVertex
            #pragma fragment ReturnFragment

            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/ShapeLightShared.hlsl"

            #pragma multi_compile_instancing
            #pragma multi_compile _ DEBUG_DISPLAY
            #pragma multi_compile _ SKINNED_SPRITE

            struct Attributes
            {
                COMMON_2D_INPUTS
                half4 color        : COLOR;
                UNITY_SKINNED_VERTEX_INPUTS
            };

            struct Varyings
            {
                COMMON_2D_LIT_OUTPUTS
                half4 color        : COLOR;
            };

            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Lit2DCommon.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                half _Returned;
            CBUFFER_END

            TEXTURE2D(_GreyTex);

            Varyings ReturnVertex(Attributes input)
            {
                UNITY_SKINNED_VERTEX_COMPUTE(input);
                SetUpSpriteInstanceProperties();
                input.positionOS = UnityFlipSprite(input.positionOS, unity_SpriteProps.xy);

                Varyings o = CommonLitVertex(input);
                o.color = input.color * _Color * unity_SpriteColor;
                return o;
            }

            half4 ReturnFragment(Varyings input) : SV_Target
            {
                half4 full = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv);
                half3 grey = SAMPLE_TEXTURE2D(_GreyTex, sampler_MainTex, input.uv).rgb;

                // Mixed as the eye sees it: at 0.5 it looks half colored. The project works in
                // linear color, where the same mix would look too bright.
                half3 mixed = SRGBToLinear(lerp(LinearToSRGB(grey), LinearToSRGB(full.rgb), _Returned));

                SurfaceData2D surfaceData;
                InputData2D inputData;
                InitializeSurfaceData(input.color.rgb * mixed, input.color.a * full.a, half4(1, 1, 1, 1), half3(0, 0, 1), surfaceData);
                InitializeInputData(input.uv, input.lightingUV, inputData);
                return CombinedShapeLightShared(surfaceData, inputData);
            }
            ENDHLSL
        }
    }
}
