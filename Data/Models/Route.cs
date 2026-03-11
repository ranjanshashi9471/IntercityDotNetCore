using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TrainBooking.Api.Data.Models
{
    [Table("trainroutes")]
    public class TrainRoute
    {
        [Key]
        [MaxLength(10)]
        public string RouteNo { get; set; } = null!;

        [MaxLength(30)]
        public string? RouteName { get; set; }

        [MaxLength(10)]
        public required string StartStationCode { get; set; }
        public required Station StartStation { get; set; }

        [MaxLength(10)]
        public required string EndStationCode { get; set; }
        public required Station EndStation { get; set; }

        [Required]
        public int TotalDistKm { get; set; }

        public ICollection<Train>? Trains { get; set; }
    }

}
