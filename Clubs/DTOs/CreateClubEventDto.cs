using System.ComponentModel.DataAnnotations;

namespace Clubs.DTOs
{
    public class CreateClubEventDto
    {
        [Required(ErrorMessage = "Event title is required")]
        [StringLength(100, ErrorMessage = "Event title cannot be longer than 100 characters")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Event description is required")]
        [StringLength(500, ErrorMessage = "Event description cannot be longer than 500 characters")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Scheduled date and time is required")]
        public DateTime ScheduledAt { get; set; }
    }
}