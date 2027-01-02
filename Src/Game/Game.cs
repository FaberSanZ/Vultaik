using System.Numerics;
using Vortice.Mathematics;

namespace Vultaik;

public sealed class Game : GameBase
{
    private float _playerSpeed = 200.0f;

    private AnimationClip _run = null!;
    private float _animationTime;

    protected override string Title => "Vultaik Lite";
    protected override Color4 ClearColor => new(0.08f, 0.08f, 0.10f, 1.0f);


    protected override void OnInitialize(World world)
    {
        Texture2D texture = Assets.LoadTexture("Assets/Gecko/Run_Forward/Grid_00.png");

        Sprite[] frames = new Sprite[30];

        int columns = (int)texture.Width / 256;
        Vector2 pivot = new(0.595815f, 0.858209f);

        for (int i = 0; i < frames.Length; i++)
        {
            int x = (i % columns) * 256;
            int y = (i / columns) * 256;

            frames[i] = new Sprite(texture, x, y, 256, 256, pivot);
        }

        _run = new AnimationClip(frames, 60.0f);



        Entity player = world.CreateEntity();
        world.Set<NameComponent>(player).Name = "Player";

        ref TransformComponent transform = ref world.Set<TransformComponent>(player);
        transform.Position = Vector3.Zero;
        transform.Rotation = Quaternion.Identity;
        transform.Scale = new Vector3(256, 256, 1);

        world.Set<SpriteComponent>(player).Sprite = _run.Frames[0];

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
        foreach (Entity entity in world.Query<NameComponent, TransformComponent>())
        {
            if (world.Get<NameComponent>(entity).Name != "Player")
                continue;

            ref TransformComponent transform = ref world.Get<TransformComponent>(entity);

            float movement = 0.0f;

            if (GameInput.IsKeyDown(KeyCode.A)) movement -= 1.0f;
            if (GameInput.IsKeyDown(KeyCode.D)) movement += 1.0f;

            transform.Position.X += movement * _playerSpeed * deltaTime;


            _animationTime = (_animationTime + deltaTime) % _run.Duration;

            world.Get<SpriteComponent>(entity).Sprite = _run.GetFrame(_animationTime);
        }
    }

    protected override void OnRender(World world)
    {
        foreach (Entity entity in world.Query<TransformComponent, SpriteComponent>())
        {
            ref TransformComponent transform = ref world.Get<TransformComponent>(entity);
            ref SpriteComponent sprite = ref world.Get<SpriteComponent>(entity);

            Matrix4x4 matrix = Matrix4x4.CreateScale(transform.Scale) * Matrix4x4.CreateFromQuaternion(transform.Rotation) * Matrix4x4.CreateTranslation(transform.Position);

            Renderer.Draw(in sprite.Sprite, in matrix);
        }
    }

    protected override void OnDestroy(World world)
    {
    }
}