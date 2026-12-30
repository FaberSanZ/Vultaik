namespace Vultaik;

public sealed class Tilemap
{
    public int Width { get; }
    public int Height { get; }
    public int TileSize { get; }

    public Sprite[] Tileset { get; }
    public int[,] Tiles { get; }

    public Tilemap(int width, int height, int tileSize, Sprite[] tileset)
    {
        Width = width;
        Height = height;
        TileSize = tileSize;
        Tileset = tileset;
        Tiles = new int[width, height];
    }
}