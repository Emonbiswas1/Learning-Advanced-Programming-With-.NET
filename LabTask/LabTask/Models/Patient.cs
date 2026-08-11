using System.ComponentModel.DataAnnotations;
namespace LabTask.Models
{
    public class Patient
    {
        [Required]
        [StringLength(60, ErrorMessage ="Max 60 Character")]
        public string FullName { get; set; }
        [Required]
        
        public string Email { get; set; }
        [Required]
        [StringLength(100, ErrorMessage = "Max 100 Character")]
        public string MedicineName { get; set; }
        [Required]
        [StringLength(50,MinimumLength =1, ErrorMessage = " 1 to 50")]
        public string Quantity { get; set; }

        [Required]
        [StringLength(60, ErrorMessage = "Max 60 Character")]
        public string DoctorName { get; set; }

    }
}
