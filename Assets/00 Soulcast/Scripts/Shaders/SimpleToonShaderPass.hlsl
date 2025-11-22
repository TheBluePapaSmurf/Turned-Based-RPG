#ifndef SIMPLE_TOON_SHADER_PASS
#define SIMPLE_TOON_SHADER_PASS

#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

CBUFFER_START(UnityPerMaterial)
    TEXTURE2D(_BaseMap);
    SAMPLER(sampler_BaseMap);
float4 _BaseMap_ST;
float4 _BaseColor;
    
float _ToonSteps;
float _ToonSmoothness;
    
float4 _SpecularColor;
float _Glossiness;
    
float4 _RimColor;
float _RimAmount;
float _RimThreshold;

float _AmbientIntensity;
float _DiffuseIntensity;


float4 _OutlineColor;
float _OutlineWidth;

CBUFFER_END

struct Attributes
{
    float4 positionOS : POSITION;
    float3 normalOS : NORMAL;
    float2 uv : TEXCOORD0;
    UNITY_VERTEX_INPUT_INSTANCE_ID
};

struct Varyings
{
    float4 positionCS : SV_POSITION;
    float2 uv : TEXCOORD0;
    float3 positionWS : TEXCOORD1;
    float3 normalWS : TEXCOORD2;
    float3 viewDirWS : TEXCOORD3;
    UNITY_VERTEX_INPUT_INSTANCE_ID
    UNITY_VERTEX_OUTPUT_STEREO
};

    Varyings Vertex(Attributes input)
    {
        Varyings output = (Varyings) 0;
    
        UNITY_SETUP_INSTANCE_ID(input);
        UNITY_TRANSFER_INSTANCE_ID(input, output);
        UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
    
        VertexPositionInputs vertexInput = GetVertexPositionInputs(input.positionOS.xyz);
        VertexNormalInputs normalInput = GetVertexNormalInputs(input.normalOS);
    
        output.positionCS = vertexInput.positionCS;
        output.positionWS = vertexInput.positionWS;
        output.normalWS = normalInput.normalWS;
        output.viewDirWS = GetWorldSpaceViewDir(vertexInput.positionWS);
        output.uv = TRANSFORM_TEX(input.uv, _BaseMap);
    
        return output;
    }

    float4 Fragment(Varyings input) : SV_Target
    {
        UNITY_SETUP_INSTANCE_ID(input);
        UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
    
        float4 baseMap = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv);
        float4 baseColor = baseMap * _BaseColor;
    
        float3 normalWS = normalize(input.normalWS);
        float3 viewDirWS = normalize(input.viewDirWS);
    
        float4 shadowCoord = TransformWorldToShadowCoord(input.positionWS);
        Light mainLight = GetMainLight(shadowCoord);
    
        float NdotL = dot(normalWS, mainLight.direction);
        float lightIntensity = NdotL * mainLight.shadowAttenuation;
    
        float toonLightIntensity = floor(lightIntensity * _ToonSteps) / _ToonSteps;
        toonLightIntensity = smoothstep(0.0, _ToonSmoothness, lightIntensity);
    
        float3 diffuse = mainLight.color * toonLightIntensity;
    
        float3 halfVector = normalize(mainLight.direction + viewDirWS);
        float NdotH = dot(normalWS, halfVector);
        float specularIntensity = pow(max(NdotH, 0.0), _Glossiness);
        specularIntensity = smoothstep(0.005, 0.01, specularIntensity * lightIntensity);
        float3 specular = _SpecularColor.rgb * specularIntensity;
    
        float rimDot = 1.0 - saturate(dot(viewDirWS, normalWS));
        float rimIntensity = rimDot * pow(max(NdotL, 0.0), _RimThreshold);
        rimIntensity = smoothstep(_RimAmount - 0.01, _RimAmount + 0.01, rimIntensity);
        float3 rim = _RimColor.rgb * rimIntensity;
    
        float3 ambient = SampleSH(normalWS) * 0.5;
    
        float3 finalColor = baseColor.rgb * (ambient + diffuse + specular + rim);
    
        return float4(finalColor, baseColor.a);
    }

    Varyings ShadowVertex(Attributes input)
    {
        Varyings output = (Varyings) 0;
    
        UNITY_SETUP_INSTANCE_ID(input);
    
        VertexPositionInputs vertexInput = GetVertexPositionInputs(input.positionOS.xyz);
        VertexNormalInputs normalInput = GetVertexNormalInputs(input.normalOS);
    
        float3 lightDirectionWS = normalize(_MainLightPosition.xyz);
        output.positionCS = TransformWorldToHClip(ApplyShadowBias(vertexInput.positionWS, normalInput.normalWS, lightDirectionWS));
    
        return output;
    }

    float4 ShadowFragment(Varyings input) : SV_Target
    {
        return 0;
    }
    
    Varyings OutlineVertex(Attributes input)
    {
        Varyings output = (Varyings) 0;
    
        UNITY_SETUP_INSTANCE_ID(input);
        UNITY_TRANSFER_INSTANCE_ID(input, output);
        UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
    
        VertexPositionInputs vertexInput = GetVertexPositionInputs(input.positionOS.xyz);
        VertexNormalInputs normalInput = GetVertexNormalInputs(input.normalOS);
    
        float3 normalWS = normalInput.normalWS;
        float3 positionWS = vertexInput.positionWS;
    
        positionWS += normalWS * _OutlineWidth;
    
        output.positionCS = TransformWorldToHClip(positionWS);
        output.uv = TRANSFORM_TEX(input.uv, _BaseMap);
    
        return output;
    }

    float4 OutlineFragment(Varyings input) : SV_Target
    {
        UNITY_SETUP_INSTANCE_ID(input);
        UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
    
        return _OutlineColor;
    }


#endif
