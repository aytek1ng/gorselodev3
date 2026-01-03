using gorselodev3.Services;

namespace gorselodev3.Views;

public partial class RegisterPage : ContentPage
{
    private readonly FirebaseService _firebaseService;

	public RegisterPage(FirebaseService firebaseService)
	{
		InitializeComponent();
        _firebaseService = firebaseService;
	}

	private async void OnRegisterClicked(object sender, EventArgs e)
	{
        if (string.IsNullOrWhiteSpace(RegEmailEntry.Text) || string.IsNullOrWhiteSpace(RegPasswordEntry.Text))
        {
            await DisplayAlert("Hata", "Lütfen email ve şifre giriniz.", "Tamam");
            return;
        }

        try 
        {
            await _firebaseService.RegisterAsync(RegEmailEntry.Text, RegPasswordEntry.Text);
            await DisplayAlert("Başarılı", "Kayıt başarılı! Giriş yapabilirsiniz.", "Tamam");
            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Hata", $"Kayıt başarısız: {ex.Message}", "Tamam");
        }
	}

    private async void OnBackToLoginClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}