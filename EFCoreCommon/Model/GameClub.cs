using System.ComponentModel.DataAnnotations;

namespace EFCoreCommon.Model
{
    public class GameClub : BaseEntity
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        [StringLength(500)]
        public string Description { get; set; }

        public ICollection<ClubEvent> Events { get; set; } = new List<ClubEvent>();
    }
}
