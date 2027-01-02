using System.Numerics;
using Vortice.Mathematics;

namespace Vultaik;

public sealed class Game : GameBase
{

    private AnimationClip _idle = null!;
    private AnimationClip _run = null!;
    private AnimationClip _currentAnimation = null!;
    private float _animationTime;



    private float _playerSpeed = 436.0f;
    private float _acceleration = 3000.0f;
    private float _deceleration = 4000.0f;
    private float _velocityX;
    private float _facing = 1.0f;
    private readonly UIContext _ui = new();
    private UIRenderer _uiRenderer = null!;

    private Panel _panel = null!;

    protected override string Title => "Vultaik Lite";
    protected override Color4 ClearColor => new(0.08f, 0.08f, 0.10f, 1.0f);


    protected override void OnInitialize(World world)
    {
        Vector2 pivot = new(0.595815f, 0.858209f);

        _idle = Assets.LoadAnimation("Assets/Gecko/Idle.png", 256, 256, 60, pivot);
        _run = Assets.LoadAnimation("Assets/Gecko/Run_Forward.png", 256, 256, 60, pivot);

        _currentAnimation = _idle;

        Entity player = world.CreateEntity();
        world.Set<NameComponent>(player).Name = "Player";
        world.Set<SpriteComponent>(player).Sprite = _idle.Frames[0];

        ref TransformComponent transform = ref world.Set<TransformComponent>(player);
        transform.Position = Vector3.Zero;
        transform.Rotation = Quaternion.Identity;
        transform.Scale = new Vector3(256, 256, 1);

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


        _uiRenderer = new UIRenderer(Renderer.Device, Renderer.DeviceContext);

        _panel = new Panel()
        {
            Size = new Vector2(200, 200),
            BackgroundColor = new Vector4(0.2f, 0.7f, 0.5f, 1.0f),
            Position = new Vector2(50, 50)
        };



        Panel header = new()
        {
            Position = new Vector2(20, 20),
            Size = new Vector2(160, 50),
            BackgroundColor = new Vector4(0.15f, 0.23f, 0.31f, 1.0f)
        };

        Panel content = new()
        {
            Position = new Vector2(20, 90),
            Size = new Vector2(70, 70),
            BackgroundColor = new Vector4(0.94f, 0.71f, 0.36f, 1.0f)
        };

        _panel.AddChild(header);
        _panel.AddChild(content);

        _ui.Root.AddChild(_panel);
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

            float targetSpeed = movement * _playerSpeed;
            float acceleration = movement != 0 ? _acceleration : _deceleration;

            _velocityX = MoveTowards(_velocityX, targetSpeed, acceleration * deltaTime);

            transform.Position.X += _velocityX * deltaTime;

            if (_velocityX != 0)
                _facing = MathF.Sign(_velocityX);

            AnimationClip nextAnimation = MathF.Abs(_velocityX) > 0.1f ? _run : _idle;

            if (_currentAnimation != nextAnimation)
            {
                _currentAnimation = nextAnimation;
                _animationTime = 0.0f;
            }

            float animationSpeed = _currentAnimation == _run ? MathF.Abs(_velocityX) / _playerSpeed : 1.0f;

            _animationTime = (_animationTime + deltaTime * animationSpeed) % _currentAnimation.Duration;

            world.Get<SpriteComponent>(entity).Sprite = _currentAnimation.GetFrame(_animationTime);
        }


        float speed = 300.0f * deltaTime;
        Vector2 movementUI = Vector2.Zero;

        if (GameInput.IsKeyDown(KeyCode.Left)) movementUI.X -= 1;
        if (GameInput.IsKeyDown(KeyCode.Right)) movementUI.X += 1;
        if (GameInput.IsKeyDown(KeyCode.Up)) movementUI.Y -= 1;
        if (GameInput.IsKeyDown(KeyCode.Down)) movementUI.Y += 1;

        _panel.Position += movementUI * speed;

    }

    private static float MoveTowards(float current, float target, float maxDelta)
    {
        return current + Math.Clamp(target - current, -maxDelta, maxDelta);
    }


    protected override void OnRender(World world)
    {
        foreach (Entity entity in world.Query<TransformComponent, SpriteComponent>())
        {
            ref TransformComponent transform = ref world.Get<TransformComponent>(entity);
            ref SpriteComponent sprite = ref world.Get<SpriteComponent>(entity);

            Vector3 scale = transform.Scale;

            if (world.Has<NameComponent>(entity) && world.Get<NameComponent>(entity).Name == "Player")
                scale.X *= _facing;

            Matrix4x4 matrix = Matrix4x4.CreateScale(scale) * Matrix4x4.CreateFromQuaternion(transform.Rotation) * Matrix4x4.CreateTranslation(transform.Position);

            Renderer.Draw(in sprite.Sprite, in matrix);
        }

        _ui.Render(_uiRenderer, new Vector2(Renderer.Width, Renderer.Height));
    }

    protected override void OnDestroy(World world)
    {
        _uiRenderer?.Dispose();
    }
}