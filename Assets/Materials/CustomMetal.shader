Shader "Custom/CustomMetal"
{
    Properties
    {
        _Color ("Color", Color) = (1,1,1,1)
        _MainTex ("Albedo (RGB)", 2D) = "white" {}
        _SheenTex ("Sheen Tex", 2D) = "black" {}
        _Glossiness ("Smoothness", Range(0,1)) = 0.5
        _Metallic ("Metallic", Range(0,1)) = 0.0
        [HDR] _EmissionColor ("Emission", Color) = (0,0,0,0)
        _Smooth ("Smooth (Noise control)", Range(0,1)) = 0.0
        _Sheen ("Sheen", Range(0,1)) = 0.0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 200

        CGPROGRAM
        // Physically based Standard lighting model, and enable shadows on all light types
        #pragma surface surf Standard fullforwardshadows

        // Use shader model 3.0 target, to get nicer looking lighting
        #pragma target 3.0

        sampler2D _MainTex;
        sampler2D _SheenTex;

        struct Input
        {
            float2 uv_MainTex;
            float2 uv_SheenTex;
        };

        float _Smooth, _Sheen;
        half _Glossiness;
        half _Metallic;
        fixed4 _Color;
        fixed4 _EmissionColor;

        // Add instancing support for this shader. You need to check 'Enable Instancing' on materials that use the shader.
        // See https://docs.unity3d.com/Manual/GPUInstancing.html for more information about instancing.
        // #pragma instancing_options assumeuniformscaling
        UNITY_INSTANCING_BUFFER_START(Props)
            // put more per-instance properties here
        UNITY_INSTANCING_BUFFER_END(Props)

        void surf (Input IN, inout SurfaceOutputStandard o)
        {
            // Albedo comes from a texture tinted by color
            //float sheen1 = step(0.99, _Sheen);
            //float sheen2 = step(0.01, _Sheen);

            float smooth = 0.3 + 0.25 * _Smooth + 0.45 * step(0.99, _Smooth);
            fixed4 c = step(tex2D (_MainTex, IN.uv_MainTex), smooth + 0.001);
            float4 sheen = tex2D(_SheenTex, IN.uv_SheenTex + float2(3, 3) * _Time.y) * step(0.01, _Sheen);

            o.Smoothness = c.r * _Glossiness + sheen.r;

            c = c.r * _Color + (1 - c.r) * float4(1,1,1,1);
            o.Albedo = c.rgb + sheen.rgb;

            // Metallic and smoothness come from slider variables
            o.Metallic = _Metallic;
            o.Alpha = c.a;
            o.Emission = _EmissionColor;
        }
        ENDCG
    }
    FallBack "Diffuse"
}
