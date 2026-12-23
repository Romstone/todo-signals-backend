using TodoSignals_Backend.Models;

namespace TodoSignals_Backend.Repositories
{
    public interface ITodoListRepository
    {
        Task<List<TodoListResponse>> GetTodoListsAsync(string userId);
        Task<TodoListResponse> AddTodoListAsync(string userId, AddTodoListModel todoList);
        Task<TodoListResponse?> UpdateTodoListAsync(string userId, int id, UpdateTodoListModel update);
        Task<TodoTaskResponse?> AddTodoAsync(string userId, AddTodoTaskModel todo);
        Task<TodoTaskResponse?> UpdateTodoAsync(string userId, int id, UpdateTodoModel update);
        Task<bool> DeleteTodoListAsync(string userId, int id);
        Task<bool> DeleteTodoAsync(string userId, int id);
    }
}
