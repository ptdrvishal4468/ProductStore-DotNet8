namespace ProductStore.Domain
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty; // Initialized to avoid null warnings
        public double Price { get; set; }
        public string Description { get; set; } = string.Empty;
    }
}