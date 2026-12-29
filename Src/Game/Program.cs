using Vultaik;
using Vortice.Direct3D11;
using Vortice.Direct3D;
using Vortice.DXGI;
using Vortice.Mathematics;
using static Vortice.DXGI.DXGI;
using static Vortice.Direct3D11.D3D11;



internal static class Program
{
    public static void Main()
    {
        GameWindow window = new GameWindow();


        // rendering initialization
        ID3D11Device device = D3D11CreateDevice(DriverType.Hardware, DeviceCreationFlags.BgraSupport, FeatureLevel.Level_11_0);
        ID3D11DeviceContext cmd = device.ImmediateContext;
        IDXGIFactory2 factory = CreateDXGIFactory2<IDXGIFactory2>(false);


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

        IDXGISwapChain1 swapChain = factory.CreateSwapChainForHwnd(device, window.Handle, description);
        ID3D11Texture2D backBuffer = swapChain.GetBuffer<ID3D11Texture2D>(0);
        ID3D11RenderTargetView renderTargetView = device.CreateRenderTargetView(backBuffer);

        while (window.IsRunning)
        {
            window.PumpMessages();


            cmd.ClearRenderTargetView(renderTargetView, new Color4(0.2f, 0.4f, 0.6f, 1.0f));
            swapChain.Present(1, PresentFlags.None);
        }
    }
}
