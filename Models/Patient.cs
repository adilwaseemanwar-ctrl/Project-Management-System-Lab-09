using System.ComponentModel.DataAnnotations;

namespace Hospital_Management_System.Models
{
    public class Patient
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        [Display(Name = "Patient Name")]
        public string PatientName { get; set; } = string.Empty;

        [Required, Range(0, 120)]
        [Display(Name = "Age")]
        public int Age { get; set; }

        [Required, StringLength(20)]
        public string Gender { get; set; } = "Male";

        [Required, StringLength(100)]
        [Display(Name = "Doctor Name")]
        public string DoctorName { get; set; } = string.Empty;

        [Required, DataType(DataType.Date)]
        [Display(Name = "Visit Date")]
        public DateTime VisitDate { get; set; } = DateTime.Today;

        [Required, StringLength(30)]
        public string Status { get; set; } = "Under Treatment";
    }
}