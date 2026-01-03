using gorselodev3.Services;
using gorselodev3.Models;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace gorselodev3.Views;

public partial class NewsPage : ContentPage
{
    private readonly NewsService _newsService;
    public ObservableCollection<NewsCategory> Categories { get; set; }

	public NewsPage(NewsService newsService)
	{
		InitializeComponent();
        _newsService = newsService;

        // Kategorileri oluştur
        Categories = new ObservableCollection<NewsCategory>
        {
            new NewsCategory { Title = "Manşet", Url = "https://www.trthaber.com/manset_articles.rss", IsSelected = true },
            new NewsCategory { Title = "Son Dakika", Url = "https://www.trthaber.com/sondakika_articles.rss" },
            new NewsCategory { Title = "Gündem", Url = "https://www.trthaber.com/gundem_articles.rss" },
            new NewsCategory { Title = "Ekonomi", Url = "https://www.trthaber.com/ekonomi_articles.rss" },
            new NewsCategory { Title = "Spor", Url = "https://www.trthaber.com/spor_articles.rss" },
            new NewsCategory { Title = "Bilim Teknoloji", Url = "https://www.trthaber.com/bilim_teknoloji_articles.rss" },
            new NewsCategory { Title = "Güncel", Url = "https://www.trthaber.com/guncel_articles.rss" }
        };

        // Listeye bağla
        CategoryList.ItemsSource = Categories;
        
        // İlk açılışta veriyi yükle
        LoadNews(Categories[0]);
	}

    private async void OnCategorySelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var selectedCategory = e.CurrentSelection.FirstOrDefault() as NewsCategory;
        if (selectedCategory == null) return;

        // Görsel seçim durumunu güncelle (Rengi değiştir)
        foreach (var cat in Categories)
        {
            cat.IsSelected = (cat == selectedCategory);
        }

        // Seçimi kaldır (böylece tekrar tıklanabilir hissi verir ama biz rengi IsSelected ile yönettik)
        CategoryList.SelectedItem = null;

        // Haberleri yükle
        await LoadNews(selectedCategory);
    }

    private async Task LoadNews(NewsCategory category)
    {
        LoadingIndicator.IsRunning = true;
        LoadingIndicator.IsVisible = true;
        NewsList.IsVisible = false;

        var news = await _newsService.GetNewsAsync(category.Url);
        NewsList.ItemsSource = news;

        LoadingIndicator.IsRunning = false;
        LoadingIndicator.IsVisible = false;
        NewsList.IsVisible = true;
    }

    private async void OnNewsSelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is NewsItem item)
        {
            NewsList.SelectedItem = null;
            await Navigation.PushAsync(new NewsDetailPage(item));
        }
    }
}

// Kategori Modeli (Seçili olma durumuna göre renk değiştirir)
public class NewsCategory : INotifyPropertyChanged
{
    public string Title { get; set; }
    public string Url { get; set; }

    private bool _isSelected;
    public bool IsSelected
    {
        get => _isSelected;
        set
        {
            if (_isSelected != value)
            {
                _isSelected = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(BgColor));
                OnPropertyChanged(nameof(TextColor));
                OnPropertyChanged(nameof(BorderColor));
            }
        }
    }

    // Seçiliyse Mor, değilse Beyaz
    public Color BgColor => IsSelected ? Color.FromArgb("#512BD4") : Colors.White; 
    
    // Seçiliyse Yazı Beyaz, değilse Koyu Gri
    public Color TextColor => IsSelected ? Colors.White : Color.FromArgb("#444");
    
    // Seçiliyse Çerçeve Mor, değilse Açık Gri
    public Color BorderColor => IsSelected ? Color.FromArgb("#512BD4") : Color.FromArgb("#E0E0E0");

    public event PropertyChangedEventHandler PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string name = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}