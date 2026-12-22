// Animated water for a flow-map sprite.
// Red: 0 flows left, 1 flows down. Green: foam. Blue: brightness. Alpha: where the water is.
Shader "The7th/FlowingWater"
{
    Properties
    {
        _MainTex ("Flow Map", 2D) = "white" {}
        _Streaks ("Streaks (tiling)", 2D) = "gray" {}
        _Deep ("Deep Color", Color) = (0.10, 0.24, 0.30, 1)
        _Light ("Light Color", Color) = (0.50, 0.72, 0.74, 1)
        _Foam ("Foam Color", Color) = (0.90, 0.97, 0.98, 1)
        _Speed ("Speed: across, down", Vector) = (0.05, 0.35, 0, 0)
        _Scale ("Streak Scale: along, across", Vector) = (0.16, 0.42, 0, 0)
        _Glint ("Glint", Range(0, 1)) = 0.35
    }
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" }
        Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        Pass
        {
            HLSLPROGRAM
            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing

            struct Attributes { COMMON_2D_INPUTS half4 color : COLOR; };
            struct Varyings { COMMON_2D_OUTPUTS half4 color : COLOR; float2 world : TEXCOORD4; };

            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/2DCommon.hlsl"

            TEXTURE2D(_Streaks);
            SAMPLER(sampler_Streaks);

            CBUFFER_START(UnityPerMaterial)
                half4 _Deep;
                half4 _Light;
                half4 _Foam;
                float4 _Speed;
                float4 _Scale;
                half _Glint;
            CBUFFER_END

            Varyings Vert(Attributes input)
            {
                SetUpSpriteInstanceProperties();
                input.positionOS = UnityFlipSprite(input.positionOS, unity_SpriteProps.xy);
                Varyings o = CommonUnlitVertex(input);
                o.world = TransformObjectToWorld(input.positionOS).xy;
                o.color = input.color * unity_SpriteColor;
                return o;
            }

            half Streak(float2 along, float speed)
            {
                float2 uv = along * _Scale.xy;
                half a = SAMPLE_TEXTURE2D(_Streaks, sampler_Streaks, uv + float2(_Time.y * speed, 0)).r;
                half b = SAMPLE_TEXTURE2D(_Streaks, sampler_Streaks, uv * float2(1.7, 1.3) + float2(_Time.y * speed * 1.6, 0.37)).r;
                return a * 0.6 + b * 0.4;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                half4 map = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv);
                half n = lerp(Streak(input.world.xy, _Speed.x), Streak(input.world.yx, _Speed.y), map.r);
                half light = smoothstep(0.32, 0.72, n) * lerp(0.6, 1.1, map.b);
                half3 color = lerp(_Deep.rgb, _Light.rgb, light);
                color = lerp(color, _Foam.rgb, saturate(map.g * (0.25 + n)));
                color += _Foam.rgb * smoothstep(0.62, 0.78, n) * _Glint;
                return half4(color, map.a) * input.color;
            }
            ENDHLSL
        }
    }
}
