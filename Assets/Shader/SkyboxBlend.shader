Shader "Custom/SkyboxBlend"
{
    Properties
    {
        _Cubemap1("Skybox 1 (Day)", CUBE) = "" {}
        _Cubemap2("Skybox 2 (Night)", CUBE) = "" {}
        _Blend("Blend Factor", Range(0,1)) = 0.0
    }
    SubShader
    {
        Tags { "Queue" = "Background" "RenderType" = "Background" }
        Cull Off ZWrite Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            samplerCUBE _Cubemap1;
            samplerCUBE _Cubemap2;
            float _Blend;

            struct appdata
            {
                float4 vertex : POSITION;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 dir : TEXCOORD0;
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.dir = normalize(mul((float3x3)UNITY_MATRIX_MV, v.vertex.xyz));
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 col1 = texCUBE(_Cubemap1, i.dir);
                fixed4 col2 = texCUBE(_Cubemap2, i.dir);
                return lerp(col1, col2, _Blend);
            }
            ENDCG
        }
    }
}
