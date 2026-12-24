using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace PixelOffice.Settings;

/// <summary>Abre a tela de configurações e garante que só haja uma, mesmo entre processos.</summary>
internal static class SettingsWindow
{
    private const string ShowRequest = @"Local\PixelOffice.Settings";
    private const int AnyProcess = -1;

    /// <summary>
    /// Abre a tela a partir da janela do escritório, em uma thread própria, para a cena continuar.
    /// </summary>
    public static void OpenFromOffice(bool topMost)
    {
        var thread = new Thread(() => Show(owner: 0, offerOffice: false, topMost)) { IsBackground = true };
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
    }

    /// <summary>Abre a tela e espera o usuário fechá-la. Se já houver uma aberta, a traz para a frente.</summary>
    /// <param name="owner">Janela do Windows que pediu a tela, ou zero.</param>
    public static void Show(nint owner, bool offerOffice, bool topMost)
    {
        using var request = new EventWaitHandle(false, EventResetMode.AutoReset, ShowRequest, out var isFirst);
        if (!isFirst)
        {
            AllowSetForegroundWindow(AnyProcess);
            request.Set();
            return;
        }

        using var form = new SettingsForm(offerOffice) { TopMost = topMost };
        _ = form.Handle;
        var registration = ThreadPool.RegisterWaitForSingleObject(
            request, (_, _) => BringToFront(form), null, Timeout.Infinite, executeOnlyOnce: false);
        try
        {
            if (IsWindow(owner))
            {
                form.ShowDialog(new Owner(owner));
            }
            else
            {
                form.StartPosition = FormStartPosition.CenterScreen;
                Application.Run(form);
            }
        }
        finally
        {
            registration.Unregister(null);
        }
    }

    private static void BringToFront(Form form)
    {
        try
        {
            form.BeginInvoke(() =>
            {
                form.WindowState = FormWindowState.Normal;
                form.Activate();
            });
        }
        catch (InvalidOperationException)
        {
            // A tela acabou de ser fechada.
        }
    }

    [DllImport("user32.dll")]
    private static extern bool IsWindow(nint window);

    [DllImport("user32.dll")]
    private static extern bool AllowSetForegroundWindow(int processId);

    private sealed record Owner(nint Handle) : IWin32Window;
}
