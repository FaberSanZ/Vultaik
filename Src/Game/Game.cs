using System.Numerics;
using Vortice.Mathematics;

namespace Vultaik;

public sealed class Game : GameBase
{
    private float _playerSpeed = 200.0f;

    protected override string Title => "Vultaik Lite";
    protected override Color4 ClearColor => new(0.08f, 0.08f, 0.10f, 1.0f);

    protected override void OnInitialize(World world)
    {
        Texture2D texture = Assets.LoadTexture("Assets/Gecko.png");

        Entity player = world.CreateEntity();
        world.Set<NameComponent>(player).Name = "Player";

        ref TransformComponent transform = ref world.Set<TransformComponent>(player);
        transform.Position = Vector3.Zero;
        transform.Rotation = Quaternion.Identity;
        transform.Scale = new Vector3(256.0f * texture.Width / texture.Height, 256.0f, 1.0f);

        world.Set<SpriteComponent>(player).Sprite = new Sprite(texture);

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