namespace ProductStore.Application.DTOs
{
    public class ProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public double Price { get; set; }
        public string Description { get; set; } = string.Empty;

        // Example: We purposely EXCLUDE things like "CreatedDate" or "InternalCost" here.
    }
}