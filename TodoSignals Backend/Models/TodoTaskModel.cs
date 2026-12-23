using System.ComponentModel.DataAnnotations;

namespace TodoSignals_Backend.Models
{
    public class TodoTaskModel
    {
        public int Id { get; set; }

        [MaxLength(500)]
        public string Todo { get; set; } = string.Empty;

        public bool IsCompleted { get; set; }
        public int TodoListId { get; set; }
        public TodoListModel TodoList { get; set; } = null!;
    }
}
