using System.ComponentModel.DataAnnotations;

namespace MVC_Basic_2.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required (ErrorMessage = "Please enter a product name.")]
        [StringLength(50)]
        public string Name { get; set; } = "";

        [Required (ErrorMessage = "Please enter a description.")]
        [StringLength(200)]
        public string Description { get; set; } = "";

        [Range(typeof(decimal), "1", "100000" ,ErrorMessage = "Price must be between 1 and 100000.")]
        public decimal Price { get; set; } 
    }
}

