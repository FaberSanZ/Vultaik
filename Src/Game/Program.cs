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

        string shaderSource =

            """
            float4 VS(uint id : SV_VertexID) : SV_Position
            {
                float2 positions[3] = 
                {
                    float2(0.0, 0.6),
                    float2(0.5, -0.5),
                    float2(-0.5, -0.5)
                };

                return float4(positions[id], 0.0, 1.0);
            }

            float4 PS() : SV_Target
            {
                return float4(0.25, 0.95, 0.25, 1.0);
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

            // draw triangle
            cmd.VSSetShader(vertexShader);
            cmd.PSSetShader(pixelShader);
            cmd.IASetPrimitiveTopology(PrimitiveTopology.TriangleList);
            cmd.Draw(3, 0);




            swapChain.Present(1, PresentFlags.None);
        }
    }
}
