#ifndef TOON_FOLIAGE_SHADER_PASS
#define TOON_FOLIAGE_SHADER_PASS

#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

CBUFFER_START(UnityPerMaterial)
    TEXTURE2D(_BaseMap);
    SAMPLER(sampler_BaseMap);
float4 _BaseMap_ST;
float4 _BaseColor;
float _AlphaCutoff;
    
    TEXTURE2D(_NormalMap);
    SAMPLER(sampler_NormalMap);
float _NormalStrength;
    
    TEXTURE2D(_MetallicMap);
    SAMPLER(sampler_MetallicMap);
float _Metallic;
float _Smoothness;
    
    TEXTURE2D(_EmissionMap);
    SAMPLER(sampler_EmissionMap);
float4 _EmissionColor;
float _EmissionStrength;
    
float _ToonSteps;
float _ToonSmoothness;
    
float4 _SpecularColor;
float _Glossiness;
    
float4 _RimColor;
float _RimAmount;
float _RimThreshold;
    
float _AmbientIntensity;
float _DiffuseIntensity;
    
float4 _WindDirection;
float _WindStrength;
float _WindSpeed;
float _WindScale;
float _WindTurbulence;
float _UseVertexColors;
    
float4 _OutlineColor;
float _OutlineWidth;
CBUFFER_END

struct Attributes
{
    float4 positionOS : POSITION;
    float3 normalOS : NORMAL;
    float4 tangentOS : TANGENT;
    float2 uv : TEXCOORD0;
    float4 color : COLOR;
    UNITY_VERTEX_INPUT_INSTANCE_ID
};

