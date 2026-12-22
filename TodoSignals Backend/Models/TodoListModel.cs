namespace TodoSignals_Backend.Models
{
    public class TodoListModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public ICollection<TodoTaskModel> TodoTasks { get; set; } = [];
        public string UserId { get; set; } = string.Empty;
        public UserModel User { get; set; } = null!;
    }
}
