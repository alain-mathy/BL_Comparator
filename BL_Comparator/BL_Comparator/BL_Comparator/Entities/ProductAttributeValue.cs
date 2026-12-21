namespace BL_Comparator.Entities
{
    public class ProductAttributeValue
    {
        public int Id { get; set; }
        public string Value { get; set; } = string.Empty; // Stored as string, parsed according to AttributeDataType

        public int ProductId { get; set; }
        public Product Product { get; set; } = default!;

        public int AttributeDefinitionId { get; set; }
        public AttributeDefinition AttributeDefinition { get; set; } = default!;
    }
}
