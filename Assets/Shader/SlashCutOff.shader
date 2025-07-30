Shader "Custom/SlashCutoff"
{
    Properties
    {
        _MainTex("Texture", 2D) = "white" {}
        _Color("Color Tint", Color) = (1,1,1,1)   
        _CutoffSpeed("Fade Speed", Float) = 1.3
             _StartTime("Start Time", Float) = 0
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
                float _StartTime;               // 추가: C#에서 전달받은 시작 시간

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
                    float elapsedTime = _Time.y - _StartTime;    // 경과 시간 계산

                    // UV 이동 (시간에 따라 위로 흐르게)
                    float2 offsetUV = TRANSFORM_TEX(v.uv, _MainTex);
                    offsetUV.y += elapsedTime * _CutoffSpeed;    // 생성 시점 기준으로 흐림 적용
                    o.uv = offsetUV;
                    return o;
                }

                fixed4 frag(v2f i) : SV_Target
                {
                    fixed4 col = tex2D(_MainTex, i.uv);

                // 알파 컷오프 적용: A값이 낮은 픽셀은 제거
                clip(col.a - 0.3);

                return col;
            }
            ENDCG
        }
        }
}
