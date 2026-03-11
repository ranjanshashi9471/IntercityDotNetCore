using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TrainBooking.Api.Data.Enums;

namespace TrainBooking.Api.Data.Models
{
    [Table("passengers")]
    public class Passenger
    {
        [Key]
        [MaxLength(16)]
        public string AadharNo { get; set; } = null!; // Primary key


        [Required, MaxLength(50)]
        public string Name { get; set; } = null!;

        [Required]
        public int Age { get; set; }

        [Required]
        public Gender Gender { get; set; }

        [Required]
        public PassengerType PassengerType { get; set; }

        [Required]
        public Guid? UserId { get; set; }               // Foreign key to User
        [ForeignKey(nameof(UserId))]
        public User? User { get; set; }

    }
}
