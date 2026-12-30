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