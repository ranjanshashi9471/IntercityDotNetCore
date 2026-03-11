using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TrainBooking.Api.Data.Enums;

namespace TrainBooking.Api.Data.Models
{
    [Table("trains")]
    public class Train
    {
        [Key]
        public int TrainNo { get; set; }

        [MaxLength(30)]
        public required string TrainName { get; set; }

        [Required, MaxLength(10)]
        public string RouteNo { get; set; } = null!;
        [ForeignKey(nameof(RouteNo))]
        public virtual TrainRoute Route { get; set; } = null!;

        [Required]
        public TimeSpan JourneyTime { get; set; }

        [Required]
        public TrainType Type { get; set; }

    }
}
