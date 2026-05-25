// Assignment3: Chosen Concept 2 (Surface Shader - Transparent Shader & SurfaceShader - Shader with a texture)
Shader "Custom/WaterUVRotateScroll"
{
    Properties
    {
        _MainTex ("Albedo (RGB)", 2D) = "white" {}
        _Color ("Color", Color) = (1,1,1,1)

        _RotationSpeed ("Rotation Speed (deg/sec)", Range(-30, 30)) = 0.2
        _XSpeed("X Speed", Range(0, 10)) = 5
        _YSpeed("Y Speed", Range(0, 10)) = 5

        _Alpha ("Alpha", Range(0,1)) = 0.7
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        LOD 100

        // Basic transparent blending
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Back

        CGPROGRAM
        // Physically based Standard lighting model, and enable shadows on all light types
        #pragma surface surf Standard fullforwardshadows alpha:fade

        // Use shader model 3.0 target, to get nicer looking lighting
        #pragma target 3.0

        sampler2D _MainTex;

        struct Input
        {
            float2 uv_MainTex;
            float3 worldPos;
        };

        fixed4 _Color;
        fixed _RotationSpeed;
        fixed _XSpeed;
        fixed _YSpeed;
        fixed _Alpha;

        // Add instancing support for this shader. You need to check 'Enable Instancing' on materials that use the shader.
        // See https://docs.unity3d.com/Manual/GPUInstancing.html for more information about instancing.
        // #pragma instancing_options assumeuniformscaling
        UNITY_INSTANCING_BUFFER_START(Props)
            // put more per-instance properties here
        UNITY_INSTANCING_BUFFER_END(Props)

        void surf (Input IN, inout SurfaceOutputStandard o)
        {
            fixed2 movedUV = IN.uv_MainTex;
            // Scroll
            movedUV += float2(_XSpeed, _YSpeed) * _Time.x;
            // Rotate around center (0.5,0.5)
            float rad = radians(_RotationSpeed) * _Time.x;   // deg/sec -> rad
            float s = sin(rad);
            float c = cos(rad);
            float2 p = movedUV - 0.5;
            float2 r;
            r.x = p.x * c - p.y * s;
            r.y = p.x * s + p.y * c;
            movedUV = r + 0.5;

            // Albedo comes from a texture tinted by color
            fixed4 color = tex2D (_MainTex, movedUV) * _Color;
            o.Albedo = color.rgb;
            o.Alpha = _Alpha;
        }
        ENDCG
    }
    FallBack "Standard"
}
