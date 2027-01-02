using System.Numerics;
using Vortice.D3DCompiler;
using Vortice.Direct3D;
using Vortice.Direct3D11;
using Vortice.DXGI;
using Vortice.Mathematics;
using static Vortice.Direct3D11.D3D11;
using static Vortice.DXGI.DXGI;

namespace Vultaik;

public sealed class RenderSystem : IDisposable
{
    private ID3D11Device _device = null!;
    private ID3D11DeviceContext _deviceContext = null!;
    private IDXGIFactory2 _factory = null!;
    private IDXGISwapChain1 _swapChain = null!;
    private ID3D11Texture2D _backBuffer = null!;
    private ID3D11RenderTargetView _renderTargetView = null!;
    private ID3D11Texture2D _depthStencilBuffer = null!;
    private ID3D11DepthStencilView _depthStencilView = null!;
    private ID3D11DepthStencilState _depthStencilState = null!;

    private ID3D11RasterizerState _rasterizerState = null!;

    private ID3D11VertexShader _vertexShader = null!;
    private ID3D11PixelShader _pixelShader = null!;
    private ID3D11SamplerState _sampler = null!;
    private ID3D11BlendState _blendState = null!;
    private ID3D11Buffer _constantBuffer = null!;

    private Matrix4x4 _viewProjection = Matrix4x4.Identity;
    private SpriteConstants _spriteConstants;
    private bool _initialized;
    private bool _disposed;

    public uint Width { get; private set; }
    public uint Height { get; private set; }
    public uint FrameCount => 2;

    public ID3D11Device Device => _device;
    public ID3D11DeviceContext DeviceContext => _deviceContext;


    private struct SpriteConstants
    {
        public Matrix4x4 WorldViewProjection;
        public Vector4 UVRect;
    }

    public void Initialize(nint hwnd, uint width, uint height)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        if (_initialized) return;

        Width = width;
        Height = height;

        _device = D3D11CreateDevice(DriverType.Hardware, DeviceCreationFlags.BgraSupport, FeatureLevel.Level_11_0);
        _deviceContext = _device.ImmediateContext;
        _factory = CreateDXGIFactory2<IDXGIFactory2>(false);

        SwapChainDescription1 description = new()
        {
            Width = Width,
            Height = Height,
            Format = Format.R8G8B8A8_UNorm,
            BufferCount = FrameCount,
            BufferUsage = Usage.RenderTargetOutput,
            SampleDescription = SampleDescription.Default,
            SwapEffect = SwapEffect.FlipDiscard
        };

        _swapChain = _factory.CreateSwapChainForHwnd(_device, hwnd, description);

        CreateBackBuffer();
        CreateDepthResources();
        CreateShaders();
        CreateSpriteResources();

        _initialized = true;
    }

    public void SetCamera(Matrix4x4 view, Matrix4x4 projection)
    {
        _viewProjection = view * projection;
    }

    public void BeginFrame(Color4 clearColor)
    {
        _deviceContext.OMSetRenderTargets(_renderTargetView, _depthStencilView);
        _deviceContext.ClearRenderTargetView(_renderTargetView, clearColor);
        _deviceContext.ClearDepthStencilView(_depthStencilView, DepthStencilClearFlags.Depth, 1.0f, 0);
        _deviceContext.OMSetBlendState(_blendState);
        _deviceContext.OMSetDepthStencilState(_depthStencilState, 0);
        _deviceContext.RSSetViewport(new Viewport(Width, Height));
        _deviceContext.RSSetState(_rasterizerState);

        _deviceContext.IASetPrimitiveTopology(PrimitiveTopology.TriangleStrip);
        _deviceContext.VSSetShader(_vertexShader);
        _deviceContext.PSSetShader(_pixelShader);
        _deviceContext.VSSetConstantBuffer(0, _constantBuffer);
        _deviceContext.PSSetSampler(0, _sampler);
    }

    public void Draw(ID3D11ShaderResourceView texture, in Matrix4x4 world, Vector4 uvRect)
    {
        _spriteConstants.WorldViewProjection = world * _viewProjection;
        _spriteConstants.UVRect = uvRect;

        _deviceContext.UpdateSubresource(in _spriteConstants, _constantBuffer);
        _deviceContext.PSSetShaderResource(0, texture);
        _deviceContext.Draw(4, 0);
    }


    public void Draw(in Sprite sprite, in Matrix4x4 world)
    {
        Vector3 offset = new(0.5f - sprite.Pivot.X, sprite.Pivot.Y - 0.5f, 0.0f);
        Matrix4x4 matrix = Matrix4x4.CreateTranslation(offset) * world;

        Draw(sprite.Texture.View, in matrix, sprite.UVRect);
    }

    public void Draw(Tilemap tilemap, in Matrix4x4 world)
    {
        for (int y = 0; y < tilemap.Height; y++)
        {
            for (int x = 0; x < tilemap.Width; x++)
            {
                int tileId = tilemap.GetId(x, y);

                if (tileId < 0) 
                    continue;

                Sprite sprite = tilemap.Tileset[tileId];
                float size = tilemap.TileSize;

                Matrix4x4 tileWorld = Matrix4x4.CreateScale(size, size, 1) * Matrix4x4.CreateTranslation((x + 0.5f) * size, -(y + 0.5f) * size, 0) * world;

                Draw(in sprite, in tileWorld);
            }
        }
    }

    public void Present() => _swapChain.Present(1, PresentFlags.None);

    private void CreateBackBuffer()
    {
        _backBuffer = _swapChain.GetBuffer<ID3D11Texture2D>(0);
        _renderTargetView = _device.CreateRenderTargetView(_backBuffer);
    }

    private void CreateDepthResources()
    {
        _depthStencilBuffer = _device.CreateTexture2D(Format.D32_Float, Width, Height, mipLevels: 1, bindFlags: BindFlags.DepthStencil);
        _depthStencilView = _device.CreateDepthStencilView(_depthStencilBuffer);
        _depthStencilState = _device.CreateDepthStencilState(new DepthStencilDescription(true, DepthWriteMask.All, ComparisonFunction.LessEqual));
    }


    private void CreateShaders()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "Assets", "Sprite.hlsl");

        _vertexShader = _device.CreateVertexShader(Compiler.CompileFromFile(path, "VS", "vs_5_0").Span);
        _pixelShader = _device.CreatePixelShader(Compiler.CompileFromFile(path, "PS", "ps_5_0").Span);
    }

    private void CreateSpriteResources()
    {
        _sampler = _device.CreateSamplerState(SamplerDescription.LinearClamp);
        _blendState = _device.CreateBlendState(BlendDescription.NonPremultiplied);
        _rasterizerState = _device.CreateRasterizerState(RasterizerDescription.CullNone);
        _constantBuffer = _device.CreateBuffer(new[] { _spriteConstants }, BindFlags.ConstantBuffer);
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;

        _deviceContext?.ClearState();

        _constantBuffer?.Dispose();
        _blendState?.Dispose();
        _rasterizerState?.Dispose();
        _sampler?.Dispose();
        _pixelShader?.Dispose();
        _vertexShader?.Dispose();
        _depthStencilState?.Dispose();
        _depthStencilView?.Dispose();
        _depthStencilBuffer?.Dispose();
        _renderTargetView?.Dispose();
        _backBuffer?.Dispose();
        _swapChain?.Dispose();
        _factory?.Dispose();
        _deviceContext?.Dispose();
        _device?.Dispose();

        _initialized = false;
    }
}