using System.ComponentModel.DataAnnotations;

namespace TestForm.Models
{
    public class MasterState
    {
        [Key]
        public int StateId { get; set; }

        [Required]
        [MaxLength(100)]
        public string StateName { get; set; }

        public bool IsActive { get; set; } = true;

        public ICollection<MasterDistrict> Districts { get; set; }
    }
}
