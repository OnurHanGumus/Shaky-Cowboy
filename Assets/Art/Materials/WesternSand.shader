Shader "Shaky Cowboy/Western sand"
{
    Properties
    {
        _BaseMap("Desert rock", 2D) = "white" {}
        _Sunlit("Lit sand", Color) = (1,0.7,0.45,1)
        _Shade("Clay", Color) = (0.65,0.3,0.2,1)
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            Tags { "LightMode"="UniversalForwardOnly" }
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);
            CBUFFER_START(UnityPerMaterial)
                half4 _Sunlit, _Shade;
            CBUFFER_END
            struct Output
            {
                float4 pos : SV_POSITION;
                float3 world : TEXCOORD0;
                half fog : TEXCOORD1;
            };
            Output Vert(float3 position : POSITION)
            {
                Output o;
                o.world = TransformObjectToWorld(position);
                o.pos = TransformWorldToHClip(o.world);
                o.fog = ComputeFogFactor(o.pos.z);
                return o;
            }
            half4 Frag(Output i) : SV_Target
            {
                // World UVs keep the road continuous across the two differently sized planes.
                float2 p = i.world.xz;
                half rock = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, p * 0.16).r;
                half streak = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, p * float2(.045,.42)).r;
                half grain = saturate((rock + streak - .57h) * 2.8h);
                half road = 1.0h - smoothstep(1.1h, 5.6h, abs(p.y + (streak-.31h)*5));
                half3 sand = lerp(_Shade.rgb, _Sunlit.rgb, saturate(.27h + .48h * grain + road * .32h));
                half shadow = MainLightRealtimeShadow(TransformWorldToShadowCoord(i.world));
                sand *= lerp(half3(.48h,.50h,.65h), half3(1,1,1), shadow);
                return half4(MixFog(sand, i.fog),1);
            }
            ENDHLSL
        }
    }
}
