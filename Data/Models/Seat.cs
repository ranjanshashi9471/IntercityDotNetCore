using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TrainBooking.Api.Data.Enums;

namespace TrainBooking.Api.Data.Models
{
    [Table("seats")]
    public class Seat
    {
        [Key]
        public int SeatNo { get; set; }

        [MaxLength(10)]
        public SeatType Type { get; set; }
    }
}
