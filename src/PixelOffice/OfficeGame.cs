using System.Windows.Forms;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelOffice.Core.Office;
using PixelOffice.Localization;
using PixelOffice.Settings;

namespace PixelOffice;

internal sealed class OfficeGame : Game
{
    private const int FramesPerSecond = 12;

    private static readonly string Title = $"PixelOffice - v{System.Windows.Forms.Application.ProductVersion}";

    private readonly GraphicsDeviceManager _graphics;
    private readonly OfficeSource _source;
    private readonly Func<bool> _quickEntry;
    private readonly bool _screenSaver;
    private readonly bool _topMost;
    private readonly TimeProvider _timeProvider;
    private ScreenSaverExit? _exit;
    private MainMenu? _menu;
    private SpriteBatch? _batch;
    private Scene? _scene;
    private AgentSimulation? _simulation;

    public OfficeGame(
        OfficeSource source, Func<bool> quickEntry, bool screenSaver, bool topMost, TimeProvider timeProvider)
    {
        _source = source;
        _quickEntry = quickEntry;
        _screenSaver = screenSaver;
        _topMost = topMost;
        _timeProvider = timeProvider;
        _graphics = new GraphicsDeviceManager(this) { HardwareModeSwitch = false };
        TargetElapsedTime = TimeSpan.FromSeconds(1.0 / FramesPerSecond);
        InactiveSleepTime = TimeSpan.Zero;
        IsMouseVisible = !screenSaver;
        Window.Title = Title;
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
            _menu = new MainMenu(
                form, openSettings: () => SettingsWindow.OpenFromOffice(_topMost), _source, exit: Exit);
            Resize((int)(Scene.InitialWidth * scale), (int)(Scene.InitialHeight * scale));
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
        _scene = new Scene(GraphicsDevice, _batch, _timeProvider);
    }

    protected override void Update(GameTime gameTime)
    {
        if (_exit is { UserReturned: true })
        {
            Exit();
        }

        _menu?.Update();
        if (_simulation != _source.Simulation)
        {
            _simulation = _source.Simulation;
            _scene!.Clear(animateNext: _simulation is not null);
        }

        _simulation?.Update();
        var title = _simulation is null ? Title : Texts.TestModeTitle(Title);
        if (Window.Title != title)
        {
            Window.Title = title;
        }

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        // A cena ocupa a área abaixo do menu, quando ele está à vista.
        var screen = GraphicsDevice.PresentationParameters;
        var top = _menu?.Height ?? 0;
        GraphicsDevice.Viewport = new Viewport(0, top, screen.BackBufferWidth, Math.Max(1, screen.BackBufferHeight - top));
        _scene!.Draw(_source.Snapshot, _quickEntry(), gameTime.TotalGameTime.TotalSeconds);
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
