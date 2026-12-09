using System.ComponentModel.DataAnnotations;

namespace MedCareCore.Models
{
    public class Patient
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Patient name is required")]
        [StringLength(100, ErrorMessage = "{0} must be at most {1} characters.")]
        [Display(Name = "Full Name")]
        public string Name { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        [DataType(DataType.Date)]
        [Display(Name = "Date of Birth")]
        public DateTime DateOfBirth { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        [StringLength(10, ErrorMessage = "{0} must be at most {1} characters.")]
        [Display(Name = "Gender")]
        public string Gender { get; set; }

        [Required(ErrorMessage = "The {0} field is required.")]
        [Phone(ErrorMessage = "Please enter a valid phone number.")]
        [Display(Name = "Phone")]
        public string Phone { get; set; }

        [StringLength(250, ErrorMessage = "{0} must be at most {1} characters.")]
        [Display(Name = "Address")]
        public string? Address { get; set; }

        // سجل طبي مصغر عام (مثل الحساسية أو فصيلة الدم)
        [Display(Name = "Medical History Notes")]
        public string? MedicalHistoryNotes { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        [Required(ErrorMessage = "The {0} field is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        [Display(Name = "Email Address")]
        public string Email { get; set; } = string.Empty;
    }
}