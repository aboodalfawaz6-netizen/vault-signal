// EMP dalgası: arkasındaki görüntüyü (kameranın o ana dek çizdiği katmanlar) halka boyunca büker.
Shader "VaultSignal/Shockwave"
{
    Properties
    {
        [MainTexture] _MainTex("Ring", 2D) = "white" {}
        _Strength("Distortion", Range(0, 0.2)) = 0.05
        _Glow("Edge Color", Color) = (0.3, 0.9, 1, 1)
        [HideInInspector] _Color("Tint", Color) = (1,1,1,1)
    }
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" }
        Blend SrcAlpha OneMinusSrcAlpha, Zero One
        Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"
            #pragma vertex Vert
            #pragma fragment Frag
            struct Attributes { float3 positionOS : POSITION; half4 color : COLOR; float2 uv : TEXCOORD0; };
            struct Varyings { float4 positionCS : SV_POSITION; half4 color : COLOR; float2 uv : TEXCOORD0; float2 screen : TEXCOORD1; };
            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            TEXTURE2D(_CameraSortingLayerTexture); SAMPLER(sampler_CameraSortingLayerTexture);
            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                half4 _Glow;
                half _Strength;
            CBUFFER_END
            Varyings Vert(Attributes input)
            {
                Varyings o;
                SetUpSpriteInstanceProperties();
                o.positionCS = TransformObjectToHClip(input.positionOS);
                o.screen = ComputeScreenPos(o.positionCS / o.positionCS.w).xy;
                o.uv = input.uv;
                o.color = input.color * unity_SpriteColor;
                return o;
            }
            half4 Frag(Varyings input) : SV_Target
            {
                half ring = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv).a;
                float2 away = input.uv - 0.5;
                half3 bent = SAMPLE_TEXTURE2D(_CameraSortingLayerTexture, sampler_CameraSortingLayerTexture, input.screen - away * ring * _Strength).rgb;
                return half4(bent + _Glow.rgb * ring * ring * 1.5 * input.color.a, saturate(ring * 4) * input.color.a);
            }
            ENDHLSL
        }
    }
}
