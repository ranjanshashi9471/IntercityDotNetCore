using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TrainBooking.Api.Data.Models
{
    [Table("coaches")]
    public class Coach
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CoachId { get; set; }

        [MaxLength(10)]
        public string CoachNo { get; set; } = null!;

        [Required]
        public int ClassTypeId { get; set; }
        [ForeignKey(nameof(ClassTypeId))]
        public virtual ClassType ClassType { get; set; }

        public int TotalSeats { get; set; }

        public DateTime? DateFrom { get; set; }

        public DateTime? DateTo { get; set; }

        public bool IsActive { get; set; }

        public int? TrainNo { get; set; }
        [ForeignKey(nameof(TrainNo))]
        public virtual Train? Train { get; set; }
    }
}
