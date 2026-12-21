namespace BL_Comparator.Entities
{
    public class SavedComparison
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty; // e.g., "Q4 Dev Team Laptops"
        public string? Notes { get; set; } // Optional B2B procurement notes
        public string ProductIdsCsv { get; set; } = string.Empty; // e.g., "1,4,7"
        public int TargetQuantity { get; set; } = 1; // Remembered B2B volume used during comparison
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        public int UserId { get; set; }
        public User User { get; set; } = default!;
    }
}
