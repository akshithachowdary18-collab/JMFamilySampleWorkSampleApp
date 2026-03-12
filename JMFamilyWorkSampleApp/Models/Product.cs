using System.ComponentModel.DataAnnotations;

namespace JMFamilyWorkSampleApp.Models
{
    public class Product
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Product name is required")]
        public string? ProductName { get; set; }

        [Required(ErrorMessage = "Price is required")]
        [Range(0.01, 1000000, ErrorMessage = "Price must be a valid decimal value")]
        public decimal ProductPrice { get; set; }
        public bool IsDeleted { get; set; }

    }
}
