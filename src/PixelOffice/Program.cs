using System.Windows.Forms;
using PixelOffice.Core.Monitoring;
using PixelOffice.Core.Storage;
using PixelOffice.Localization;
using PixelOffice.Settings;

namespace PixelOffice;

internal static class Program
{
    private static readonly TimeSpan LanguageInterval = TimeSpan.FromSeconds(1);

    [STAThread]
    private static int Main(string[] args)
    {
        // Um erro não tratado encerra o programa em vez de abrir um diálogo sobre a tela cheia.
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
        Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);
        Application.EnableVisualStyles();

        var mode = LaunchArguments.Parse(args);
        try
        {
            var preferences = new Preferences(DataFolder.Default);
            preferences.TryReadLanguageChange(out var language);
            Texts.Use(language);
            switch (mode)
            {
                case LaunchMode.ScreenSaver:
                case LaunchMode.Window:
                    Run(preferences, mode == LaunchMode.ScreenSaver, LaunchArguments.IsTopMost(args));
                    break;
                case LaunchMode.Settings:
                    SettingsWindow.Show(LaunchArguments.OwnerWindow(args), offerOffice: true, topMost: false);
                    break;
            }

            return 0;
        }
        catch (Exception) when (mode == LaunchMode.ScreenSaver)
        {
            return 1;
        }
        catch (Exception exception)
        {
            // Só o tipo do erro: a mensagem poderia conter caminhos ou dados dos agentes.
            TaskDialog.ShowDialog(new TaskDialogPage
            {
                Caption = "PixelOffice",
                Icon = TaskDialogIcon.Error,
                Text = Texts.UnexpectedError(exception.GetType().Name),
                Buttons = { new TaskDialogButton(Texts.Close) },
                AllowCancel = true,
            });
            return 1;
        }
    }

    private static void Run(Preferences preferences, bool screenSaver, bool topMost)
    {
        // As configurações podem estar abertas em outro processo.
        using var languageCheck = new System.Threading.Timer(_ =>
        {
            if (preferences.TryReadLanguageChange(out var language))
            {
                Texts.Use(language);
            }
        });
        languageCheck.Change(LanguageInterval, LanguageInterval);

        var history = new AgentHistory(DataFolder.Default, TimeProvider.System);
        using var monitor = new AgentMonitor(
            AgentMonitor.DefaultClaudeDirectory, SessionSource.ReadAsync, history, TimeProvider.System);
        using var game = new OfficeGame(monitor, screenSaver, topMost);
        monitor.Start();
        game.Run();
    }
}
