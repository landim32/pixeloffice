using System.Windows.Forms;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelOffice.Core.Monitoring;

namespace PixelOffice;

internal sealed class OfficeGame : Game
{
    private const int FramesPerSecond = 12;

    private readonly GraphicsDeviceManager _graphics;
    private readonly AgentMonitor _monitor;
    private readonly bool _screenSaver;
    private readonly bool _topMost;
    private ScreenSaverExit? _exit;
    private SpriteBatch? _batch;
    private Scene? _scene;

    public OfficeGame(AgentMonitor monitor, bool screenSaver, bool topMost)
    {
        _monitor = monitor;
        _screenSaver = screenSaver;
        _topMost = topMost;
        _graphics = new GraphicsDeviceManager(this) { HardwareModeSwitch = false };
        TargetElapsedTime = TimeSpan.FromSeconds(1.0 / FramesPerSecond);
        InactiveSleepTime = TimeSpan.Zero;
        IsMouseVisible = !screenSaver;
        Window.Title = "PixelOffice";
    }

    protected override void Initialize()
    {
        var form = (Form)Control.FromHandle(Window.Handle)!;
        if (_screenSaver)
        {
            var bounds = Screen.PrimaryScreen!.Bounds;
            Window.IsBorderless = true;
            Resize(bounds.Width, bounds.Height);
            Window.Position = new Point(bounds.X, bounds.Y);
            form.TopMost = true;
            _exit = new ScreenSaverExit();
            form.Activate();
        }
        else
        {
            var scale = form.DeviceDpi / 96f;
            Window.AllowUserResizing = true;
            Resize((int)(Scene.Width * scale), (int)(Scene.Height * scale));
            form.TopMost = _topMost;
        }

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _batch = new SpriteBatch(GraphicsDevice);
        _scene = new Scene(GraphicsDevice, _batch);
    }

    protected override void Update(GameTime gameTime)
    {
        if (_exit is { UserReturned: true })
        {
            Exit();
        }

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        _scene!.Draw(_monitor.Snapshot, gameTime.TotalGameTime.TotalSeconds);
        base.Draw(gameTime);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _exit?.Dispose();
            _scene?.Dispose();
            _batch?.Dispose();
        }

        base.Dispose(disposing);
    }

    private void Resize(int width, int height)
    {
        _graphics.PreferredBackBufferWidth = width;
        _graphics.PreferredBackBufferHeight = height;
        _graphics.ApplyChanges();
    }
}
