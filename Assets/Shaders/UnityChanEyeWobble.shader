Shader "UnityChan/EyeWobble"
{
	Properties
	{
		_Color ("Main Color", Color) = (1, 1, 1, 1)
		_ShadowColor ("Shadow Color", Color) = (0.8, 0.8, 1, 1)
		
		_MainTex ("Diffuse", 2D) = "white" {}
		_FalloffSampler ("Falloff Control", 2D) = "white" {}
		_RimLightSampler ("RimLight Control", 2D) = "white" {}

		// Chosen concept 4.   Animated Shader (Surface or Vertex and Fragment Shader) - Slime body wobble movement
        _WobbleAmp ("Wobble Amplitude", Range(0, 0.1)) = 0.02
        _WobbleFreq ("Wobble Frequency", Range(0, 20)) = 6
        _WobbleSpeed ("Wobble Speed", Range(0, 20)) = 3
		_WobbleMaskMinY ("Wobble Mask Min Y", Range(-1, 1)) = -0.2
        _WobbleMaskMaxY ("Wobble Mask Max Y", Range(-1, 1)) = 0.2
	}

	SubShader
	{
		Tags
		{
			"RenderType"="Opaque"
			"Queue"="Geometry"
			"LightMode"="ForwardBase"
		}

		Pass
		{
			Cull Back
			ZTest LEqual

			CGPROGRAM
			#pragma multi_compile_fwdbase
			#pragma target 3.0
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"
			#include "AutoLight.cginc"
			#include "CharaSkinWobble.cg" // include Wobble
			ENDCG
		}
	}

	FallBack "Transparent/Cutout/Diffuse"
}

