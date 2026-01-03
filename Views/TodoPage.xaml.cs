using gorselodev3.Models;
using gorselodev3.Services;

namespace gorselodev3.Views;

public partial class TodoPage : ContentPage
{
    private readonly FirebaseService _firebaseService;

    public TodoPage(FirebaseService firebaseService)
    {
        InitializeComponent();
        _firebaseService = firebaseService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadTodos();
    }

    private async Task LoadTodos()
    {
        try 
        {
            var todos = await _firebaseService.GetTodosAsync();
            // Sort by date and time
            TodoList.ItemsSource = todos.OrderBy(todo => todo.Date).ThenBy(todo => todo.Time).ToList();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Hata", $"Görevler yüklenirken hata oluştu: {ex.Message}", "Tamam");
        }
    }

    private async void OnRefreshClicked(object sender, EventArgs e)
    {
        await LoadTodos();
    }

    private async void OnAddClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(TodoDetailPage));
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        var item = button?.CommandParameter as TodoItem;

        if (item == null || item.Id == null) return;

        bool answer = await DisplayAlert("Silinsin mi?", $"'{item.Title}' görevi silinecek. Emin misiniz?", "Evet", "Hayır");
        if (answer)
        {
            await _firebaseService.DeleteTodoAsync(item.Id);
            await LoadTodos();
        }
    }

    private async void OnEditClicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        var item = button?.CommandParameter as TodoItem;

        if (item == null) return;

        var navigationParameter = new Dictionary<string, object>
        {
            { "TodoItem", item }
        };

        await Shell.Current.GoToAsync(nameof(TodoDetailPage), navigationParameter);
    }

    private async void OnCheckBoxCheckedChanged(object sender, CheckedChangedEventArgs e)
    {
        var checkBox = sender as CheckBox;
        var item = checkBox?.BindingContext as TodoItem;

        // CheckBox fires this event on binding/scrolling too. 
        // We need to be careful, but Firebase Update is relatively cheap.
        // Also ensure item state matches event value to avoid loops or wrong states.
        
        if (item != null && item.IsCompleted != e.Value)
        {
            item.IsCompleted = e.Value;
            
            try 
            {
                await _firebaseService.UpdateTodoAsync(item);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Status update failed: {ex.Message}");
            }
        }
    }
}