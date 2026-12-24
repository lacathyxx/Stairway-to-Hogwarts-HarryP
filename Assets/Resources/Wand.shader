Shader "StairTower/Wand"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Overlay" "RenderType"="Transparent" }
        Pass
        {
            // The first-person model must stay in front of nearby walls.
            ZTest Always
            ZWrite Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Varyings
            {
                float4 position : SV_POSITION;
                half3 normal : TEXCOORD0;
                float3 local : TEXCOORD1;
                half brass : TEXCOORD2;
            };

            Varyings Vert(float3 position : POSITION, float3 normal : NORMAL, half4 color : COLOR)
            {
                Varyings o;
                o.position = TransformObjectToHClip(position);
                o.normal = TransformWorldToViewDir(TransformObjectToWorldNormal(normal));
                o.local = position;
                o.brass = color.r;
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                half3 n = normalize(i.normal);
                half light = saturate(dot(n, half3(-0.65, 0.62, 0.44)));
                float grain = sin(i.local.x * 1400 + 2 * sin(i.local.z * 26 + i.local.y * 150));
                half3 wood = half3(0.20, 0.064, 0.028) * (0.82 + 0.18 * grain);
                half3 base = lerp(wood, half3(0.94, 0.49, 0.12), i.brass);
                half sheen = pow(saturate(dot(n, half3(-0.39, 0.44, 0.81))), 24);
                return half4(base * (0.21 + light) + sheen * (0.14 + i.brass), 1);
            }
            ENDHLSL
        }
    }
}
