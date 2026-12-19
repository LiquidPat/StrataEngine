float4x4 World;
float4x4 ViewProjection;
float4x4 LightViewProjection;
float4 Tint;
float3 CameraDirection;
float3 LightDirection;
float SurfacePattern;
float ShadowEnabled;

Texture2D ShadowTexture;
sampler ShadowSampler = sampler_state
{
    Texture = <ShadowTexture>;
    MinFilter = Point;
    MagFilter = Point;
    MipFilter = Point;
    AddressU = Clamp;
    AddressV = Clamp;
};

struct VertexInput
{
    float4 Position : POSITION0;
    float4 Color : COLOR0;
};

struct SceneVertex
{
    float4 Position : SV_Position;
    float3 WorldPosition : TEXCOORD0;
    float4 LightPosition : TEXCOORD1;
    float4 Color : COLOR0;
};

SceneVertex SceneTransform(VertexInput input)
{
    SceneVertex output;
    float4 world = mul(input.Position, World);
    output.Position = mul(world, ViewProjection);
    output.WorldPosition = world.xyz;
    output.LightPosition = mul(world, LightViewProjection);
    output.Color = input.Color;
    return output;
}

struct ShadowVertex
{
    float4 Position : SV_Position;
    float4 Color : COLOR0;
};

ShadowVertex DepthTransform(VertexInput input)
{
    ShadowVertex output;
    output.Position = mul(mul(input.Position, World), LightViewProjection);
    output.Color = input.Color;
    return output;
}

float4 DepthPixel(ShadowVertex input) : SV_Target0
{
    float scaled = saturate(input.Position.z) * 255.0;
    return float4(floor(scaled) / 255.0, frac(scaled), 0.0, input.Color.a);
}

float Grain(float3 cell)
{
    uint3 bits = asuint((int3)floor(cell));
    uint hash = bits.x * 1597334677u ^ bits.y * 3812015801u ^ bits.z * 2798796415u;
    hash ^= hash >> 16;
    hash *= 2246822519u;
    hash ^= hash >> 13;
    return (hash & 65535u) / 65535.0;
}

float GroundNoise(float2 position)
{
    float2 cell = floor(position);
    float2 fraction = frac(position);
    fraction = fraction * fraction * (3.0 - 2.0 * fraction);
    float a = lerp(Grain(float3(cell.x, 0, cell.y)), Grain(float3(cell.x + 1, 0, cell.y)), fraction.x);
    float b = lerp(Grain(float3(cell.x, 0, cell.y + 1)), Grain(float3(cell.x + 1, 0, cell.y + 1)), fraction.x);
    return lerp(a, b, fraction.y);
}

float3 SurfaceColor(float3 baseColor, float3 world)
{
    if (SurfacePattern < 0.5) return baseColor;
    float coarse = Grain(world * 1.65);
    float medium = Grain(world * 5.0);
    float fine = Grain(world * 13.0);
    if (SurfacePattern < 1.5)
    {
        // Blend two anchored scales, then step the result into irregular tonal patches.
        float patch = floor(saturate(GroundNoise(world.xz * 0.85) * 0.68 + GroundNoise(world.xz * 3.2) * 0.32) * 7.0) / 6.0;
        float tone = 0.78 + patch * 0.34 + medium * 0.045 + fine * 0.045;
        return baseColor * tone + float3(0.035, 0.018, 0) * patch;
    }
    if (SurfacePattern < 2.5)
    {
        float leaf = floor(fine * 5.0) / 4.0;
        return baseColor * (0.62 + medium * 0.24 + leaf * 0.43);
    }
    if (SurfacePattern < 3.5)
    {
        float2 tile = world.xz * 1.2;
        float edge = min(min(frac(tile.x), 1.0 - frac(tile.x)), min(frac(tile.y), 1.0 - frac(tile.y)));
        float tone = 0.85 + Grain(float3(floor(tile.x), 0, floor(tile.y))) * 0.23 + fine * 0.035;
        return baseColor * (edge < 0.055 ? tone * 0.63 : tone);
    }
    return baseColor * (0.80 + coarse * 0.15 + fine * 0.13);
}

float ShadowVisibility(float4 lightPosition, float3 normal)
{
    float3 projected = lightPosition.xyz / lightPosition.w;
    float2 uv = projected.xy * float2(0.5, -0.5) + 0.5;
    if (ShadowEnabled < 0.5 || any(uv < 0.0) || any(uv > 1.0) || projected.z < 0.0 || projected.z > 1.0)
        return 1.0;
    float bias = 0.0011 + 0.0013 * (1.0 - saturate(dot(normal, LightDirection)));
    float visible = 0.0;
    [unroll] for (int y = -1; y <= 1; y++)
    [unroll] for (int x = -1; x <= 1; x++)
    {
        float2 packed = ShadowTexture.Sample(ShadowSampler, uv + float2(x, y) / 1024.0).rg;
        float depth = packed.x + packed.y / 255.0;
        visible += projected.z - bias <= depth ? 1.0 : 0.0;
    }
    return visible / 9.0;
}

float4 ScenePixel(SceneVertex input) : SV_Target0
{
    float3 normal = normalize(cross(ddx(input.WorldPosition), ddy(input.WorldPosition)));
    normal *= dot(normal, CameraDirection) < 0.0 ? -1.0 : 1.0;
    float3 material = SurfaceColor(input.Color.rgb * Tint.rgb, input.WorldPosition);
    float diffuse = saturate(dot(normal, LightDirection));
    float visibility = ShadowVisibility(input.LightPosition, normal);
    float3 ambient = float3(0.42, 0.49, 0.53);
    float3 sunlight = float3(0.73, 0.65, 0.49) * diffuse * visibility;
    float3 color = saturate(material * (ambient + sunlight));
    // Controlled stepped tones at the actual internal render resolution.
    color = floor(color * 31.0 + 0.5) / 31.0;
    return float4(color, 1.0);
}

technique ShadowDepth
{
    pass Main
    {
        VertexShader = compile vs_6_0 DepthTransform();
        PixelShader = compile ps_6_0 DepthPixel();
    }
}

technique PixelStyle
{
    pass Main
    {
        VertexShader = compile vs_6_0 SceneTransform();
        PixelShader = compile ps_6_0 ScenePixel();
    }
}
