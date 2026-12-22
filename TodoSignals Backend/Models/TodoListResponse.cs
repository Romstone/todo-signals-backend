namespace TodoSignals_Backend.Models
{
    public class TodoListResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<TodoTaskResponse> Todos { get; set; } = [];
    }
}
