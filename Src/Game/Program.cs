using System.Diagnostics;
using System.Numerics;
using Vortice.Direct3D11;
using Vortice.DXGI;
using Vortice.Mathematics;
using Vortice.WIC;
using Vultaik;

internal static class Program
{
    public static void Main()
    {
        using GameWindow window = new();
        using RenderSystem renderer = new();

        renderer.Initialize(window.Handle, window.ClientWidth, window.ClientHeight);

        // Load texture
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

        using ID3D11Texture2D texture = renderer.Device.CreateTexture2D(pixels, Format.R8G8B8A8_UNorm, textureWidth, textureHeight);
        using ID3D11ShaderResourceView textureView = renderer.Device.CreateShaderResourceView(texture);

        // Camera
        Matrix4x4 view = Matrix4x4.CreateTranslation(0, 0, 10);
        Matrix4x4 projection = Matrix4x4.CreateOrthographicLeftHanded(window.ClientWidth, window.ClientHeight, 0.1f, 100.0f);

        renderer.SetCamera(view, projection);

        // Game
        Stopwatch clock = Stopwatch.StartNew();

        Vector2 playerPosition = Vector2.Zero;
        float playerSpeed = 200.0f;
        float animationTime = 0.0f;
        double previousTime = 0.0;
        int direction = 0;

        while (window.IsRunning)
        {
            window.PumpMessages();
            if (!window.IsRunning) break;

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

            Matrix4x4 world = Matrix4x4.CreateScale(128, 128, 1) * Matrix4x4.CreateTranslation(MathF.Round(playerPosition.X), MathF.Round(playerPosition.Y), 0);

            int animationFrame = (int)(animationTime * 7.0f) % 4;
            Vector4 uvRect = new Vector4(direction * 0.25f, animationFrame * 0.25f, 0.25f, 0.25f);

            renderer.BeginFrame(new Color4(0.2f, 0.6f, 0.4f, 1.0f));
            renderer.Draw(textureView, in world, uvRect);
            renderer.Present();
        }
    }
}