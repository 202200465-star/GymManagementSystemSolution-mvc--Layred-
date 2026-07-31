using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModels
{
    public class CategoryViewModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string CategoryName { get; set; } = string.Empty;
    }
}