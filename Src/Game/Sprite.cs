using System.Numerics;

namespace Vultaik;

public readonly struct Sprite
{
    public Texture2D Texture { get; }
    public Vector4 UVRect { get; }

    public Sprite(Texture2D texture, int x, int y, int width, int height)
    {
        Texture = texture;
        UVRect = new Vector4(x / (float)texture.Width, y / (float)texture.Height, width / (float)texture.Width, height / (float)texture.Height);
    }


    public Sprite(Texture2D texture)
    {
        Texture = texture;
        UVRect = new Vector4(0, 0, 1, 1);
    }
}   