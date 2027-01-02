using System.Numerics;
using Vortice.D3DCompiler;
using Vortice.Direct3D;
using Vortice.Direct3D11;

namespace Vultaik;

public sealed class UIRenderer : IDisposable
{
    private readonly ID3D11DeviceContext _context;
    private readonly ID3D11VertexShader _vertexShader;
    private readonly ID3D11PixelShader _pixelShader;
    private readonly ID3D11Buffer _constantBuffer;
    private readonly ID3D11DepthStencilState _depthStencilState;

    private Matrix4x4 _projection;
    private UIConstants _constants;

    private struct UIConstants
    {
        public Matrix4x4 WorldViewProjection;
        public Vector4 Color;
    }

    public UIRenderer(ID3D11Device device, ID3D11DeviceContext context)
    {
        _context = context;

        string path = Path.Combine(AppContext.BaseDirectory, "Assets", "UI.hlsl");

        _vertexShader = device.CreateVertexShader(Compiler.CompileFromFile(path, "VS", "vs_5_0").Span);
        _pixelShader = device.CreatePixelShader(Compiler.CompileFromFile(path, "PS", "ps_5_0").Span);

        _constantBuffer = device.CreateBuffer(new[] { _constants }, BindFlags.ConstantBuffer);
        _depthStencilState = device.CreateDepthStencilState(new DepthStencilDescription(false, DepthWriteMask.Zero, ComparisonFunction.Always));
    }

    public void Begin(Vector2 viewportSize)
    {
        _projection = Matrix4x4.CreateOrthographicOffCenter(0, viewportSize.X, viewportSize.Y, 0, 0, 1);

        _context.OMSetDepthStencilState(_depthStencilState, 0);
        _context.IASetPrimitiveTopology(PrimitiveTopology.TriangleStrip);

        _context.VSSetShader(_vertexShader);
        _context.PSSetShader(_pixelShader);

        _context.VSSetConstantBuffer(0, _constantBuffer);
        _context.PSSetConstantBuffer(0, _constantBuffer);
    }

    public void DrawRectangle(Vector2 position, Vector2 size, Vector4 color)
    {
        Matrix4x4 world = Matrix4x4.CreateScale(size.X, size.Y, 1) * Matrix4x4.CreateTranslation(position.X, position.Y, 0);

        _constants.WorldViewProjection = world * _projection;
        _constants.Color = color;

        _context.UpdateSubresource(in _constants, _constantBuffer);
        _context.Draw(4, 0);
    }

    public void Dispose()
    {
        _depthStencilState.Dispose();
        _constantBuffer.Dispose();
        _pixelShader.Dispose();
        _vertexShader.Dispose();
    }
}