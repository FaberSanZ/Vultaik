using System.Numerics;
using System.Reflection.Metadata;
using Vortice.Direct3D11;
using Vortice.DXGI;
using Vortice.Mathematics;
using Vortice.WIC;

namespace Vultaik;

public sealed class Game : GameBase
{
    private Texture2D _reptile = null!;

    private Vector2 _playerPosition = Vector2.Zero;
    private float _playerSpeed = 200.0f;
    private float _animationTime;
    private int _direction;

    protected override string Title => "Vultaik Lite";
    protected override Color4 ClearColor => new(0.2f, 0.6f, 0.4f, 1.0f);

    protected override void OnInitialize(World world)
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
        _reptile = Assets.LoadTexture("Assets/Reptile.png");



        Matrix4x4 view = Matrix4x4.CreateTranslation(0, 0, 10);
        Matrix4x4 projection = Matrix4x4.CreateOrthographicLeftHanded(Window.ClientWidth, Window.ClientHeight, 0.1f, 100.0f);

        Renderer.SetCamera(view, projection);



        Entity player = world.CreateEntity();

        world.Set<NameComponent>(player).Name = "Player";

        ref TransformComponent transform = ref world.Set<TransformComponent>(player);
        transform.Position = Vector3.Zero;
        transform.Rotation = Quaternion.Identity;
        transform.Scale = new Vector3(128, 128, 1);

        world.Set<SpriteComponent>(player).Sprite = new Sprite(_reptile, 0, 0, 16, 16);



        Entity enemy = world.CreateEntity();

        world.Set<NameComponent>(enemy).Name = "Enemy";

        ref TransformComponent enemyTransform = ref world.Set<TransformComponent>(enemy);
        enemyTransform.Position = new Vector3(200, 0, 0);
        enemyTransform.Rotation = Quaternion.Identity;
        enemyTransform.Scale = new Vector3(128, 128, 1);

        world.Set<SpriteComponent>(enemy).Sprite = new Sprite(_reptile, 1, 0, 16, 16);



        Entity camera = world.CreateEntity();

        world.Set<NameComponent>(camera).Name = "Camera";

        ref TransformComponent cameraTransform = ref world.Set<TransformComponent>(camera);
        cameraTransform.Position = new Vector3(0, 0, -10);
        cameraTransform.Rotation = Quaternion.Identity;
        cameraTransform.Scale = Vector3.One;

        ref CameraComponent cameraComponent = ref world.Set<CameraComponent>(camera);
        cameraComponent.Size = Window.ClientHeight;
        cameraComponent.NearPlane = 0.1f;
        cameraComponent.FarPlane = 100.0f;
    }

    protected override void OnUpdate(World world, float deltaTime)
    {



        foreach (Entity entity in world.Query<NameComponent, SpriteComponent>())
        {
            ref NameComponent name = ref world.Get<NameComponent>(entity);
            if(name.Name == "Player")
            {
                ref TransformComponent transform = ref world.Get<TransformComponent>(entity);


                Vector2 movement = Vector2.Zero;

                if (GameInput.IsKeyDown(KeyCode.W)) movement.Y += 1;
                if (GameInput.IsKeyDown(KeyCode.S)) movement.Y -= 1;
                if (GameInput.IsKeyDown(KeyCode.A)) movement.X -= 1;
                if (GameInput.IsKeyDown(KeyCode.D)) movement.X += 1;

                if (movement != Vector2.Zero)
                {
                    movement = Vector2.Normalize(movement);
                    transform.Position += new Vector3(movement, 0) * _playerSpeed * deltaTime;


                    if (movement.X != 0) _direction = movement.X > 0 ? 3 : 2;
                    else _direction = movement.Y > 0 ? 1 : 0;

                    _animationTime += deltaTime;
                }
                else
                {
                    _animationTime = 0.0f;
                }



                int animationFrame = (int)(_animationTime * 7.0f) % 4;
                world.Get<SpriteComponent>(entity).Sprite = new Sprite(_reptile, _direction * 16, animationFrame * 16, 16, 16);


                foreach (Entity camera in world.Query<TransformComponent, CameraComponent>())
                {
                    ref TransformComponent cameraTransform = ref world.Get<TransformComponent>(camera);

                    cameraTransform.Position.X = transform.Position.X;
                    cameraTransform.Position.Y = transform.Position.Y;

                    break;
                }
            }
        }


    }

    protected override void OnRender(World world)
    {
        foreach (Entity entity in world.Query<TransformComponent, SpriteComponent>())
        {
            ref TransformComponent transform = ref world.Get<TransformComponent>(entity);
            ref SpriteComponent sprite = ref world.Get<SpriteComponent>(entity);

            Vector3 position = transform.Position;
            position.X = MathF.Round(position.X);
            position.Y = MathF.Round(position.Y);

            Matrix4x4 matrix = Matrix4x4.CreateScale(transform.Scale) * Matrix4x4.CreateFromQuaternion(transform.Rotation) * Matrix4x4.CreateTranslation(position);

            Renderer.Draw(in sprite.Sprite, in matrix);
        }
    }

    protected override void OnDestroy(World world)
    {

    }
}