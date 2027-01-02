cbuffer UIConstants : register(b0)
{
    row_major float4x4 WorldViewProjection;
    float4 Color;
};

float4 VS(uint id : SV_VertexID) : SV_Position
{
    float2 position = float2(id & 1, id >> 1);

    return mul(float4(position, 0.0, 1.0), WorldViewProjection);
}

float4 PS() : SV_Target
{
    return Color;
}