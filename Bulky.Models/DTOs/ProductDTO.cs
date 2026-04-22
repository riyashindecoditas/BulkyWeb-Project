namespace Bulky.Models.DTOs
{
    public class ProductDTO
    {
        public int Id { get; set; }

        public string Title { get; set; }
        public string ISBN { get; set; }
        public string Author { get; set; }

        public double ListPrice { get; set; }
        //public string Category { get; set; }
    }
}
