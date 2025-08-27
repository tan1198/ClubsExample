using System.ComponentModel.DataAnnotations;

namespace EFCoreCommon.Model
{
    public class ClubEvent : BaseEntity
    {
        public GameClub Club { get; set; }

        [Required]
        public int ClubId { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; }

        [Required]
        [StringLength(500)]
        public string Description { get; set; }

        [Required]
        public DateTime ScheduledAt { get; set; }
    }
}
