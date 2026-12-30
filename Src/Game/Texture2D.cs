using Vortice.Direct3D11;

namespace Vultaik;

public sealed class Texture2D : IDisposable
{
    public ID3D11Texture2D Resource { get; }
    public ID3D11ShaderResourceView View { get; }

    public uint Width { get; }
    public uint Height { get; }

    public Texture2D(ID3D11Texture2D resource, ID3D11ShaderResourceView view, uint width, uint height)
    {
        Resource = resource;
        View = view;
        Width = width;
        Height = height;
    }

    public void Dispose()
    {
        View.Dispose();
        Resource.Dispose();
    }
}