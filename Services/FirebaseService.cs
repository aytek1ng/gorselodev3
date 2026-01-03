using Firebase.Auth;
using Firebase.Database;
using Firebase.Database.Query;
using gorselodev3.Models;
using Newtonsoft.Json;
namespace gorselodev3.Services;

public class FirebaseService
{
    // TODO: Replace with your actual Firebase Web API Key and Realtime Database URL
    // Note: The URL must be the Realtime Database URL (starting with https://), not the Storage URL.
    private const string WebApiKey = "AIzaSyCi1bUJSb57FnVvxCchBcJHmnCq8rCh10Y";
    private const string BaseUrl = "https://gorselodev3-c812a-default-rtdb.firebaseio.com/";

    private readonly FirebaseAuthProvider _authProvider;
    private readonly FirebaseClient _firebaseClient;
    
    // Simple way to store token for this session
    public static string? AuthToken { get; private set; }
    public static string? UserId { get; private set; }

    public FirebaseService()
    {
        _authProvider = new FirebaseAuthProvider(new FirebaseConfig(WebApiKey));
        _firebaseClient = new FirebaseClient(BaseUrl, new FirebaseOptions
        {
            AuthTokenAsyncFactory = () => Task.FromResult(AuthToken)
        });
    }

    public async Task<string> LoginAsync(string email, string password)
    {
        var authLink = await _authProvider.SignInWithEmailAndPasswordAsync(email, password);
        AuthToken = authLink.FirebaseToken;
        UserId = authLink.User.LocalId;
        return AuthToken;
    }

    public async Task<string> RegisterAsync(string email, string password)
    {
        var authLink = await _authProvider.CreateUserWithEmailAndPasswordAsync(email, password);
        AuthToken = authLink.FirebaseToken;
        UserId = authLink.User.LocalId;
        return AuthToken;
    }

    public async Task<List<TodoItem>> GetTodosAsync()
    {
        if (string.IsNullOrEmpty(UserId)) return new List<TodoItem>();

        var todos = await _firebaseClient
            .Child("users")
            .Child(UserId)
            .Child("todos")
            .OnceAsync<TodoItem>();

        return todos.Select(x => new TodoItem
        {
            Id = x.Key,
            Title = x.Object.Title,
            Detail = x.Object.Detail,
            Date = x.Object.Date,
            Time = x.Object.Time,
            IsCompleted = x.Object.IsCompleted
        }).ToList();
    }

    public async Task AddTodoAsync(TodoItem todo)
    {
        if (string.IsNullOrEmpty(UserId)) return;

        await _firebaseClient
            .Child("users")
            .Child(UserId)
            .Child("todos")
            .PostAsync(todo);
    }

    public async Task UpdateTodoAsync(TodoItem todo)
    {
        if (string.IsNullOrEmpty(UserId)) return;

        await _firebaseClient
            .Child("users")
            .Child(UserId)
            .Child("todos")
            .Child(todo.Id)
            .PutAsync(todo);
    }

    public async Task DeleteTodoAsync(string todoId)
    {
        if (string.IsNullOrEmpty(UserId)) return;

        await _firebaseClient
            .Child("users")
            .Child(UserId)
            .Child("todos")
            .Child(todoId)
            .DeleteAsync();
    }
}