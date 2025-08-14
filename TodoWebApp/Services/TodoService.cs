using System.Text.Json;
using TodoWebApp.Models;

namespace TodoWebApp.Services;

public class TodoService(HttpClient httpClient) : ITodoService
{
    public async Task<IReadOnlyList<TodoItem>?> GetAsync()
    {
        //string content = await _httpClient.GetStringAsync(AppConstants.TodoApi);
        //IReadOnlyList<TodoItem>? todoItems = JsonSerializer.Deserialize<IReadOnlyList<TodoItem>>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        //return todoItems;

        return await httpClient.GetFromJsonAsync<IReadOnlyList<TodoItem>>(AppConstants.TodoApi);
    }

    public async Task<IReadOnlyList<TodoItem>?> GetAllAsync() =>
        await httpClient.GetFromJsonAsync<IReadOnlyList<TodoItem>>($"{AppConstants.TodoApi}/all");

    public async Task<TodoItem?> GetItemByIdAsync(int id) =>
         await httpClient.GetFromJsonAsync<TodoItem>($"{AppConstants.TodoApi}/{id}");

    public async Task<TodoItem?> CreateAsync(TodoItem todoItem)
    {
        var response = await httpClient.PostAsJsonAsync(AppConstants.TodoApi, todoItem);
        response.EnsureSuccessStatusCode();
        string content = await response.Content.ReadAsStringAsync();
        TodoItem? createdTodoItem = JsonSerializer.Deserialize<TodoItem>(content);
        return createdTodoItem;
    }

    public async Task Update(TodoItem? todoItem)
    {
        var response = await httpClient.PutAsJsonAsync($"{AppConstants.TodoApi}/{todoItem!.Id}", todoItem);
        response.EnsureSuccessStatusCode();
    }

    public async Task Delete(int id)
    {
        var response = await httpClient.DeleteAsync($"{AppConstants.TodoApi}/{id}");
        response.EnsureSuccessStatusCode();
    }
}