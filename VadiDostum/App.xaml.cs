namespace VadiDostum;

public partial class App : Application
{
    private const double PhoneWidth = 440;
    private const double PhoneHeight = 880;
    private const double TaskbarSpace = 80;

    public App()
    {
        InitializeComponent();
        ShowTheme();
    }

    /// <summary>The game is always light, until the player chooses the dark theme.</summary>
    public static bool IsDark
    {
        get => Preferences.Default.Get("dark", false);
        set
        {
            Preferences.Default.Set("dark", value);
            ShowTheme();
        }
    }

    private static void ShowTheme() => Current!.UserAppTheme = IsDark ? AppTheme.Dark : AppTheme.Light;

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var window = new Window(new AppShell()) { Title = "Vadi Dostum" };

        // On a computer the window looks like a phone, but never taller than the screen.
        if (DeviceInfo.Platform != DevicePlatform.Android)
        {
            var display = DeviceDisplay.MainDisplayInfo;
            double screenHeight = display.Density > 0 ? display.Height / display.Density : 0;

            window.Width = PhoneWidth;
            window.Height = screenHeight > TaskbarSpace
                ? Math.Min(PhoneHeight, screenHeight - TaskbarSpace)
                : PhoneHeight;
            window.MinimumWidth = 380;
            window.MinimumHeight = 620;
        }
        return window;
    }
}
