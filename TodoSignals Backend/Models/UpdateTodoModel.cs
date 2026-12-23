using System.ComponentModel.DataAnnotations;

namespace TodoSignals_Backend.Models
{
    public class UpdateTodoModel
    {
        [StringLength(500, MinimumLength = 1)]
        public string? Todo { get; set; }

        public bool? IsCompleted { get; set; }
    }
}
