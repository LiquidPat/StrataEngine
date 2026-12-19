float4x4 WorldViewProjection;
float4 Tint;

struct VertexInput
{
    float4 Position : POSITION0;
    float4 Color : COLOR0;
};

struct VertexOutput
{
    float4 Position : SV_Position;
    float4 Color : COLOR0;
};

VertexOutput TransformVertex(VertexInput input)
{
    VertexOutput output;
    output.Position = mul(input.Position, WorldViewProjection);
    output.Color = input.Color;
    return output;
}

float4 ShadePixel(VertexOutput input) : SV_Target0
{
    // Six discrete intensity levels accentuate the flat-shaded cube faces.
    float3 color = floor(saturate(input.Color.rgb * Tint.rgb) * 5.0 + 0.5) / 5.0;
    return float4(color, 1.0);
}

technique PixelScene
{
    pass Main
    {
        VertexShader = compile vs_6_0 TransformVertex();
        PixelShader = compile ps_6_0 ShadePixel();
    }
}
