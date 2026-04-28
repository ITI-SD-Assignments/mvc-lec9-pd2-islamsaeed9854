using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MVC_8_2.Models
{
    public class Product
    {
        [Key]
        public int ID { get; set; }

        [Required(ErrorMessage = "Product name is required.")]
        [MaxLength(150, ErrorMessage = "Product name cannot exceed 150 characters.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Product image is required.")]
        public string Image { get; set; }

        [Required(ErrorMessage = "Price is required.")]
        [Range(0.01, 100000, ErrorMessage = "Price must be greater than zero.")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Description is required.")]
        public string Description { get; set; }

        [ForeignKey("Customer")]
        public int CustID { get; set; }

        public Customer? Customer { get; set; }
    }
}
