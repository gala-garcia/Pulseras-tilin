module Product
    namespace PulserasTilin.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public decimal Price { get; set; }
        public string ImageUrl { get; set; } = ""; // ~/images/ajolote.jpg
        public string Category { get; set; } = "";
    }
}
