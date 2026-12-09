using System.ComponentModel.DataAnnotations;

namespace MedCareCore.Models
{
    public class Doctor
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Doctor name is required")]
        [StringLength(100, ErrorMessage = "{0} must be at most {1} characters.")]
        [Display(Name = "Full Name")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Specialization is required")]
        [StringLength(100, ErrorMessage = "{0} must be at most {1} characters.")]
        [Display(Name = "Specialization")]
        public string Specialization { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        [Display(Name = "Consultation Fee")]
        public decimal ConsultationFee { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        [Phone(ErrorMessage = "Please enter a valid phone number.")]
        [Display(Name = "Phone")]
        public string Phone { get; set; }

        public bool IsAvailable { get; set; } = true;
    }
}