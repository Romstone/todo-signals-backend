 using System.ComponentModel.DataAnnotations;

namespace TodoSignals_Backend.Models
{
    public class UpdateTodoListModel : IValidatableObject
    {
        [StringLength(100, MinimumLength = 1)]
        public string? Name { get; set; }

        public string? BackgroundColor { get; set; }

        public int? FontSize { get; set; }

        [Range(0, int.MaxValue)]
        public int? X { get; set; }

        [Range(0, int.MaxValue)]
        public int? Y { get; set; }

        [Range(0, int.MaxValue)]
        public int? ZIndex { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (BackgroundColor != null && !ListAppearance.BackgroundColors.Contains(BackgroundColor, StringComparer.OrdinalIgnoreCase))
                yield return new ValidationResult(
                    $"Background color must be one of: {string.Join(", ", ListAppearance.BackgroundColors)}.",
                    [nameof(BackgroundColor)]);

            if (FontSize is int fontSize && !ListAppearance.FontSizes.Contains(fontSize))
                yield return new ValidationResult(
                    $"Font size must be one of: {string.Join(", ", ListAppearance.FontSizes)}.",
                    [nameof(FontSize)]);
        }
    }
}
