using System.ComponentModel.DataAnnotations;

namespace AirliineManagementSystem.Models
{
    public class Passenger
    {
        [Key]
        public int PassengerId { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        public string Phone { get; set; }

        public string PassportNumber { get; set; }
    }

}

