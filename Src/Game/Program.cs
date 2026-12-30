using System.Diagnostics;
using System.Numerics;
using Vortice.D3DCompiler;
using Vortice.Direct3D;
using Vortice.Direct3D11;
using Vortice.DXGI;
using Vortice.Mathematics;
using Vortice.WIC;
using Vultaik;
using static Vortice.Direct3D11.D3D11;
using static Vortice.DXGI.DXGI;



internal static class Program
{
    private struct SpriteConstants
    {
        public Matrix4x4 WorldViewProjection;
        public Vector4 UVRect;
    }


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



        string path = "Assets/Reptile.png";

        using IWICImagingFactory2 wicFactory = new();
        using IWICBitmapDecoder decoder = wicFactory.CreateDecoderFromFileName(path);
        using IWICBitmapFrameDecode frame = decoder.GetFrame(0);
        using IWICFormatConverter converter = wicFactory.CreateFormatConverter();

        converter.Initialize(frame, Vortice.WIC.PixelFormat.Format32bppRGBA).CheckError();

        uint textureWidth = (uint)frame.Size.Width;
        uint textureHeight = (uint)frame.Size.Height;


        uint[] pixels = new uint[textureWidth * textureHeight];
        converter.CopyPixels(textureWidth * 4, pixels);


        using ID3D11Texture2D texture = device.CreateTexture2D(pixels, Format.R8G8B8A8_UNorm, textureWidth, textureHeight);
        using ID3D11ShaderResourceView textureView = device.CreateShaderResourceView(texture);
        using ID3D11SamplerState sampler = device.CreateSamplerState(SamplerDescription.PointClamp);

        // blend state for transparency
        using ID3D11BlendState blendState = device.CreateBlendState(BlendDescription.NonPremultiplied);



        Matrix4x4 word = Matrix4x4.CreateScale(128, 128, 1);
        Matrix4x4 view = Matrix4x4.CreateTranslation(0, 0, 10);
        Matrix4x4 projection = Matrix4x4.CreateOrthographicLeftHanded(window.ClientWidth, window.ClientHeight, 0.1f, 100.0f);
        Matrix4x4 wvp = word * view * projection;


        SpriteConstants constants = new()
        {
            WorldViewProjection = wvp,
            UVRect = new Vector4(0.75f, 0, 0.25f, 0.25f)
        };

        using ID3D11Buffer constantBuffer = device.CreateBuffer(new[] { constants }, BindFlags.ConstantBuffer);
        string shaderSource =

            """
            Texture2D<float4> SpriteTexture : register(t0);
            SamplerState PointSampler : register(s0);

            cbuffer Transform : register(b0)
            {
                row_major float4x4 WorldViewProjection;
                float4 UVRect;
            };

            struct VSOutput
            {
                float4 Position : SV_Position;
                float2 UV : TEXCOORD0;
            };

            VSOutput VS(uint id : SV_VertexID)
            {
                VSOutput output;

                float2 position = float2(id & 1, id >> 1);
                output.UV = position * UVRect.zw + UVRect.xy;

                position -= 0.5;
                position.y = -position.y;

                output.Position = mul(float4(position, 0.0, 1.0), WorldViewProjection);

                return output;
            }

            float4 PS(VSOutput input) : SV_Target
            {
                return SpriteTexture.Sample(PointSampler, input.UV);
            }


            """;

        using ID3D11VertexShader vertexShader = device.CreateVertexShader(Compiler.Compile(shaderSource, "VS", "Triangle", "vs_5_0").Span);
        using ID3D11PixelShader pixelShader = device.CreatePixelShader(Compiler.Compile(shaderSource, "PS", "Triangle", "ps_5_0").Span);

        Stopwatch clock = Stopwatch.StartNew();

        Vector2 playerPosition = Vector2.Zero;
        float playerSpeed = 200.0f;
        float animationTime = 0.0f;
        double previousTime = 0.0;
        int direction = 0;


        while (window.IsRunning)
        {
            window.PumpMessages();

            double time = clock.Elapsed.TotalSeconds;
            float deltaTime = (float)Math.Min(time - previousTime, 0.1);
            previousTime = time;

            Vector2 movement = Vector2.Zero;

            if (GameInput.IsKeyDown(KeyCode.W)) movement.Y += 1;
            if (GameInput.IsKeyDown(KeyCode.S)) movement.Y -= 1;
            if (GameInput.IsKeyDown(KeyCode.A)) movement.X -= 1;
            if (GameInput.IsKeyDown(KeyCode.D)) movement.X += 1;

            if (movement != Vector2.Zero)
            {
                movement = Vector2.Normalize(movement);
                playerPosition += movement * playerSpeed * deltaTime;

                if (movement.X != 0) direction = movement.X > 0 ? 3 : 2;
                else direction = movement.Y > 0 ? 1 : 0;

                animationTime += deltaTime;
            }
            else
            {
                animationTime = 0.0f;
            }

            word = Matrix4x4.CreateScale(128, 128, 1) * Matrix4x4.CreateTranslation(MathF.Round(playerPosition.X), MathF.Round(playerPosition.Y), 0);
            wvp = word * view * projection;

            int animationFrame = (int)(animationTime * 7.0f) % 4;

            constants.WorldViewProjection = wvp;
            constants.UVRect = new Vector4(direction * 0.25f, animationFrame * 0.25f, 0.25f, 0.25f);

            cmd.UpdateSubresource(in constants, constantBuffer);


            cmd.OMSetRenderTargets(renderTargetView);
            cmd.ClearRenderTargetView(renderTargetView, new Color4(0.2f, 0.6f, 0.4f, 1.0f));
            cmd.OMSetRenderTargets(renderTargetView);
            cmd.OMSetBlendState(blendState);

            cmd.RSSetViewport(new Viewport(window.ClientWidth, window.ClientHeight));

            // draw texture cuad 
            cmd.VSSetShader(vertexShader);
            cmd.PSSetShader(pixelShader);
            cmd.PSSetShaderResource(0, textureView);
            cmd.PSSetSampler(0, sampler);
            cmd.IASetPrimitiveTopology(PrimitiveTopology.TriangleStrip);

            // set camera transform
            cmd.VSSetConstantBuffer(0, constantBuffer);
            cmd.Draw(4, 0);

            swapChain.Present(1, PresentFlags.None);
        }
    }
}
