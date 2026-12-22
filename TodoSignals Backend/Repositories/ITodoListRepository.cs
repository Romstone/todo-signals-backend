using TodoSignals_Backend.Models;

namespace TodoSignals_Backend.Repositories
{
    public interface ITodoListRepository
    {
        Task<List<TodoListResponse>> GetTodoListsAsync(string email);
        Task<bool> AddTodoAsync(string email, AddTodoTaskModel todo);
        Task<bool> AddTodoListAsync(string email, AddTodoListModel todoList);
        Task<bool> UpdateTodoAsync(string email, int id, AddTodoTaskModel addTodoTask);
        Task<bool> DeleteTodoListAsync(string email, int id);
        Task<bool> DeleteTodoAsync(string email, int id);
    }
}