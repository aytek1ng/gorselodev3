using gorselodev3.Models;
using gorselodev3.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace gorselodev3.Views;

public partial class WeatherPage : ContentPage
{
    private readonly WeatherService _weatherService;
    public ObservableCollection<SehirHavaDurumu> Cities { get; set; } = new();
    public ICommand DeleteCommand { get; private set; }

    public WeatherPage(WeatherService weatherService)
    {
        InitializeComponent();
        _weatherService = weatherService;
        
        DeleteCommand = new Command<SehirHavaDurumu>(async (city) => await DeleteCity(city));
        
        this.BindingContext = this;
        CitiesList.ItemsSource = Cities;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadCities();
    }

    private async Task LoadCities()
    {
        Cities.Clear();
        var savedCities = await _weatherService.GetSavedCitiesAsync();
        foreach (var cityName in savedCities)
        {
            Cities.Add(new SehirHavaDurumu { Name = cityName });
        }
    }

    private async void OnAddCityClicked(object sender, EventArgs e)
    {
        // Kullanıcıdan şehir ismini popup ile al
        string cityName = await DisplayPromptAsync("Şehir Ekle", "Hava durumunu görmek istediğiniz şehri yazın:", "Ekle", "İptal", "Örn: Ankara");

        if (string.IsNullOrWhiteSpace(cityName)) return;

        cityName = cityName.Trim();

        // Check if already exists
        if (Cities.Any(c => c.Name.Equals(cityName, StringComparison.OrdinalIgnoreCase)))
        {
            await DisplayAlert("Bilgi", "Bu şehir zaten listenizde var.", "Tamam");
            return;
        }

        // Verify with API
        var id = await _weatherService.GetCityIdAsync(cityName);
        if (id.HasValue)
        {
            // Valid city
            await _weatherService.SaveCityAsync(cityName);
            Cities.Add(new SehirHavaDurumu { Name = cityName });
        }
        else
        {
            await DisplayAlert("Hata", "Şehir bulunamadı. Lütfen geçerli bir il veya ilçe ismi giriniz.", "Tamam");
        }
    }

    private async Task DeleteCity(SehirHavaDurumu city)
    {
        if (city == null) return;

        bool answer = await DisplayAlert("Sil", $"{city.Name} şehrini silmek istiyor musunuz?", "Evet", "Hayır");
        if (answer)
        {
            await _weatherService.RemoveCityAsync(city.Name);
            Cities.Remove(city);
        }
    }
}
