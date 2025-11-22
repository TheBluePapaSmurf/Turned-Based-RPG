Shader "Soulcast/Simple Toon Shader"
{
    Properties
    {
        [Header(Base Settings)]
        [MainTexture] _BaseMap ("Base Texture", 2D) = "white" {}
        [MainColor] _BaseColor ("Base Color", Color) = (1, 1, 1, 1)
        
        [Header(Toon Shading)]
        _ToonSteps ("Toon Steps", Range(1, 10)) = 2
        _ToonSmoothness ("Toon Smoothness", Range(0.001, 0.1)) = 0.01
        
        [Header(Specular)]
        [HDR] _SpecularColor ("Specular Color", Color) = (1, 1, 1, 1)
        _Glossiness ("Glossiness", Range(1, 500)) = 32
        
        [Header(Rim Light)]
        [HDR] _RimColor ("Rim Color", Color) = (1, 1, 1, 1)
        _RimAmount ("Rim Amount", Range(0, 1)) = 0.7
        _RimThreshold ("Rim Threshold", Range(0, 1)) = 0.1

        [Header(Lighting Intensity)]
        _AmbientIntensity ("Ambient Intensity", Range(0, 1)) = 0.2
        _DiffuseIntensity ("Diffuse Intensity", Range(0, 2)) = 1.0


        [Header(Outline)]
        _OutlineColor ("Outline Color", Color) = (0, 0, 0, 1)
        _OutlineWidth ("Outline Width", Range(0.0, 0.1)) = 0.005
    }
    
    SubShader
    {
        Tags 
        { 
            "RenderType" = "Opaque" 
            "RenderPipeline" = "UniversalPipeline" 
        }
        
        Cull Back
        ZWrite On
        ZTest LEqual

Pass
{
    Name "Outline"
    Tags { "LightMode" = "SRPDefaultUnlit" }
    
    Cull Front
    ZWrite On
    ZTest LEqual
    
    HLSLPROGRAM
    #pragma vertex OutlineVertex
    #pragma fragment OutlineFragment
    
    #include "SimpleToonShaderPass.hlsl"
    
    ENDHLSL
}



        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            
            HLSLPROGRAM
            #pragma vertex Vertex
            #pragma fragment Fragment
            
            #pragma multi_compile_fog
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile _ _SHADOWS_SOFT
            
            #include "SimpleToonShaderPass.hlsl"
            
            ENDHLSL
        }
        
        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }
            
            HLSLPROGRAM
            #pragma vertex ShadowVertex
            #pragma fragment ShadowFragment
            
            #include "SimpleToonShaderPass.hlsl"
            
            ENDHLSL
        }
    }
}
