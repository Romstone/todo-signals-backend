using Microsoft.EntityFrameworkCore;
using TodoSignals_Backend.Data;
using TodoSignals_Backend.Models;

namespace TodoSignals_Backend.Repositories
{
    public class TodoListRepository(TodoSignalsContext context, IUserRepository userRepository) : ITodoListRepository
    {
        public async Task<List<TodoListResponse>> GetTodoListsAsync(string email)
        {
            var userId = await userRepository.GetUserIdByEmail(email);
            List<TodoListModel> todoLists = await context.TodoLists.Where(tl => tl.UserId == userId).Include(tl => tl.TodoTasks).ToListAsync();
            List<TodoListResponse> res = new();
            foreach (var tl in todoLists)
            {
                res.Add(new()
                {
                    Id = tl.Id,
                    Name = tl.Name,
                    Todos = NormalizeTodoTasks(tl.TodoTasks),
                });
            }

            return res;
        }

        public async Task<bool> AddTodoListAsync(string email, AddTodoListModel addTodoList)
        {
            var userId = await userRepository.GetUserIdByEmail(email);
            var user = await context.Users.Include(u => u.TodoLists).FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null) return false;

            user!.TodoLists.Add(new TodoListModel
            {
                Name = addTodoList.Name,
                TodoTasks = []
            });

            await context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> AddTodoAsync(string email, AddTodoTaskModel addTodoTask)
        {
            var userId = await userRepository.GetUserIdByEmail(email);
            var todoList = await context.TodoLists.Include(tl => tl.TodoTasks)
                .FirstOrDefaultAsync(tl => tl.Id == addTodoTask.TodoListId && tl.UserId == userId);
            if (todoList == null) return false;

            todoList.TodoTasks.Add(new TodoTaskModel
            {
                Todo = addTodoTask.Todo,
                IsCompleted = false
            });

            await context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateTodoAsync(string email, int id, AddTodoTaskModel addTodoTask)
        {
            var userId = await userRepository.GetUserIdByEmail(email);
            var todo = await context.TodoTasks.FirstOrDefaultAsync(t => t.Id == id && t.TodoList.UserId == userId);
            if (todo == null) return false;

            todo.Todo = addTodoTask.Todo;
            todo.IsCompleted = addTodoTask.IsCompleted;
            await context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteTodoListAsync(string email, int id)
        {
            var userId = await userRepository.GetUserIdByEmail(email);
            var todoList = await context.TodoLists.Include(tl => tl.TodoTasks)
                .FirstOrDefaultAsync(tl => tl.Id == id && tl.UserId == userId);
            if (todoList == null) return false;

            context.TodoLists.Remove(todoList);
            await context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteTodoAsync(string email, int id)
        {
            var userId = await userRepository.GetUserIdByEmail(email);
            var todo = await context.TodoTasks.FirstOrDefaultAsync(t => t.Id == id && t.TodoList.UserId == userId);
            if ( todo == null) return false;

            context.TodoTasks.Remove(todo);
            await context.SaveChangesAsync();
            return true;
        }

        private static List<TodoTaskResponse> NormalizeTodoTasks(ICollection<TodoTaskModel> todos)
        {
            List<TodoTaskResponse> res = new();
            foreach(var todo in todos)
            {
                res.Add(new()
                {
                    Id = todo.Id,
                    Todo = todo.Todo,
                    IsCompleted = todo.IsCompleted
                });
            }

            return res;
        }
    }
}
