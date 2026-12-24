using System.Windows.Forms;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelOffice.Core.Monitoring;
using PixelOffice.Settings;

namespace PixelOffice;

internal sealed class OfficeGame : Game
{
    private const int FramesPerSecond = 12;

    private readonly GraphicsDeviceManager _graphics;
    private readonly AgentMonitor _monitor;
    private readonly bool _screenSaver;
    private readonly bool _topMost;
    private ScreenSaverExit? _exit;
    private MainMenu? _menu;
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
            _exit = new ScreenSaverExit();
            form.Activate();
        }
        else
        {
            var scale = form.DeviceDpi / 96f;
            Window.AllowUserResizing = true;
            _menu = new MainMenu(form, openSettings: () => SettingsWindow.OpenFromOffice(_topMost), exit: Exit);
            Resize((int)(Scene.InitialWidth * scale), (int)(Scene.InitialHeight * scale) + _menu.Height);
        }

        if (_screenSaver || _topMost)
        {
            // O Windows descarta o pedido feito antes de a janela aparecer.
            form.Shown += (_, _) => form.TopMost = true;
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

        _menu?.UpdateLanguage();
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        // A cena ocupa a área abaixo do menu.
        var screen = GraphicsDevice.PresentationParameters;
        var top = _menu?.Height ?? 0;
        GraphicsDevice.Viewport = new Viewport(0, top, screen.BackBufferWidth, Math.Max(1, screen.BackBufferHeight - top));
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
