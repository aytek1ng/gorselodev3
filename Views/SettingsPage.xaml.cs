namespace gorselodev3.Views;

public partial class SettingsPage : ContentPage
{
	    public SettingsPage()
		{
			InitializeComponent();
	        // Load current theme state
	        var savedTheme = Preferences.Get("AppTheme", "Light");
	        if (savedTheme == "Dark")
	        {
	            ThemeSwitch.IsToggled = true;
	        }
	        else
	        {
	            ThemeSwitch.IsToggled = false;
	        }
		}
	
	    private void OnThemeSwitchToggled(object sender, ToggledEventArgs e)
	    {
	        if (e.Value)
	        {
	            Application.Current.UserAppTheme = AppTheme.Dark;
	            Preferences.Set("AppTheme", "Dark");
	        }
	        else
	        {
	            Application.Current.UserAppTheme = AppTheme.Light;
	            Preferences.Set("AppTheme", "Light");
	        }
	    }}