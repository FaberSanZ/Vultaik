using System.Numerics;
using Vortice.Direct3D11;
using Vortice.DXGI;
using Vortice.WIC;

namespace Vultaik;

public sealed class AssetSystem : IDisposable
{
    private readonly ID3D11Device _device;
    private readonly Dictionary<string, Texture2D> _textures = new(StringComparer.OrdinalIgnoreCase);

    public AssetSystem(ID3D11Device device)
    {
        _device = device;
    }

    public Texture2D LoadTexture(string filePath)
    {
        string fullPath = Path.GetFullPath(filePath, AppContext.BaseDirectory);

        if (_textures.TryGetValue(fullPath, out Texture2D? cached))
            return cached;

        using IWICImagingFactory2 factory = new();
        using IWICBitmapDecoder decoder = factory.CreateDecoderFromFileName(fullPath);
        using IWICBitmapFrameDecode frame = decoder.GetFrame(0);
        using IWICFormatConverter converter = factory.CreateFormatConverter();

        converter.Initialize(frame, Vortice.WIC.PixelFormat.Format32bppRGBA).CheckError();

        uint width = (uint)frame.Size.Width;
        uint height = (uint)frame.Size.Height;

        uint[] pixels = new uint[width * height];
        converter.CopyPixels(width * 4, pixels);

        ID3D11Texture2D resource = _device.CreateTexture2D(pixels, Format.R8G8B8A8_UNorm, width, height);
        ID3D11ShaderResourceView? view = null;

        try
        {
            view = _device.CreateShaderResourceView(resource);

            Texture2D texture = new(resource, view, width, height);
            _textures.Add(fullPath, texture);

            return texture;
        }
        catch
        {
            view?.Dispose();
            resource.Dispose();
            throw;
        }
    }


    public AnimationClip LoadAnimation(string filePath, int width, int height, float fps, Vector2 pivot)
    {
        Texture2D texture = LoadTexture(filePath);

        int columns = (int)texture.Width / width;
        int rows = (int)texture.Height / height;

        Sprite[] frames = new Sprite[columns * rows];

        for (int i = 0; i < frames.Length; i++)
        {
            int x = (i % columns) * width;
            int y = (i / columns) * height;

            frames[i] = new Sprite(texture, x, y, width, height, pivot);
        }

        return new AnimationClip(frames, fps);
    }


    public void Dispose()
    {
        foreach (Texture2D texture in _textures.Values)
            texture.Dispose();

        _textures.Clear();
    }
}