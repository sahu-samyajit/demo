using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TestForm.Models
{
    public class StudentDetails
    {
        [Key]
        public int StudentId { get; set; }

        // Personal Details
        [Required]
        [MaxLength(50)]
        [Display(Name = "First Name")]
        public string FirstName { get; set; }

        [MaxLength(50)]
        [Display(Name = "Middle Name")]
        public string? MiddleName { get; set; }

        [Required]
        [MaxLength(50)]
        [Display(Name = "Last Name")]
        public string LastName { get; set; }

        [Required]
        public DateOnly DOB { get; set; }

        [Required]
        [MaxLength(10)]
        public string Mobile { get; set; }

        [Required]
        [MaxLength(100)]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Required]
        [MaxLength(30)]
        public string Category { get; set; }


        // Address
        [Required]
        [MaxLength(200)]
        public string Address { get; set; }

        public int StateId { get; set; }
        public MasterState State { get; set; }

        public int DistrictId { get; set; }
        public MasterDistrict District { get; set; }

        [MaxLength(6)]
        public string Pin { get; set; }


        // Academic
        public int CourseId { get; set; }
        public MasterCourse Course { get; set; }
        public int BranchId { get; set; }
        public MasterBranch Branch { get; set; }
        [Display(Name = "10th Marks (%)")]
        public decimal TenthMarks { get; set; }
        [Display(Name = "12th Marks (%)")]
        public decimal TwelfthMarks { get; set; }
        [Display(Name = "Graduation Marks (%)")]
        public decimal? GraduationMarks { get; set; }


        // Documents
        [MaxLength(200)]
        public string PassportPhoto { get; set; }
        [NotMapped]
        public IFormFile? PassportPhotorFile { get; set; }

        [MaxLength(200)]
        public string DocumentPath { get; set; }
        [NotMapped]
        public IFormFile? DocumentFile { get; set; }

        [MaxLength(200)]
        public string AadhaarPath { get; set; }
        [NotMapped]
        public IFormFile? AadhaarFile { get; set; }

        public bool IsActive { get; set; } = true;

        [NotMapped]
        [Display(Name = "Declaration")]
        //[Range(typeof(bool), "true", "true", ErrorMessage = "Please accept the declaration.")]
        public bool IsDeclarationAccepted { get; set; }

    }
}
