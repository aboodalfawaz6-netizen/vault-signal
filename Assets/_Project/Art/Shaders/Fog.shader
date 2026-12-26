// Işıklı sis: iki gürültü katmanı ters yönlerde kayar. Rengi ışık dokusundan gelir,
// bu yüzden sis yalnızca lambaların ve fenerlerin içinde görünür (hacimsel ışık hissi).
Shader "VaultSignal/Fog"
{
    Properties
    {
        [MainTexture] _MainTex("Noise", 2D) = "white" {}
        _Density("Density", Range(0, 1)) = 0.2
        _Ambient("Ambient Color", Color) = (0.03, 0.05, 0.08, 1)
        _Scale("World Scale", Float) = 0.09
        _Speed("Drift Speed", Vector) = (0.012, 0.005, -0.008, 0.01)
        [HideInInspector] _Color("Tint", Color) = (1,1,1,1)
    }
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" }
        Blend One One, Zero One
        Cull Off ZWrite Off
        Pass
        {
            Tags { "LightMode" = "Universal2D" }
            HLSLPROGRAM
            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"
            #pragma vertex Vert
            #pragma fragment Frag
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/ShapeLightShared.hlsl"
            struct Attributes { float3 positionOS : POSITION; half4 color : COLOR; };
            struct Varyings { float4 positionCS : SV_POSITION; half4 color : COLOR; float2 world : TEXCOORD0; float2 screen : TEXCOORD1; };
            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            TEXTURE2D(_ShapeLightTexture0); SAMPLER(sampler_ShapeLightTexture0); // Kameranın ışık dokusu
            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                half4 _Ambient;
                float4 _Speed;
                half _Density;
                float _Scale;
            CBUFFER_END
            Varyings Vert(Attributes input)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(input.positionOS);
                o.world = TransformObjectToWorld(input.positionOS).xy * _Scale;
                o.screen = ComputeScreenPos(o.positionCS / o.positionCS.w).xy;
                o.color = input.color;
                return o;
            }
            half4 Frag(Varyings input) : SV_Target
            {
                half a = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.world + _Time.y * _Speed.xy).a;
                half b = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.world * 1.9 + _Time.y * _Speed.zw).a;
                half3 light = _Ambient.rgb;
            #if USE_SHAPE_LIGHT_TYPE_0
                light += SAMPLE_TEXTURE2D(_ShapeLightTexture0, sampler_ShapeLightTexture0, input.screen).rgb * 0.18;
            #endif
                return half4(light * (a * 0.6 + b * 0.4 + 0.12) * _Density * input.color.a, 0);
            }
            ENDHLSL
        }
    }
}
