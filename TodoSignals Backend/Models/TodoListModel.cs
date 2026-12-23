using System.ComponentModel.DataAnnotations;

namespace TodoSignals_Backend.Models
{
    public class TodoListModel
    {
        public int Id { get; set; }

        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(7)]
        public string BackgroundColor { get; set; } = ListAppearance.DefaultBackgroundColor;

        public int FontSize { get; set; } = ListAppearance.DefaultFontSize;

        public int? X { get; set; }
        public int? Y { get; set; }
        public int ZIndex { get; set; }

        public ICollection<TodoTaskModel> TodoTasks { get; set; } = [];
        public string UserId { get; set; } = string.Empty;
        public UserModel User { get; set; } = null!;
    }
}
