using AspNetPractice11.Attributes;
using System.ComponentModel.DataAnnotations;

namespace AspNetPractice11.Models
{
    public class Product
    {
        [Key]
        public Guid Id { get; init; } = Guid.NewGuid();

        [Required]
        [MaxLength(200, ErrorMessage = "Название должно быть не длиннее 200 символов")]
        public string Title { get; set; }

        [Required]
        [MinLength(50, ErrorMessage = "Описание должно содержать от 50-ти символов")]
        public string Description { get; set; }

        [Required]
        public decimal Price { get; set; } = decimal.Zero;

        [MinCurrentDateAttribute]
        public DateOnly ExpirationDate { get; set; }
    }
}
