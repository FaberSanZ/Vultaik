using Vortice.Mathematics;

namespace Vultaik;

public abstract class GameBase : IDisposable
{
    private GameWindow _window = null!;
    private readonly GameTime _gameTime = new();
    private readonly RenderSystem _renderer = new();

    private AssetSystem _assets = null!;

    private bool _started;
    private bool _disposed;

    protected GameWindow Window => _window;
    protected GameTime Time => _gameTime;
    protected RenderSystem Renderer => _renderer;
    protected AssetSystem Assets => _assets;




    protected virtual string Title => "Vultaik Lite";
    protected virtual uint Width => 1280;
    protected virtual uint Height => 720;
    protected virtual bool Resizable => false;
    protected virtual Color4 ClearColor => new(0, 0, 0, 1);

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
                OnInitialize();
                _gameTime.Reset();

                while (_window.IsRunning)
                {
                    _window.PumpMessages();

                    if (!_window.IsRunning) break;

                    _gameTime.Update();

                    OnUpdate(_gameTime.DeltaTime);

                    _renderer.BeginFrame(ClearColor);
                    OnRender();
                    _renderer.Present();
                }
            }
            finally
            {
                OnDestroy();
            }
        }
        finally
        {
            Dispose();
        }
    }

    protected virtual void OnInitialize() { }
    protected virtual void OnUpdate(float deltaTime) { }
    protected virtual void OnRender() { }
    protected virtual void OnDestroy() { }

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