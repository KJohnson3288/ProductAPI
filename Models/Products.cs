using System.ComponentModel.DataAnnotations.Schema;

namespace ProductAPI.Models
{
    public class Products
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }
        public string Promo {  get; set; }
    }
}
