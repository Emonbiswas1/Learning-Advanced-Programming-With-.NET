
using System.ComponentModel.DataAnnotations;
namespace LabPreperation.Models
{
    public class Registration
    {
        [Required(ErrorMessage = "Please provide Name")]
        [StringLength(50, MinimumLength =5, ErrorMessage = "Name cant be more than 50")]
        public string Name { get; set;}

        [Required]
        [StringLength(15, MinimumLength = 5, ErrorMessage = "Please provide valid Username")]
        public string Uname { get; set;}

        [Required]
        [EmailAddress]
        public string Email { get; set;}

        [Required]
        [StringLength(20, MinimumLength = 4, ErrorMessage = "Password contains minimum 4 digit")]
        public string Password { get; set;}

        [Required]
        [StringLength(20, MinimumLength = 4, ErrorMessage = "Password doesn't match")]
        public string ConfirmPassword { get; set;}

        [Required(ErrorMessage = "Please provide your gender")]
        public string Gender { get; set;}

        [Required(ErrorMessage = "Please provide your profession")]
        public string Profession { get; set;}

        [Required(ErrorMessage = "Please provide your Hobbies")]
        public string[] Hobbies { get; set;}

        [Required(ErrorMessage = "Please provide your roll number")]
        public string Roll { get; set;}

    }
}
