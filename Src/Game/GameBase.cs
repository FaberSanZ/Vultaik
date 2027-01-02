using System.Numerics;
using Vortice.Mathematics;

namespace Vultaik;

public abstract class GameBase : IDisposable
{
    private GameWindow _window = null!;
    private readonly GameTime _gameTime = new();
    private readonly RenderSystem _renderer = new();
    private AssetSystem _assets = null!;
    private readonly World _world = new();
    private readonly CameraSystem _camera = new();

    private bool _started;
    private bool _disposed;

    protected GameWindow Window => _window;
    protected GameTime Time => _gameTime;
    protected RenderSystem Renderer => _renderer;
    protected AssetSystem Assets => _assets;
    protected World World => _world;



    protected virtual string Title => "Vultaik Lite";
    protected virtual uint Width => 1280;
    protected virtual uint Height => 720;
    protected virtual bool Resizable => false;
    protected virtual Color4 ClearColor => new(0.22f, 0.32f, 0.28f, 1.0f);

    public void Run()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        if (_started) 
            throw new InvalidOperationException("GameBase.Run() can only be called once.");

        _started = true;

        try
        {
            InitializeEngine();

            try
            {
                OnInitialize(_world);
                _gameTime.Reset();

                while (_window.IsRunning)
                {
                    _window.PumpMessages();

                    if (!_window.IsRunning) break;

                    _gameTime.Update();

                    OnUpdate(_world, _gameTime.DeltaTime);


                    float aspectRatio = _renderer.Width / (float)_renderer.Height;

                    if (_camera.TryGetMatrices(_world, aspectRatio, out Matrix4x4 view, out Matrix4x4 projection))
                        _renderer.SetCamera(view, projection);

                    _renderer.BeginFrame(new(0.42f, 0.57f, 0.70f, 1.0f));
                    OnRender(_world);
                    _renderer.Present();
                }
            }
            finally
            {
                OnDestroy(_world);
            }
        }
        finally
        {
            Dispose();
        }
    }

    protected virtual void OnInitialize(World world) { }
    protected virtual void OnUpdate(World world, float deltaTime) { }
    protected virtual void OnRender(World world) { }
    protected virtual void OnDestroy(World world) { }

    private void InitializeEngine()
    {
        _window = new GameWindow(new GameWindow.Config
        {
            Title = Title,
            Width = Width,
            Height = Height,
            Resizable = Resizable
        });

        _renderer.Initialize(_window.Handle, _window.ClientWidth, _window.ClientHeight);


        _renderer.Initialize(_window.Handle, _window.ClientWidth, _window.ClientHeight);
        _assets = new AssetSystem(_renderer.Device);
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;




        _assets?.Dispose();
        _renderer.Dispose();
        _window?.Dispose();


    }
}