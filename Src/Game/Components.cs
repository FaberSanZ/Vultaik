using System.Numerics;

namespace Vultaik;

public struct NameComponent
{
    public string? Name;
}

public struct TransformComponent
{
    public Vector3 Position;
    public Quaternion Rotation;
    public Vector3 Scale;
}

public struct SpriteComponent
{
    public Sprite Sprite;
}


public struct CameraComponent
{
    public float Size;
    public float NearPlane;
    public float FarPlane;
}


public struct TilemapComponent
{
    public Tilemap Tilemap;
}