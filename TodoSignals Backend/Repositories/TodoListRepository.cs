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

        public async Task<bool> AddTodoListAsync(string userId, AddTodoListModel addTodoList)
        {
            context.TodoLists.Add(new TodoListModel
            {
                Name = addTodoList.Name,
                UserId = userId
            });

            await context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> AddTodoAsync(string userId, AddTodoTaskModel addTodoTask)
        {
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
