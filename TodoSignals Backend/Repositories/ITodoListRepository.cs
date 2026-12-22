using TodoSignals_Backend.Models;

namespace TodoSignals_Backend.Repositories
{
    public interface ITodoListRepository
    {
        Task<List<TodoListResponse>> GetTodoListsAsync(string email);
        Task<bool> AddTodoAsync(AddTodoTaskModel todo);
        Task<bool> AddTodoListAsync(string email, AddTodoListModel todoList);
        Task<bool> UpdateTodoAsync(int id, AddTodoTaskModel addTodoTask);
        Task<bool> DeleteTodoListAsync(int id);
        Task<bool> DeleteTodoAsync(int id);
    }
}