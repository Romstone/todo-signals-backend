using Microsoft.EntityFrameworkCore;
using TodoSignals_Backend.Data;
using TodoSignals_Backend.Models;

namespace TodoSignals_Backend.Repositories
{
    public class TodoListRepository(TodoSignalsContext context) : ITodoListRepository
    {
        public async Task<List<TodoListResponse>> GetTodoListsAsync(string userId)
        {
            var todoLists = await context.TodoLists
                .Where(tl => tl.UserId == userId)
                .Include(tl => tl.TodoTasks)
                .OrderBy(tl => tl.Id)
                .ToListAsync();

            return todoLists.Select(ToResponse).ToList();
        }

        public async Task<TodoListResponse> AddTodoListAsync(string userId, AddTodoListModel addTodoList)
        {
            var highestZIndex = await context.TodoLists
                .Where(tl => tl.UserId == userId)
                .MaxAsync(tl => (int?)tl.ZIndex) ?? 0;

            var todoList = new TodoListModel
            {
                Name = addTodoList.Name,
                UserId = userId,
                X = addTodoList.X ?? 0,
                Y = addTodoList.Y ?? 0,
                ZIndex = highestZIndex + 1
            };

            context.TodoLists.Add(todoList);
            await context.SaveChangesAsync();

            return ToResponse(todoList);
        }

        public async Task<TodoListResponse?> UpdateTodoListAsync(string userId, int id, UpdateTodoListModel update)
        {
            var todoList = await context.TodoLists
                .Include(tl => tl.TodoTasks)
                .FirstOrDefaultAsync(tl => tl.Id == id && tl.UserId == userId);
            if (todoList == null) return null;

            if (update.Name != null) todoList.Name = update.Name;
            if (update.BackgroundColor != null)
                todoList.BackgroundColor = ListAppearance.BackgroundColors
                    .First(color => color.Equals(update.BackgroundColor, StringComparison.OrdinalIgnoreCase));
            if (update.FontSize is int fontSize) todoList.FontSize = fontSize;
            if (update.X is int x) todoList.X = x;
            if (update.Y is int y) todoList.Y = y;
            if (update.ZIndex is int zIndex) todoList.ZIndex = zIndex;

            await context.SaveChangesAsync();
            return ToResponse(todoList);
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

            return ToResponse(todo);
        }

        public async Task<TodoTaskResponse?> UpdateTodoAsync(string userId, int id, UpdateTodoModel update)
        {
            var todo = await context.TodoTasks.FirstOrDefaultAsync(t => t.Id == id && t.TodoList.UserId == userId);
            if (todo == null) return null;

            if (update.Todo != null) todo.Todo = update.Todo;
            if (update.IsCompleted is bool isCompleted) todo.IsCompleted = isCompleted;

            await context.SaveChangesAsync();
            return ToResponse(todo);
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
            if (todo == null) return false;

            context.TodoTasks.Remove(todo);
            await context.SaveChangesAsync();
            return true;
        }

        private static TodoListResponse ToResponse(TodoListModel todoList) => new()
        {
            Id = todoList.Id,
            Name = todoList.Name,
            BackgroundColor = todoList.BackgroundColor,
            FontSize = todoList.FontSize,
            X = todoList.X,
            Y = todoList.Y,
            ZIndex = todoList.ZIndex,
            Todos = todoList.TodoTasks.OrderBy(t => t.Id).Select(ToResponse).ToList()
        };

        private static TodoTaskResponse ToResponse(TodoTaskModel todo) => new()
        {
            Id = todo.Id,
            Todo = todo.Todo,
            IsCompleted = todo.IsCompleted
        };
    }
}
