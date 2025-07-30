Shader "Custom/SlashCutoff"
{
    Properties
    {
        _MainTex("Texture", 2D) = "white" {}
        _Color("Color Tint", Color) = (1,1,1,1)   
        _CutoffSpeed("Fade Speed", Float) = 0.3
    }

        SubShader
        {
            Tags { "Queue" = "Transparent" "RenderType" = "TransparentCutout" }
            LOD 100

            Cull Off
            ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha
            AlphaToMask On

            Pass
            {
                CGPROGRAM
                #pragma vertex vert
                #pragma fragment frag
                #include "UnityCG.cginc"

                sampler2D _MainTex;
                float4 _MainTex_ST;
                float _CutoffSpeed;

                struct appdata
                {
                    float4 vertex : POSITION;
                    float2 uv : TEXCOORD0;
                };

                struct v2f
                {
                    float2 uv : TEXCOORD0;
                    float4 vertex : SV_POSITION;
                };

                float _TimeY; // 내부용 시간 값

                v2f vert(appdata v)
                {
                    v2f o;
                    o.vertex = UnityObjectToClipPos(v.vertex);

                    // UV 이동 (시간에 따라 위로 흐르게)
                    float2 offsetUV = TRANSFORM_TEX(v.uv, _MainTex);
                    offsetUV.y += _Time.y * _CutoffSpeed;  // Time.y 사용해서 천천히 이동
                    o.uv = offsetUV;
                    return o;
                }

                fixed4 frag(v2f i) : SV_Target
                {
                    fixed4 col = tex2D(_MainTex, i.uv);

                // 알파 컷오프 적용: A값이 낮은 픽셀은 제거
                clip(col.a - 0.2);

                return col;
            }
            ENDCG
        }
        }
}
