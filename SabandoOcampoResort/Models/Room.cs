using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SabandoOcampoResort.Models
{
    public class Room
    {
        [Key]
        public int RoomID { get; set; }

        [Required, MaxLength(150)]
        [Display(Name = "Room / Cottage Name")]
        public string RoomName { get; set; } = string.Empty;

        [Required]
        public int Capacity { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Required, MaxLength(30)]
        public string Status { get; set; } = "Available"; 

        [MaxLength(500)]
        public string? Description { get; set; }

        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
