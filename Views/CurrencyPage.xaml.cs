using gorselodev3.Services;

namespace gorselodev3.Views;

public partial class CurrencyPage : ContentPage
{
    private readonly CurrencyService _currencyService;

	public CurrencyPage(CurrencyService currencyService)
	{
		InitializeComponent();
        _currencyService = currencyService;
	}

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadRates();
    }

    private async Task LoadRates()
    {
        LoadingIndicator.IsRunning = true;
        LoadingIndicator.IsVisible = true;
        CurrencyList.IsVisible = false;

        try
        {
            var rates = await _currencyService.GetRatesAsync();
            CurrencyList.ItemsSource = rates;
            CurrencyList.IsVisible = true;
        }
        catch (Exception ex)
        {
             await DisplayAlert("Hata", $"Kurlar alınamadı: {ex.Message}", "Tamam");
        }
        finally
        {
            LoadingIndicator.IsRunning = false;
            LoadingIndicator.IsVisible = false;
        }
    }

    private async void OnRefreshClicked(object sender, EventArgs e)
    {
        await LoadRates();
    }
}