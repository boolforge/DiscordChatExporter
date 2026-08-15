using Android.App;
using Android.Content.PM;
using Avalonia;
using Avalonia.Android;

namespace DiscordChatExporter.Android;

[Activity(
    Label = "DiscordChatExporter",
    Theme = "@style/MyTheme.NoTitle",
    MainLauncher = true,
    ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize | ConfigChanges.UiMode
)]
public class MainActivity : AvaloniaMainActivity<Gui.App>
{
    protected override AppBuilder CustomizeAppBuilder(AppBuilder builder)
    {
        return base.CustomizeAppBuilder(builder)
            .WithInterFont();
    }
}
