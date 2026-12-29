using Vortice.D3DCompiler;
using Vortice.Direct3D;
using Vortice.Direct3D11;
using Vortice.DXGI;
using Vortice.Mathematics;
using Vultaik;
using static Vortice.Direct3D11.D3D11;
using static Vortice.DXGI.DXGI;



internal static class Program
{
    public static void Main()
    {
        GameWindow window = new GameWindow();


        // rendering initialization
        using ID3D11Device device = D3D11CreateDevice(DriverType.Hardware, DeviceCreationFlags.BgraSupport, FeatureLevel.Level_11_0);
        using ID3D11DeviceContext cmd = device.ImmediateContext;
        using IDXGIFactory2 factory = CreateDXGIFactory2<IDXGIFactory2>(false);


        SwapChainDescription1 description = new()
        {
            Width = window.ClientWidth,
            Height = window.ClientHeight,
            Format = Format.R8G8B8A8_UNorm,
            BufferCount = 2,
            BufferUsage = Usage.RenderTargetOutput,
            SampleDescription = SampleDescription.Default,
            SwapEffect = SwapEffect.FlipDiscard
        };

        using IDXGISwapChain1 swapChain = factory.CreateSwapChainForHwnd(device, window.Handle, description);
        using ID3D11Texture2D backBuffer = swapChain.GetBuffer<ID3D11Texture2D>(0);
        using ID3D11RenderTargetView renderTargetView = device.CreateRenderTargetView(backBuffer);

        //uint[] pixels =
        //{
        //    0xFFFF0000, 0xFF00FF00,
        //    0xFF0000FF, 0xFFFFFF00
        //};

        uint textureWidth = 16;
        uint textureHeight = 16;

        uint[] pixels = new uint[textureWidth * textureHeight];

        // Fill the pixel array with a gradient pattern
        for (uint x  = 0; x < textureWidth;  x++)
        {
            for (uint y = 0; y < textureHeight; y++)
            {
                uint red = (x * 255) / (textureWidth - 1);
                uint green = (y * 255) / (textureHeight - 1);
                uint blue = 128;
                uint alpha = 255;
                pixels[y * textureWidth + x] = (alpha << 24) | (red << 16) | (green << 8) | blue;
            }   
        }

        using ID3D11Texture2D texture = device.CreateTexture2D(pixels, Format.R8G8B8A8_UNorm, textureWidth, textureHeight);
        using ID3D11ShaderResourceView textureView = device.CreateShaderResourceView(texture);
        using ID3D11SamplerState sampler = device.CreateSamplerState(SamplerDescription.PointClamp);


        string shaderSource =

            """
            Texture2D<float4> SpriteTexture  : register(t0);
            SamplerState PointSampler : register(s0);

            struct VSOutput
            {
                float4 Position : SV_Position;
                float2 UV : TEXCOORD0;
            };

            VSOutput VS(uint id : SV_VertexID)
            {
                VSOutput output;

                float2 position = float2(id & 1, id >> 1);
                output.UV = position;

                position -= 0.5;
                position.y = -position.y;

                output.Position = float4(position, 0.0, 1.0);

                return output;
            }

            float4 PS(VSOutput input) : SV_Target
            {
                return SpriteTexture.Sample(PointSampler, input.UV);
            }


            """;

        using ID3D11VertexShader vertexShader = device.CreateVertexShader(Compiler.Compile(shaderSource, "VS", "Triangle", "vs_5_0").Span);
        using ID3D11PixelShader pixelShader = device.CreatePixelShader(Compiler.Compile(shaderSource, "PS", "Triangle", "ps_5_0").Span);


        while (window.IsRunning)
        {
            window.PumpMessages();

            cmd.OMSetRenderTargets(renderTargetView);
            cmd.ClearRenderTargetView(renderTargetView, new Color4(0.2f, 0.4f, 0.6f, 1.0f));
            cmd.RSSetViewport(new Viewport(window.ClientWidth, window.ClientHeight));

            // draw texture cuad 
            cmd.VSSetShader(vertexShader);
            cmd.PSSetShader(pixelShader);
            cmd.PSSetShaderResource(0, textureView);
            cmd.PSSetSampler(0, sampler);
            cmd.IASetPrimitiveTopology(PrimitiveTopology.TriangleStrip);
            cmd.Draw(4, 0);

            swapChain.Present(1, PresentFlags.None);
        }
    }
}
