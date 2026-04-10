Shader "Custom/PixelArtOutline"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _OutlineColor ("Outline Color", Color) = (0,1,0,1) 
        _OutlineThickness ("Outline Thickness", Range(0, 5)) = 1 // Giờ tính bằng đúng số Pixel
    }
    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "IgnoreProjector"="True"
            "RenderType"="Transparent"
            "PreviewType"="Plane"
            "CanUseSpriteAtlas"="True"
        }

        Cull Off
        Lighting Off
        ZWrite Off
        Blend One OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata_t
            {
                float4 vertex   : POSITION;
                float4 color    : COLOR;
                float2 texcoord : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex   : SV_POSITION;
                fixed4 color    : COLOR;
                float2 texcoord : TEXCOORD0;
            };

            fixed4 _Color;
            fixed4 _OutlineColor;
            float _OutlineThickness;
            sampler2D _MainTex;
            float4 _MainTex_TexelSize; // Unity tự động đo kích thước 1 pixel của ảnh

            v2f vert(appdata_t IN)
            {
                v2f OUT;
                OUT.vertex = UnityObjectToClipPos(IN.vertex);
                OUT.texcoord = IN.texcoord;
                OUT.color = IN.color * _Color;
                return OUT;
            }

            fixed4 frag(v2f IN) : SV_Target
            {
                fixed4 c = tex2D(_MainTex, IN.texcoord);
                c.rgb *= c.a;

                // Nếu là khoảng trống trong suốt
                if (c.a < 0.1)
                {
                    float2 texel = _MainTex_TexelSize.xy;
                    float t = _OutlineThickness;

                    // Kiểm tra 8 hướng xung quanh (Trên, Dưới, Trái, Phải và 4 Góc chéo)
                    float a = 0;
                    a += tex2D(_MainTex, IN.texcoord + float2(texel.x * t, 0)).a;
                    a += tex2D(_MainTex, IN.texcoord - float2(texel.x * t, 0)).a;
                    a += tex2D(_MainTex, IN.texcoord + float2(0, texel.y * t)).a;
                    a += tex2D(_MainTex, IN.texcoord - float2(0, texel.y * t)).a;
                    a += tex2D(_MainTex, IN.texcoord + float2(texel.x * t, texel.y * t)).a;
                    a += tex2D(_MainTex, IN.texcoord + float2(-texel.x * t, texel.y * t)).a;
                    a += tex2D(_MainTex, IN.texcoord + float2(texel.x * t, -texel.y * t)).a;
                    a += tex2D(_MainTex, IN.texcoord + float2(-texel.x * t, -texel.y * t)).a;

                    // Nếu có bất kỳ pixel nào của đồ vật nằm cạnh khoảng trống này -> Tô màu viền
                    if (a > 0.1)
                    {
                        return _OutlineColor;
                    }
                }

                return c * IN.color;
            }
            ENDCG
        }
    }
}