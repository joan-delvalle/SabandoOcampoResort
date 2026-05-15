using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace SabandoOcampoResort.ViewModels
{
    public class BookingViewModel
    {
        public int BookingID { get; set; }

        [Required(ErrorMessage = "Please select a customer")]
        [Display(Name = "Customer")]
        public int CustomerID { get; set; }

        [Required(ErrorMessage = "Please select a room")]
        [Display(Name = "Room / Cottage")]
        public int RoomID { get; set; }

        [Required]
        [Display(Name = "Check-In Date")]
        [DataType(DataType.Date)]
        public DateTime CheckInDate { get; set; } = DateTime.Today;

        [Required]
        [Display(Name = "Check-Out Date")]
        [DataType(DataType.Date)]
        public DateTime CheckOutDate { get; set; } = DateTime.Today.AddDays(1);

        [Display(Name = "Status")]
        public string Status { get; set; } = "Pending";

        [MaxLength(500)]
        public string? Notes { get; set; }

        public SelectList? Customers { get; set; }
        public SelectList? Rooms { get; set; }
    }

    public class AvailabilityViewModel
    {
        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Check-In Date")]
        public DateTime CheckInDate { get; set; } = DateTime.Today;

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Check-Out Date")]
        public DateTime CheckOutDate { get; set; } = DateTime.Today.AddDays(1);

        public List<SabandoOcampoResort.Models.Room> AvailableRooms { get; set; } = new();
        public bool Searched { get; set; } = false;
    }
}
