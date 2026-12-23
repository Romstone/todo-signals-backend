using System.ComponentModel.DataAnnotations;

namespace TodoSignals_Backend.Models
{
    public class AddTodoTaskModel
    {
        [Required]
        public int? TodoListId { get; set; }

        [Required(AllowEmptyStrings = false)]
        [StringLength(500)]
        public string Todo { get; set; } = string.Empty;
    }
}
