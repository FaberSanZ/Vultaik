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


    public int GetId(int x, int y)
    {
        if(x < 0 || x >= Width || y < 0 || y >= Height)
            return -1;

        return Tiles[x, y];
    }


    public Sprite GetTileSet(int x, int y) => Tileset[GetId(x, y)];
    public Sprite GetTileSet(int id) => Tileset[id];
    
}