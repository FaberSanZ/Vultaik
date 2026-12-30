           Texture2D<float4> SpriteTexture : register(t0);
            SamplerState PointSampler : register(s0);

            cbuffer Transform : register(b0)
            {
                row_major float4x4 WorldViewProjection;
                float4 UVRect;
            };

            struct VSOutput
            {
                float4 Position : SV_Position;
                float2 UV : TEXCOORD0;
            };

            VSOutput VS(uint id : SV_VertexID)
            {
                VSOutput output;

                float2 position = float2(id & 1, id >> 1);
                output.UV = position * UVRect.zw + UVRect.xy;

                position -= 0.5;
                position.y = -position.y;

                output.Position = mul(float4(position, 0.0, 1.0), WorldViewProjection);

                return output;
            }

            float4 PS(VSOutput input) : SV_Target
            {
                return SpriteTexture.Sample(PointSampler, input.UV);
            }