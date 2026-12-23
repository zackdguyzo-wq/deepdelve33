using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace Deepdelve3.Windows;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new GameWindow());
    }
}

internal sealed class GameWindow : Form
{
    private readonly WebView2 view = new() { Dock = DockStyle.Fill };

    public GameWindow()
    {
        Text = "Deepdelve 3";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(1100, 720);
        MinimumSize = new Size(760, 520);
        Controls.Add(view);
        Shown += async (_, _) => await LoadGameAsync();
    }

    private async Task LoadGameAsync()
    {
        try
        {
            await view.EnsureCoreWebView2Async();
            view.CoreWebView2.Settings.AreDefaultContextMenusEnabled = false;
            view.CoreWebView2.Settings.AreDevToolsEnabled = false;
            view.CoreWebView2.Settings.IsStatusBarEnabled = false;
            string gamePath = Path.Combine(AppContext.BaseDirectory, "gioco.html");
            if (!File.Exists(gamePath))
                throw new FileNotFoundException("Non trovo gioco.html accanto all'applicazione.", gamePath);
            view.Source = new Uri(gamePath);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this,
                "Impossibile avviare Deepdelve 3.\n\n" + ex.Message +
                "\n\nVerifica che Microsoft Edge WebView2 Runtime sia installato.",
                "Deepdelve 3", MessageBoxButtons.OK, MessageBoxIcon.Error);
            Close();
        }
    }
}
