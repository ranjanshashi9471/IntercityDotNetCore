using System.ComponentModel.DataAnnotations.Schema;

namespace TrainBooking.Api.Data.Models
{
    [Table("classtypes")]
    public class ClassType
    {
        public int ClassTypeId { get; set; }

        public required string ClassTypeName { get; set; }

        public required string ClassTypeCode { get; set; }
    }
}