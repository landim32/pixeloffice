using System.Windows.Forms;
using PixelOffice.Art.Scenarios;
using PixelOffice.Core.Monitoring;
using PixelOffice.Core.Office;
using PixelOffice.Core.Storage;
using PixelOffice.Localization;
using PixelOffice.Settings;

namespace PixelOffice;

internal static class Program
{
    private static readonly TimeSpan ChoicesInterval = TimeSpan.FromSeconds(1);

    private static volatile AgentTools s_enabledTools = AgentTools.All;
    private static volatile bool s_quickEntry = true;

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
            ApplyChoices(preferences);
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

    private static void ApplyChoices(Preferences preferences)
    {
        if (preferences.TryReadChange(out var choices))
        {
            Texts.Use(choices.Language);
            Scenario.Use(choices.Scenario);
            s_enabledTools = AgentTools.All & ~choices.DisabledTools;
            s_quickEntry = choices.QuickEntry;
        }
    }

    private static void Run(Preferences preferences, bool screenSaver, bool topMost)
    {
        // As configurações podem estar abertas em outro processo.
        using var choicesCheck = new System.Threading.Timer(_ => ApplyChoices(preferences));
        choicesCheck.Change(ChoicesInterval, ChoicesInterval);

        var history = new AgentHistory(DataFolder.Default, TimeProvider.System);
        using var source = new OfficeSource(() => new AgentMonitor(
            new ClaudeSource(ClaudeSource.DefaultDirectory, SessionSource.ReadAsync, TimeProvider.System),
            new QwenSource(QwenSource.DefaultDirectory, TimeProvider.System),
            new CopilotSource(CopilotSource.DefaultDirectory, TimeProvider.System),
            () => s_enabledTools,
            history,
            TimeProvider.System));
        using var game = new OfficeGame(source, () => s_quickEntry, screenSaver, topMost, TimeProvider.System);
        game.Run();
    }
}
