using Microsoft.EntityFrameworkCore;
using TodoSignals_Backend.Data;
using TodoSignals_Backend.Models;

namespace TodoSignals_Backend.Repositories
{
    public class TodoListRepository(TodoSignalsContext context) : ITodoListRepository
    {
        public async Task<List<TodoListResponse>> GetTodoListsAsync(string userId)
        {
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

        public async Task<TodoListResponse> AddTodoListAsync(string userId, AddTodoListModel addTodoList)
        {
            var todoList = new TodoListModel
            {
                Name = addTodoList.Name,
                UserId = userId
            };

            context.TodoLists.Add(todoList);
            await context.SaveChangesAsync();

            return new TodoListResponse
            {
                Id = todoList.Id,
                Name = todoList.Name,
                Todos = []
            };
        }

        public async Task<TodoTaskResponse?> AddTodoAsync(string userId, AddTodoTaskModel addTodoTask)
        {
            if (addTodoTask.TodoListId is not int todoListId) return null;

            var ownsList = await context.TodoLists.AnyAsync(tl => tl.Id == todoListId && tl.UserId == userId);
            if (!ownsList) return null;

            var todo = new TodoTaskModel
            {
                Todo = addTodoTask.Todo,
                IsCompleted = false,
                TodoListId = todoListId
            };

            context.TodoTasks.Add(todo);
            await context.SaveChangesAsync();

            return new TodoTaskResponse
            {
                Id = todo.Id,
                Todo = todo.Todo,
                IsCompleted = todo.IsCompleted
            };
        }

        public async Task<bool> UpdateTodoAsync(string userId, int id, AddTodoTaskModel addTodoTask)
        {
            var todo = await context.TodoTasks.FirstOrDefaultAsync(t => t.Id == id && t.TodoList.UserId == userId);
            if (todo == null) return false;

            todo.Todo = addTodoTask.Todo;
            todo.IsCompleted = addTodoTask.IsCompleted;
            await context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteTodoListAsync(string userId, int id)
        {
            var todoList = await context.TodoLists.Include(tl => tl.TodoTasks)
                .FirstOrDefaultAsync(tl => tl.Id == id && tl.UserId == userId);
            if (todoList == null) return false;

            context.TodoLists.Remove(todoList);
            await context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteTodoAsync(string userId, int id)
        {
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
