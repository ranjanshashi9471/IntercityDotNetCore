using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TrainBooking.Api.Data.Models
{
    [Table("trainschedules")]
    public class TrainSchedule
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int TrainScheduleId { get; set; }

        public int StopNo { get; set; }

        public DateTime? AAT { get; set; } // Arrival

        public DateTime? ADT { get; set; } // Departure

        public int TrainNo { get; set; }

        [ForeignKey(nameof(TrainNo))]
        public virtual Train Train { get; set; } = null!;

        [MaxLength(10)]
        public string StationCode { get; set; } = null!;
        [ForeignKey(nameof(StationCode))]
        public virtual Station Station { get; set; } = null!;
    }
}
