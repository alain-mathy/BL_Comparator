namespace BL_Comparator.Entities
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? IconSvg { get; set; } // Inline SVG markup or SVG asset path
        public bool IsDeleted { get; set; } = false;

        public ICollection<Product> Products { get; set; } = [];
        public ICollection<AttributeDefinition> AttributeDefinitions { get; set; } = [];
    }
}
