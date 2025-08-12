using TodoWebApp.Models;

namespace TodoWebApp.Services;

public interface ITodoService
{
    Task<IReadOnlyList<TodoItem>?> GetAsync();
    Task<IReadOnlyList<TodoItem>?> GetAllAsync();
    Task<TodoItem?> GetItemByIdAsync(int id);
    Task<TodoItem?> CreateAsync(TodoItem todoItem);
    Task Update(TodoItem todoItem);
    Task Delete(int id);
}
