namespace TodoSignals_Backend.Models
{
    public class TodoTaskResponse
    {
        public int Id { get; set; }
        public string Todo { get; set; } = string.Empty;
        public bool IsCompleted { get; set; } = false;
    }
}
