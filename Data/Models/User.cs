using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TrainBooking.Api.Data.Enums;

public class User
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid UserId { get; set; } // PostgreSQL natively supports UUID

    [Required, MaxLength(50)]
    public string Name { get; set; } = null!;

    [Required]
    public DateTime Dob { get; set; }

    [Required, MaxLength(50), EmailAddress]
    public string Email { get; set; } = null!;

    public Gender Gender { get; set; }

    [Required]
    public UserType UserType { get; set; } = UserType.User;

    [MaxLength(20)]
    public string? ContactNo { get; set; }

    [MaxLength(20)]
    public string? ResidenceCity { get; set; }

    public decimal? Comm { get; set; }

    public DateTime DateJoined { get; set; } = DateTime.UtcNow;

    [Required, MaxLength(255)]
    public string PasswordHash { get; set; } = null!;

    public bool IsActive { get; set; } = true;
}
