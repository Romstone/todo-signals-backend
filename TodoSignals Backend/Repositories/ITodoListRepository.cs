using TodoSignals_Backend.Models;

namespace TodoSignals_Backend.Repositories
{
    public interface ITodoListRepository
    {
        Task<List<TodoListResponse>> GetTodoListsAsync(string userId);
        Task<TodoTaskResponse?> AddTodoAsync(string userId, AddTodoTaskModel todo);
        Task<TodoListResponse> AddTodoListAsync(string userId, AddTodoListModel todoList);
        Task<bool> UpdateTodoAsync(string userId, int id, AddTodoTaskModel addTodoTask);
        Task<bool> DeleteTodoListAsync(string userId, int id);
        Task<bool> DeleteTodoAsync(string userId, int id);
    }
}
