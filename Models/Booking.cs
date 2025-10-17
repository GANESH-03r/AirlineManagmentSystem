using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AirliineManagementSystem.Models
{
    public class Booking
    {
        [Key]
        public int BookingId { get; set; }

        [Required]
        public DateTime BookingDate { get; set; }


        [Required]
        //[ForeignKey("Flight")]
        public int FlightId { get; set; }

        [ForeignKey("FlightId")]
        public Flight? Flight { get; set; }


        [Required]
        //[ForeignKey("Passenger")]
        public int PassengerId { get; set; }

        [ForeignKey("PassengerId")]
        public Passenger? Passenger { get; set; }


        public string SeatNumber { get; set; }

        [Column(TypeName ="decimal(18,2)")]
        public decimal TotalFare { get; set; }
    }
}
