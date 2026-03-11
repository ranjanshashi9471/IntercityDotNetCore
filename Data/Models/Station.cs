using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TrainBooking.Api.Data.Models
{
    [Table("stations")]
    public class Station
    {
        [Key]
        [MaxLength(10)]
        public required string StationCode { get; set; } = null!;

        [MaxLength(30)]
        public required string StationName { get; set; }

        public int? NoOfPlatform { get; set; }

        [MaxLength(20)]
        public required string State { get; set; }

        // Navigation properties for routes
        public ICollection<TrainRoute>? RoutesStartingHere { get; set; }

        public ICollection<TrainRoute>? RoutesEndingHere { get; set; }
    }
}
