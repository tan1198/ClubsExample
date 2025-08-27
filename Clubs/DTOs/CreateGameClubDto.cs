using System.ComponentModel.DataAnnotations;

namespace Clubs.DTOs
{
    public class CreateGameClubDto
    {
        [Required(ErrorMessage = "Club name is required")]
        [StringLength(100, ErrorMessage = "Club name cannot be longer than 100 characters")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Club description is required")]
        [StringLength(500, ErrorMessage = "Club description cannot be longer than 500 characters")]
        public string Description { get; set; }
    }
}