struct Varyings
{
    float4 positionCS : SV_POSITION;
    float2 uv : TEXCOORD0;
    float3 positionWS : TEXCOORD1;
    float3 normalWS : TEXCOORD2;
    float3 viewDirWS : TEXCOORD3;
    float4 tangentWS : TEXCOORD4;
    float3 bitangentWS : TEXCOORD5;
    UNITY_VERTEX_INPUT_INSTANCE_ID
    UNITY_VERTEX_OUTPUT_STEREO
};

    float3 ApplyWindAnimation(float3 positionWS, float3 positionOS, float4 vertexColor)
    {
        float windDampening = lerp(1.0, vertexColor.r, _UseVertexColors);
    
        float time = _Time.y * _WindSpeed;
    
        float2 windUV = positionWS.xz * _WindScale + time;
    
        float windWave1 = sin(windUV.x + time) * cos(windUV.y);
        float windWave2 = sin(windUV.y * 1.3 + time * 0.7) * cos(windUV.x * 0.8);
    
        float combinedWind = (windWave1 + windWave2 * _WindTurbulence) * 0.5;
    
        float3 windOffset = _WindDirection.xyz * combinedWind * _WindStrength * windDampening;
    
        float heightFactor = saturate(positionOS.y * 2.0);
        windOffset *= heightFactor;
    
        return positionWS + windOffset;
    }

    Varyings Vertex(Attributes input)
    {
        Varyings output = (Varyings) 0;
    
        UNITY_SETUP_INSTANCE_ID(input);
        UNITY_TRANSFER_INSTANCE_ID(input, output);
        UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
    
        VertexPositionInputs vertexInput = GetVertexPositionInputs(input.positionOS.xyz);
        VertexNormalInputs normalInput = GetVertexNormalInputs(input.normalOS, input.tangentOS);
    
#ifdef ENABLE_WIND_ANIMATION
    float3 animatedPositionWS = ApplyWindAnimation(vertexInput.positionWS, input.positionOS.xyz, input.color);
    output.positionCS = TransformWorldToHClip(animatedPositionWS);
    output.positionWS = animatedPositionWS;
#else
        output.positionCS = vertexInput.positionCS;
        output.positionWS = vertexInput.positionWS;
#endif
    
        output.normalWS = normalInput.normalWS;
        output.tangentWS = float4(normalInput.tangentWS, input.tangentOS.w);
        output.bitangentWS = normalInput.bitangentWS;
        output.viewDirWS = GetWorldSpaceViewDir(output.positionWS);
        output.uv = TRANSFORM_TEX(input.uv, _BaseMap);
    
        return output;
    }

    float4 Fragment(Varyings input) : SV_Target
    {
        UNITY_SETUP_INSTANCE_ID(input);
        UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
    
        float4 baseMap = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv);
        float4 baseColor = baseMap * _BaseColor;
    
        clip(baseColor.a - _AlphaCutoff);
    
        float3 normalTS = UnpackNormalScale(SAMPLE_TEXTURE2D(_NormalMap, sampler_NormalMap, input.uv), _NormalStrength);
    
        float3 normalWS = TransformTangentToWorld(
        normalTS,
        half3x3(input.tangentWS.xyz, input.bitangentWS.xyz, input.normalWS.xyz)
    );
        normalWS = normalize(normalWS);
    
        float3 viewDirWS = normalize(input.viewDirWS);
    
        float4 shadowCoord = TransformWorldToShadowCoord(input.positionWS);
        Light mainLight = GetMainLight(shadowCoord);
    
        float NdotL = dot(normalWS, mainLight.direction);
        float lightIntensity = NdotL * mainLight.shadowAttenuation;
    
        float toonRamp = floor(saturate(lightIntensity) * _ToonSteps) / _ToonSteps;
        float toonLightIntensity = smoothstep(toonRamp - _ToonSmoothness, toonRamp + _ToonSmoothness, saturate(lightIntensity));
    
        float ndlWrapped = saturate((NdotL + 1.0) * 0.5);
        float normalDetail = lerp(0.5, ndlWrapped, 0.5);
    
        float3 diffuse = mainLight.color * toonLightIntensity * normalDetail;
    
        float4 metallicMap = SAMPLE_TEXTURE2D(_MetallicMap, sampler_MetallicMap, input.uv);
        float metallic = metallicMap.r * _Metallic;
        float smoothness = metallicMap.a * _Smoothness;
    
        float3 halfVector = normalize(mainLight.direction + viewDirWS);
        float NdotH = dot(normalWS, halfVector);
        float specularIntensity = pow(max(NdotH, 0.0), _Glossiness * (1.0 + smoothness * 100.0));
        specularIntensity = smoothstep(0.005, 0.01, specularIntensity * toonLightIntensity);
        float3 specular = lerp(_SpecularColor.rgb, baseColor.rgb, metallic) * specularIntensity;
    
        float rimDot = 1.0 - saturate(dot(viewDirWS, normalWS));
        float rimIntensity = rimDot * pow(max(NdotL, 0.0), _RimThreshold);
        rimIntensity = smoothstep(_RimAmount - 0.01, _RimAmount + 0.01, rimIntensity);
        float3 rim = _RimColor.rgb * rimIntensity;
    
        float3 ambient = SampleSH(normalWS) * _AmbientIntensity;
    
        float3 emission = SAMPLE_TEXTURE2D(_EmissionMap, sampler_EmissionMap, input.uv).rgb * _EmissionColor.rgb * _EmissionStrength;
    
        float3 lighting = ambient + (diffuse * _DiffuseIntensity) + specular + rim;
        float3 finalColor = baseColor.rgb * lighting + emission;
    
        return float4(finalColor, baseColor.a);
    }


    Varyings ShadowVertex(Attributes input)
    {
        Varyings output = (Varyings) 0;
    
        UNITY_SETUP_INSTANCE_ID(input);
    
        VertexPositionInputs vertexInput = GetVertexPositionInputs(input.positionOS.xyz);
        VertexNormalInputs normalInput = GetVertexNormalInputs(input.normalOS);
    
#ifdef ENABLE_WIND_ANIMATION
    float3 animatedPositionWS = ApplyWindAnimation(vertexInput.positionWS, input.positionOS.xyz, input.color);
#else
        float3 animatedPositionWS = vertexInput.positionWS;
#endif
    
        float3 lightDirectionWS = normalize(_MainLightPosition.xyz);
        output.positionCS = TransformWorldToHClip(ApplyShadowBias(animatedPositionWS, normalInput.normalWS, lightDirectionWS));
        output.uv = TRANSFORM_TEX(input.uv, _BaseMap);
    
        return output;
    }

    float4 ShadowFragment(Varyings input) : SV_Target
    {
        float4 baseMap = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv);
        float alpha = baseMap.a * _BaseColor.a;
        clip(alpha - _AlphaCutoff);
        return 0;
    }

    Varyings DepthOnlyVertex(Attributes input)
    {
        Varyings output = (Varyings) 0;
    
        UNITY_SETUP_INSTANCE_ID(input);
        UNITY_TRANSFER_INSTANCE_ID(input, output);
    
        VertexPositionInputs vertexInput = GetVertexPositionInputs(input.positionOS.xyz);
    
#ifdef ENABLE_WIND_ANIMATION
    float3 animatedPositionWS = ApplyWindAnimation(vertexInput.positionWS, input.positionOS.xyz, input.color);
    output.positionCS = TransformWorldToHClip(animatedPositionWS);
#else
        output.positionCS = vertexInput.positionCS;
#endif
    
        output.uv = TRANSFORM_TEX(input.uv, _BaseMap);
    
        return output;
    }

    float4 DepthOnlyFragment(Varyings input) : SV_Target
    {
        UNITY_SETUP_INSTANCE_ID(input);
    
        float4 baseMap = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv);
        float alpha = baseMap.a * _BaseColor.a;
        clip(alpha - _AlphaCutoff);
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
    
#ifdef ENABLE_WIND_ANIMATION
    float3 animatedPositionWS = ApplyWindAnimation(vertexInput.positionWS, input.positionOS.xyz, input.color);
#else
        float3 animatedPositionWS = vertexInput.positionWS;
#endif
    
        float3 normalWS = normalInput.normalWS;
    
        float outlineSize = _OutlineWidth * 0.01;
        float3 outlinePositionWS = animatedPositionWS + normalWS * outlineSize;
    
        output.positionCS = TransformWorldToHClip(outlinePositionWS);
        output.uv = TRANSFORM_TEX(input.uv, _BaseMap);
    
        return output;
    }


    float4 OutlineFragment(Varyings input) : SV_Target
    {
        UNITY_SETUP_INSTANCE_ID(input);
        UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
    
        float4 baseMap = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv);
        float alpha = baseMap.a * _BaseColor.a;
        clip(alpha - _AlphaCutoff);
    
        return _OutlineColor;
    }

#endif
