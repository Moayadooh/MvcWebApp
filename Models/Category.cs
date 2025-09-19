using System.ComponentModel.DataAnnotations;

namespace MvcWebApp.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        // Navigation Property
        public List<Product> Products { get; set; } = new();

        // Virtual for Lazy Loading
        // public virtual ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
