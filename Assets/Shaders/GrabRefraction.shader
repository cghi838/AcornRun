Shader "Custom/GrabRefraction"
{
    Properties
    {
        _Tint ("Tint", Color) = (1,1,1,0.6)
        _Distort ("Distortion Strength", Range(0,0.1)) = 0.03
        _NoiseTex ("Noise", 2D) = "gray" {}
        _NoiseSpeed ("Noise Speed", Float) = 0.8
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        GrabPass { "_GrabTex" }

        Pass
        {
            ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha
            Cull Off

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _GrabTex;
            sampler2D _NoiseTex;
            float4 _Tint;
            float _Distort;
            float _NoiseSpeed;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float4 grabPos : TEXCOORD0;
                float2 uv : TEXCOORD1;
            };

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.grabPos = ComputeGrabScreenPos(o.pos);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float2 noiseUV = i.uv + _Time.y * _NoiseSpeed;
                float2 n = tex2D(_NoiseTex, noiseUV).rg * 2.0 - 1.0;

                float2 grabUV = (i.grabPos.xy / i.grabPos.w);
                grabUV += n * _Distort;

                fixed4 col = tex2D(_GrabTex, grabUV);
                col.rgb = lerp(col.rgb, _Tint.rgb, _Tint.a);
                col.a = _Tint.a;
                return col;
            }
            ENDCG
        }
    }
}