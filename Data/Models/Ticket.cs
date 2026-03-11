using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TrainBooking.Api.Data.Enums;

namespace TrainBooking.Api.Data.Models
{
    [Table("tickets")]
    public class Ticket
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int TicketId { get; set; }

        public TicketStatus Status { get; set; }

        [Required]
        public DateTime DateOfJourney { get; set; }

        public double Fare { get; set; }

        public decimal? Discount { get; set; }

        public decimal? AgentCommission { get; set; }

        [Required]
        public DateTime BookingDate { get; set; }

        [Required]
        public decimal TotalAmount { get; set; }

        // -------------------- Foreign Keys --------------------

        [Required, MaxLength(10)]
        public string FromStationCode { get; set; } = null!;
        public Station FromStn { get; set; } = null!;

        [Required, MaxLength(10)]
        public string ToStationCode { get; set; } = null!;
        public Station ToStn { get; set; } = null!;

        [Required]
        public int TrainNo { get; set; }
        [ForeignKey(nameof(TrainNo))]
        public Train Train { get; set; } = null!;

        [Required]
        public string CoachNo { get; set; } = null!;
        [ForeignKey(nameof(CoachNo))]
        public Coach Coach { get; set; } = null!;

        [Required]
        public int SeatNo { get; set; }
        [ForeignKey(nameof(SeatNo))]
        public Seat Seat { get; set; } = null!;

        [Required]
        public string PassengerId { get; set; } = null!;
        [ForeignKey(nameof(PassengerId))]
        public Passenger Passenger { get; set; } = null!;

        [Required]
        public Guid UserId { get; set; }
        [ForeignKey(nameof(UserId))]
        public User User { get; set; } = null!;
    }
}
