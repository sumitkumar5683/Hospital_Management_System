using System.ComponentModel.DataAnnotations;

namespace Hospital_Management_System.Models
{
    public class Department
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Department name is required")]
        [StringLength(100)]
        [Display(Name = "Department Name")]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [Display(Name = "Head of Department")]
        public string? HeadOfDepartment { get; set; }

        [Display(Name = "Contact Number")]
        [Phone]
        public string? ContactNumber { get; set; }

        [Display(Name = "Is Active")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "Created Date")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // Navigation properties
        public virtual ICollection<Doctor>? Doctors { get; set; }
    }
}
