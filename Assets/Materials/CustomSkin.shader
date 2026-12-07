Shader "Custom/CustomSkin"
{
    Properties
    {
        _Color ("Color", Color) = (1,1,1,1)
        _MainTex ("Albedo (RGB)", 2D) = "white" {}
        _Glossiness ("Smoothness", Range(0,1)) = 0.5
        _Metallic ("Metallic", Range(0,1)) = 0.0
        [HDR] _EmissionColor ("Emission", Color) = (0,0,0,0)
        _Smooth ("Smooth (Noise control)", Range(0,1)) = 0.0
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

        struct Input
        {
            float2 uv_MainTex;
        };

        float _Smooth;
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
            //float smooth = 0.3 + 0.25 * _Smooth + 0.45 * step(0.99, _Smooth);
            fixed4 c2 = tex2D (_MainTex, IN.uv_MainTex * 0.7 + float2(3, 3));
            c2 = fixed4(1,1,1,0.0) * step(c2.a, 0.0) + c2 * (1 - step(c2.a, 0.0));
            c2 = fixed4(1,1,1,0.0) * step(_Smooth, c2.r) + c2 * (1 - step(_Smooth, c2.r));

            c2 = fixed4(0.3,0.3,0.3,c2.a) * step(c2.r, 0.3) + c2 * (1 - step(c2.r, 0.0));
            c2 = c2 * fixed4(0.9, 0.2, 0.2, c2.a);
            c2.a *= _Smooth;

            fixed4 c = tex2D (_MainTex, IN.uv_MainTex);
            c = fixed4(1,1,1,0.0) * step(c.a, 0.0) + c * (1 - step(c.a, 0.0));
            c = fixed4(1,1,1,0.0) * step(_Smooth, c.r) + c * (1 - step(_Smooth, c.r));

            c = fixed4(0.3,0.3,0.3,c.a) * step(c.r, 0.3) + c * (1 - step(c.r, 0.0));
            c = c * fixed4(0.9, 0.2, 0.2, c.a);
            c.a *= _Smooth;

            c.rgb = (c.rgb + c2.rgb) * 0.5;
            c.a = c.a + c2.a;

            o.Smoothness = _Glossiness * (1 - step(c.a, 0.03));
            o.Metallic = _Metallic * (1 - step(c.a, 0.03));
            //c = c.r * _Color + (1 - c.r) * float4(1,1,1,1);

            o.Albedo = c.rgb * (1 - step(c.a, 0.01)) + (_Color * step(c.a, 0.01));
            o.Alpha = 1;
            o.Emission = _EmissionColor;
        }
        ENDCG
    }
    FallBack "Diffuse"
}
