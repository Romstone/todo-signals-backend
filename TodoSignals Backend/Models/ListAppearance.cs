namespace TodoSignals_Backend.Models
{
    public static class ListAppearance
    {
        public const string DefaultBackgroundColor = "#FFFDF5";
        public const int DefaultFontSize = 14;

        public static readonly IReadOnlyList<string> BackgroundColors =
        [
            "#FFFDF5",
            "#FFF4C2",
            "#FFE5CC",
            "#FDE2E4",
            "#E8DFF5",
            "#D6EAF8",
            "#E2F0CB",
            "#ECECEC",
        ];

        public static readonly IReadOnlyList<int> FontSizes = [10, 11, 12, 14, 16, 18, 20, 24];
    }
}
