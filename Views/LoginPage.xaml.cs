using gorselodev3.Services;

namespace gorselodev3.Views;

public partial class LoginPage : ContentPage
{
    private readonly FirebaseService _firebaseService;
    private readonly IServiceProvider _serviceProvider;

	public LoginPage(FirebaseService firebaseService, IServiceProvider serviceProvider)
	{
		InitializeComponent();
        _firebaseService = firebaseService;
        _serviceProvider = serviceProvider;
	}

	private async void OnLoginClicked(object sender, EventArgs e)
	{
        if (string.IsNullOrWhiteSpace(EmailEntry.Text) || string.IsNullOrWhiteSpace(PasswordEntry.Text))
        {
            await DisplayAlert("Hata", "Lütfen email ve şifre giriniz.", "Tamam");
            return;
        }

        LoadingIndicator.IsRunning = true;
        try 
        {
            await _firebaseService.LoginAsync(EmailEntry.Text, PasswordEntry.Text);
            // Switch to AppShell (Main App)
            Application.Current.MainPage = new AppShell();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Hata", $"Giriş başarısız: {ex.Message}", "Tamam");
        }
        finally
        {
            LoadingIndicator.IsRunning = false;
        }
	}

    private async void OnRegisterClicked(object sender, EventArgs e)
	{
        var registerPage = _serviceProvider.GetRequiredService<RegisterPage>();
        await Navigation.PushAsync(registerPage);
	}
}