using System.Text.Json;
using TodoWebApp.Models;

namespace TodoWebApp.Services;

public class TodoService : ITodoService
{
    private readonly HttpClient _httpClient;

    public TodoService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<IReadOnlyList<TodoItem>?> GetAsync()
    {
        //string content = await _httpClient.GetStringAsync(AppConstants.TodoApi);
        //IReadOnlyList<TodoItem>? todoItems = JsonSerializer.Deserialize<IReadOnlyList<TodoItem>>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        //return todoItems;

        return await _httpClient.GetFromJsonAsync<IReadOnlyList<TodoItem>>(AppConstants.TodoApi);
    }

    public async Task<IReadOnlyList<TodoItem>?> GetAllAsync() =>
        await _httpClient.GetFromJsonAsync<IReadOnlyList<TodoItem>>($"{AppConstants.TodoApi}/all");

    public async Task<TodoItem?> GetItemByIdAsync(int id) =>
         await _httpClient.GetFromJsonAsync<TodoItem>($"{AppConstants.TodoApi}/{id}");

    public async Task<TodoItem?> CreateAsync(TodoItem todoItem)
    {
        var response = await _httpClient.PostAsJsonAsync(AppConstants.TodoApi, todoItem);
        response.EnsureSuccessStatusCode();
        string content = await response.Content.ReadAsStringAsync();
        TodoItem? createdTodoItem = JsonSerializer.Deserialize<TodoItem>(content);
        return createdTodoItem;
    }

    public async Task Update(TodoItem? todoItem)
    {
        var response = await _httpClient.PutAsJsonAsync($"{AppConstants.TodoApi}/{todoItem!.Id}", todoItem);
        response.EnsureSuccessStatusCode();
    }

    public async Task Delete(int id)
    {
        var response = await _httpClient.DeleteAsync($"{AppConstants.TodoApi}/{id}");
        response.EnsureSuccessStatusCode();
    }
}