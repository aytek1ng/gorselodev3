using gorselodev3.Models;
using gorselodev3.Services;

namespace gorselodev3.Views;

[QueryProperty(nameof(TodoItemToEdit), "TodoItem")]
public partial class TodoDetailPage : ContentPage
{
    private readonly FirebaseService _firebaseService;
    private TodoItem? _todoItem;

    public TodoItem? TodoItemToEdit
    {
        get => _todoItem;
        set
        {
            _todoItem = value;
            if (_todoItem != null)
            {
                LoadTodoItem(_todoItem);
            }
        }
    }

    public TodoDetailPage(FirebaseService firebaseService)
    {
        InitializeComponent();
        _firebaseService = firebaseService;
        
        // Default values for new item
        TaskDatePicker.Date = DateTime.Now;
        TaskTimePicker.Time = DateTime.Now.TimeOfDay;
    }

    private void LoadTodoItem(TodoItem item)
    {
        TitleEntry.Text = item.Title;
        DetailEditor.Text = item.Detail;
        TaskDatePicker.Date = item.Date;
        TaskTimePicker.Time = item.Time;
        Title = "Görevi Düzenle";
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TitleEntry.Text))
        {
            await DisplayAlert("Hata", "Lütfen bir başlık giriniz.", "Tamam");
            return;
        }

        var newItem = new TodoItem
        {
            Id = _todoItem?.Id, // Keep ID if editing
            Title = TitleEntry.Text,
            Detail = DetailEditor.Text,
            Date = TaskDatePicker.Date,
            Time = TaskTimePicker.Time,
            IsCompleted = _todoItem?.IsCompleted ?? false // Keep existing status or default to false
        };

        try
        {
            if (_todoItem == null)
            {
                // New Item
                await _firebaseService.AddTodoAsync(newItem);
            }
            else
            {
                // Update Item
                await _firebaseService.UpdateTodoAsync(newItem);
            }

            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Hata", $"Kaydedilirken bir hata oluştu: {ex.Message}", "Tamam");
        }
    }

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}