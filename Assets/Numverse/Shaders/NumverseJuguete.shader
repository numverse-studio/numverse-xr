// Material único de los objetos 3D de Numverse: plástico de juguete con color por vértice.
// El alfa del vértice dice cuánto brilla por sí mismo: 1 = nada, 0 = luz propia (aros, llamas, estrellas).
// La luz va dentro del shader porque las escenas de passthrough no tienen luces.
Shader "Numverse/Juguete"
{
    Properties
    {
        _Brillo ("Brillo del plástico", Range(0, 1)) = 0.35
        _Borde ("Luz de borde", Range(0, 1)) = 0.25
        _Sombra ("Tono de las sombras", Color) = (0.50, 0.45, 0.72, 1)
        _LuzDir ("Dirección hacia la luz", Vector) = (-0.45, 0.80, -0.60, 0)
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" "Queue" = "Geometry" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        CBUFFER_START(UnityPerMaterial)
            half4 _Sombra;
            float4 _LuzDir;
            half _Brillo;
            half _Borde;
        CBUFFER_END
        ENDHLSL

        Pass
        {
            Name "Juguete"
            Tags { "LightMode" = "UniversalForward" }
            Cull Back
            ZWrite On

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                half4 color : COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half4 color : COLOR;
                half3 normalWS : TEXCOORD0;
                float3 positionWS : TEXCOORD1;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings Vert(Attributes input)
            {
                Varyings output = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                output.normalWS = (half3)TransformObjectToWorldNormal(input.normalOS);

                // Los colores se guardan en sRGB; el proyecto trabaja en lineal.
                output.color.rgb = pow(max(input.color.rgb, 0.0001h), 2.2h);
                output.color.a = input.color.a;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                half3 n = normalize(input.normalWS);
                half3 v = (half3)normalize(GetCameraPositionWS() - input.positionWS);
                half3 l = (half3)normalize(_LuzDir.xyz);

                half luz = saturate(dot(n, l) * 0.5h + 0.5h);
                half cielo = n.y * 0.08h;
                half3 difusa = lerp(_Sombra.rgb, half3(1.12h, 1.10h, 1.05h), luz * luz * 0.55h + luz * 0.45h) + cielo;

                half3 h = normalize(l + v);
                half especular = pow(saturate(dot(n, h)), 48.0h) * _Brillo;
                half borde = pow(1.0h - saturate(dot(n, v)), 4.0h) * _Borde;

                half3 conLuz = input.color.rgb * (difusa + borde) + especular;
                half3 propia = input.color.rgb * 1.15h;
                return half4(lerp(propia, conLuz, input.color.a), 1.0h);
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ColorMask R
            Cull Back
            ZWrite On

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing

            struct Attributes
            {
                float4 positionOS : POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings Vert(Attributes input)
            {
                Varyings output = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                return output;
            }

            half Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                return input.positionCS.z;
            }
            ENDHLSL
        }
    }
}
