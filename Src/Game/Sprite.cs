using System.Numerics;

namespace Vultaik;

public readonly struct Sprite
{
    public Texture2D Texture { get; }
    public Vector4 UVRect { get; }
    public Vector2 Pivot { get; }

    public Sprite(Texture2D texture, int x, int y, int width, int height, Vector2? pivot = null)
    {
        Texture = texture;
        UVRect = new Vector4(x / (float)texture.Width, y / (float)texture.Height, width / (float)texture.Width, height / (float)texture.Height);
        Pivot = pivot ?? new Vector2(0.5f);
    }

    public Sprite(Texture2D texture, Vector2? pivot = null)
    {
        Texture = texture;
        UVRect = new Vector4(0, 0, 1, 1);
        Pivot = pivot ?? new Vector2(0.5f);
    }
}