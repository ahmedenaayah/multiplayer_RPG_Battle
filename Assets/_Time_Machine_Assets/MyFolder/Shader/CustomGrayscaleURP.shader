Shader "Custom/GrayscaleURP" {
    Properties {
        _MainTex ("Texture", 2D) = "white" {}
    }
    SubShader {
        Tags {
            "RenderType"="Transparent"
            "Queue"="Transparent"
        }
        LOD 100

        Stencil {
            Ref 1
            Comp Always
            Pass Replace
        }

        Pass {
            Stencil {
                Ref 1
                Comp Equal
                Pass Replace
            }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ RECTMASK_2D_ON

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/UnityInstancing.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Common.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            struct VertexInput {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct VertexOutput {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            VertexOutput vert(VertexInput v) {
                VertexOutput o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag(VertexOutput i) : SV_Target {
                fixed4 col = tex2D(sampler_MainTex, i.uv);

                // Calculate grayscale value
                float gray = dot(col.rgb, float3(0.299, 0.587, 0.114));

                // Apply grayscale only within the rect mask 2D area
                #ifdef RECTMASK_2D_ON
                clip(i.uv.x - 0.5);
                clip(i.uv.y - 0.5);
                clip(0.5 - i.uv.x);
                clip(0.5 - i.uv.y);
                #endif

                return fixed4(gray, gray, gray, col.a);
            }
            ENDHLSL
        }
    }
}
