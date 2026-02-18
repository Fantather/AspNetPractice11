using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace AspNetPractice11.Models
{
    public class Person
    {
        [Key]
        public int Id { get; set; }
        [Display(Name = "Name")]
        [Required(ErrorMessage = "Name is required!")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Укажите имя длинной от 2-ух до 100 символов")]
        public string Name { get; set; }
        [Display(Name = "Age")]
        [Required(ErrorMessage = "Age is required to complete this form!")]
        [Range(minimum: 1, maximum: 110, ErrorMessage = "Please specify an age between 1 and 110.")]
        public int? Age { get; set; }
        [Display(Name = "Salary")]
        [Range(minimum: 1, maximum: int.MaxValue, ErrorMessage = "Specify the salary from 0 to 2.1 billion.")]
        [Required(ErrorMessage = "Salary is mandatory to fill in!")]
        public decimal? Salary { get; set; }

        [Required(ErrorMessage = "Enter your password")]
        public string Password { get; set; }
        [Required(ErrorMessage = "Passwords do not matchт")]
        [Compare("Password", ErrorMessage = "Passwords do not match")]
        public string PasswordConfirm { get; set; }

        [Required(ErrorMessage = "Please enter your email address")]
        [Remote(action: "IsEmailInUse", controller: "Home", ErrorMessage = "E-mail is already in use")]
        [EmailAddress(ErrorMessage = "Incorrect email address")]
        public string Email { get; set; }

        [RegularExpression(@"^((\+)?\b(8|38)?(0[\d]{2}))([\d-]{5,8})([\d]{2})", ErrorMessage = "Incorrect phone number")]
        [Required(ErrorMessage = "Please provide your phone number")]
        [Phone(ErrorMessage = "Incorrect phone number")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Please provide the website address.")]
        [Url(ErrorMessage = "Incorrect website address")]
        public string SiteUrl { get; set; }

        [RegularExpression(@"(http(s)?://)?([\w-]+\.)+[\w-]+(/[\w- ;,./?%&=]*)?")]
        [Required]
        public string? Homepage { get; set; }

        [RegularExpression(@"(1)|(3)|(7)|(8)|(34)|(42)")]
        public int AreaCode { get; set; }
    }
}
