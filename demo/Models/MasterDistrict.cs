using System.ComponentModel.DataAnnotations;

namespace TestForm.Models
{
    public class MasterDistrict
    {
        [Key]
        public int DistrictId { get; set; }

        [Required]
        [MaxLength(100)]
        public string DistrictName { get; set; }

        public int StateId { get; set; }

        public bool IsActive { get; set; } = true;

        public MasterState State { get; set; }
    }
}
