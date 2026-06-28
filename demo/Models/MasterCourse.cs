using System.ComponentModel.DataAnnotations;

namespace TestForm.Models
{
    public class MasterCourse
    {
        [Key]
        public int CourseId { get; set; }

        [Required]
        [MaxLength(100)]
        public string CourseName { get; set; } = string.Empty;

        public int DisplayOrder { get; set; }

        public bool IsActive { get; set; } = true;

        // One Course -> Many Branches
        public ICollection<MasterBranch> Branches { get; set; } = new List<MasterBranch>();
    }
}
