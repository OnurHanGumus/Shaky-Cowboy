Shader "Shaky Cowboy/Desert details"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent-50" "RenderType"="Transparent" }
        Pass
        {
            Cull Off
            ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct Output { float4 pos : SV_POSITION; half4 tint : COLOR; };
            Output Vert(float3 position : POSITION, half4 tint : COLOR, float2 wind : TEXCOORD0)
            {
                Output o;
                if (wind.y > 0)
                {
                    float t = frac(wind.x + _Time.y * wind.y);
                    position.x += t * 18 - 9;
                    position.y += 0.13 * sin(t * 12 + wind.x * 28);
                    tint.a *= saturate(min(t, 1-t) * 6);
                }
                o.pos = TransformObjectToHClip(position);
                o.tint = tint;
                return o;
            }
            half4 Frag(Output i) : SV_Target { return i.tint; }
            ENDHLSL
        }
    }
}
