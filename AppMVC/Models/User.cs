using System.ComponentModel.DataAnnotations;

namespace AppMVC.Models
{
    public class User
    {
        public int Id { get; set; }
        [Required(ErrorMessage ="name is required")]
        [MinLength(3,ErrorMessage ="min length is 3")]
        [MaxLength(20, ErrorMessage = "max length is 20")]

        [Display(Name="Full Name")]
        public string Name { get; set; }
        [Required]
        [Display(Prompt ="Enter Your Email")]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }
        [Range(20,80)]
        [Required]
        public int Age { get; set; }
        [Range(10,100)]
        public decimal Score { get; set; }
    }
}
