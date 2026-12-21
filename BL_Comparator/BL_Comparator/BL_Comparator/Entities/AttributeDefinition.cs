using BL_Comparator.Shared.Enums;

namespace BL_Comparator.Entities
{
    public class AttributeDefinition
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty; // e.g., "RAM", "Weight", "Battery Life"
        public string? Unit { get; set; } // e.g., "GB", "kg", "hours"
        public AttributeDataType DataType { get; set; } = AttributeDataType.Text;
        public bool IsFilterable { get; set; } = true; // Show in sidebar facet filters
        public bool? HigherIsBetter { get; set; } = true; // true = max wins, false = min wins, null = neutral
        public int DisplayOrder { get; set; } = 0;
        public bool IsDeleted { get; set; } = false;

        public int CategoryId { get; set; }
        public Category Category { get; set; } = default!;

        public ICollection<ProductAttributeValue> ProductValues { get; set; } = [];
    }
}
