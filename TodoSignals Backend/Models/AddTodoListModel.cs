using System.ComponentModel.DataAnnotations;

namespace TodoSignals_Backend.Models
{
    public class AddTodoListModel
    {
        [Required(AllowEmptyStrings = false)]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Range(0, int.MaxValue)]
        public int? X { get; set; }

        [Range(0, int.MaxValue)]
        public int? Y { get; set; }
    }
}
