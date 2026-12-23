namespace TodoSignals_Backend.Models
{
    public class TodoListResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string BackgroundColor { get; set; } = ListAppearance.DefaultBackgroundColor;
        public int FontSize { get; set; } = ListAppearance.DefaultFontSize;
        public int? X { get; set; }
        public int? Y { get; set; }
        public int ZIndex { get; set; }
        public List<TodoTaskResponse> Todos { get; set; } = [];
    }
}
