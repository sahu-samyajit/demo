using System.ComponentModel.DataAnnotations;

namespace TestForm.Models
{
    public class MasterBranch
    {
        [Key]
        public int BranchId { get; set; }

        [Required]
        [MaxLength(100)]
        public string BranchName { get; set; } = string.Empty;

        public int CourseId { get; set; }

        public int DisplayOrder { get; set; }

        public bool IsActive { get; set; } = true;

        // Many Branches -> One Course
        public MasterCourse Course { get; set; }
    }
}
