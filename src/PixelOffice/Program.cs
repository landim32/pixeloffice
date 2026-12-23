using System.Diagnostics;
using System.Windows.Forms;
using PixelOffice.Core.Monitoring;

namespace PixelOffice;

internal static class Program
{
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
            switch (mode)
            {
                case LaunchMode.ScreenSaver:
                case LaunchMode.Window:
                    Run(mode == LaunchMode.ScreenSaver, LaunchArguments.IsTopMost(args));
                    break;
                case LaunchMode.Settings:
                    OfferWindow();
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
            MessageBox.Show(
                $"O PixelOffice encontrou um erro e será encerrado ({exception.GetType().Name}).",
                "PixelOffice", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return 1;
        }
    }

    private static void Run(bool screenSaver, bool topMost)
    {
        using var monitor = new AgentMonitor(
            AgentMonitor.DefaultClaudeDirectory, SessionSource.ReadAsync, TimeProvider.System);
        using var game = new OfficeGame(monitor, screenSaver, topMost);
        monitor.Start();
        game.Run();
    }

    private static void OfferWindow()
    {
        var answer = MessageBox.Show(
            "O PixelOffice não tem opções para configurar.\n\nDeseja abrir o escritório em uma janela?",
            "PixelOffice", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
        if (answer == DialogResult.Yes)
        {
            // Processo próprio, para liberar a tela de configuração do Windows.
            Process.Start(new ProcessStartInfo(Environment.ProcessPath!, ["/w"]))?.Dispose();
        }
    }
}
