using System.Drawing;
using System.Windows.Forms;

namespace PixelOffice;

/// <summary>Cobre os monitores secundários e avisa quando o usuário volta.</summary>
internal sealed class ScreenSaverExit : IMessageFilter, IDisposable
{
    private const int MouseTolerance = 10;
    private const int WmKeyDown = 0x0100;
    private const int WmSysKeyDown = 0x0104;
    private const int WmMouseButtonFirst = 0x0201;
    private const int WmMouseLast = 0x020E;

    private readonly Point _initialCursor = Cursor.Position;
    private readonly List<Form> _covers = [];
    private bool _inputReceived;

    public ScreenSaverExit()
    {
        Application.AddMessageFilter(this);
        foreach (var screen in Screen.AllScreens.Where(screen => !screen.Primary))
        {
            var cover = new Form
            {
                BackColor = Color.Black,
                FormBorderStyle = FormBorderStyle.None,
                StartPosition = FormStartPosition.Manual,
                Bounds = screen.Bounds,
                ShowInTaskbar = false,
                TopMost = true,
            };
            cover.Show();
            _covers.Add(cover);
        }

        Cursor.Hide();
    }

    public bool UserReturned
    {
        get
        {
            var cursor = Cursor.Position;
            return _inputReceived
                || Math.Abs(cursor.X - _initialCursor.X) > MouseTolerance
                || Math.Abs(cursor.Y - _initialCursor.Y) > MouseTolerance;
        }
    }

    public bool PreFilterMessage(ref Message message)
    {
        if (message.Msg is WmKeyDown or WmSysKeyDown or (>= WmMouseButtonFirst and <= WmMouseLast))
        {
            _inputReceived = true;
        }

        return false;
    }

    public void Dispose()
    {
        Application.RemoveMessageFilter(this);
        _covers.ForEach(cover => cover.Dispose());
        Cursor.Show();
    }
}
