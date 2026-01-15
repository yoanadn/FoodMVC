using System.ComponentModel.DataAnnotations;

namespace BusinessLayer
{
    public class Food
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [Range(0.1, 100000)]
        public double Quantity { get; set; }

        [Range(0.01, 100000)]
        public decimal Price { get; set; }

        [Required]
        [MaxLength(50)]
        public string User { get; set; }
    }
}
