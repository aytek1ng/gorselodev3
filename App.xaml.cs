using gorselodev3.Views;

namespace gorselodev3;

public partial class App : Application
{
    private readonly LoginPage _loginPage;

    public App(LoginPage loginPage)
    {
        InitializeComponent();
        _loginPage = loginPage;

        var savedTheme = Preferences.Get("AppTheme", "Light");
        if (savedTheme == "Dark")
        {
            UserAppTheme = AppTheme.Dark;
        }
        else
        {
            UserAppTheme = AppTheme.Light;
        }
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        // Return a Window with LoginPage wrapped in NavigationPage
        return new Window(new NavigationPage(_loginPage));
    }
}