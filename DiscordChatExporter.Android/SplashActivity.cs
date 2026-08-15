using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;

namespace DiscordChatExporter.Android;

[Activity(
    Theme = "@style/MyTheme.Splash",
    MainLauncher = false,
    NoHistory = true,
    ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize | ConfigChanges.UiMode
)]
public class SplashActivity : Activity
{
    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);
        StartActivity(new Intent(this, typeof(MainActivity)));
        Finish();
    }
}
