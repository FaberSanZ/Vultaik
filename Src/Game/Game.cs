using System.Numerics;
using Vortice.Direct3D11;
using Vortice.DXGI;
using Vortice.Mathematics;
using Vortice.WIC;

namespace Vultaik;

public sealed class Game : GameBase
{
    private ID3D11Texture2D _texture = null!;
    private ID3D11ShaderResourceView _textureView = null!;

    private Vector2 _playerPosition = Vector2.Zero;
    private float _playerSpeed = 200.0f;
    private float _animationTime;
    private int _direction;

    protected override string Title => "Vultaik Lite";
    protected override Color4 ClearColor => new(0.2f, 0.6f, 0.4f, 1.0f);

    protected override void OnInitialize()
    {
        // Load texture
        string path = Path.Combine(AppContext.BaseDirectory, "Assets", "Reptile.png");

        using IWICImagingFactory2 wicFactory = new();
        using IWICBitmapDecoder decoder = wicFactory.CreateDecoderFromFileName(path);
        using IWICBitmapFrameDecode frame = decoder.GetFrame(0);
        using IWICFormatConverter converter = wicFactory.CreateFormatConverter();

        converter.Initialize(frame, Vortice.WIC.PixelFormat.Format32bppRGBA).CheckError();

        uint textureWidth = (uint)frame.Size.Width;
        uint textureHeight = (uint)frame.Size.Height;

        uint[] pixels = new uint[textureWidth * textureHeight];
        converter.CopyPixels(textureWidth * 4, pixels);

        _texture = Renderer.Device.CreateTexture2D(pixels, Format.R8G8B8A8_UNorm, textureWidth, textureHeight);
        _textureView = Renderer.Device.CreateShaderResourceView(_texture);

        // Camera
        Matrix4x4 view = Matrix4x4.CreateTranslation(0, 0, 10);
        Matrix4x4 projection = Matrix4x4.CreateOrthographicLeftHanded(Window.ClientWidth, Window.ClientHeight, 0.1f, 100.0f);

        Renderer.SetCamera(view, projection);
    }

    protected override void OnUpdate(float deltaTime)
    {
        Vector2 movement = Vector2.Zero;

        if (GameInput.IsKeyDown(KeyCode.W)) movement.Y += 1;
        if (GameInput.IsKeyDown(KeyCode.S)) movement.Y -= 1;
        if (GameInput.IsKeyDown(KeyCode.A)) movement.X -= 1;
        if (GameInput.IsKeyDown(KeyCode.D)) movement.X += 1;

        if (movement != Vector2.Zero)
        {
            movement = Vector2.Normalize(movement);
            _playerPosition += movement * _playerSpeed * deltaTime;

            if (movement.X != 0) _direction = movement.X > 0 ? 3 : 2;
            else _direction = movement.Y > 0 ? 1 : 0;

            _animationTime += deltaTime;
        }
        else
        {
            _animationTime = 0.0f;
        }
    }

    protected override void OnRender()
    {
        Matrix4x4 world = Matrix4x4.CreateScale(128, 128, 1) * Matrix4x4.CreateTranslation(MathF.Round(_playerPosition.X), MathF.Round(_playerPosition.Y), 0);

        int animationFrame = (int)(_animationTime * 7.0f) % 4;
        Vector4 uvRect = new Vector4(_direction * 0.25f, animationFrame * 0.25f, 0.25f, 0.25f);

        Renderer.Draw(_textureView, in world, uvRect);
    }

    protected override void OnDestroy()
    {
        _textureView?.Dispose();
        _texture?.Dispose();
    }
}