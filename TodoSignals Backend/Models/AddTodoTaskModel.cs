namespace TodoSignals_Backend.Models
{
    public class AddTodoTaskModel
    {
        public int? TodoListId { get; set; }
        public string Todo { get; set; } = string.Empty;
        public bool IsCompleted { get; set; } = false;
    }
}
