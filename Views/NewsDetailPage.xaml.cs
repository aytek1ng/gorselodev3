using gorselodev3.Models;

namespace gorselodev3.Views;

public partial class NewsDetailPage : ContentPage
{
    private NewsItem _item;

	public NewsDetailPage(NewsItem item)
	{
		InitializeComponent();
        _item = item;
        BindingContext = item;

        TitleLabel.Text = item.Title;
        DescLabel.Text = item.Description;
        if (!string.IsNullOrEmpty(item.ImageUrl))
        {
            NewsImage.Source = item.ImageUrl;
            NewsImage.IsVisible = true;
        }
	}

    private async void OnShareClicked(object sender, EventArgs e)
    {
        await Share.Default.RequestAsync(new ShareTextRequest
        {
            Title = _item.Title,
            Uri = _item.Link,
            Text = _item.Title
        });
    }

    private async void OnOpenBrowserClicked(object sender, EventArgs e)
    {
        if (Uri.TryCreate(_item.Link, UriKind.Absolute, out var uri))
        {
            await Launcher.Default.OpenAsync(uri);
        }
    }
}