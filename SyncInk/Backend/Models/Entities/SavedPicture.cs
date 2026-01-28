
namespace Backend.Models.Entities;

using System.ComponentModel.DataAnnotations;

public class SavedPicture
{
    [Required]
    public Guid UserId { get; set; }

    [Required]
    [MaxLength(4)]
    public string RoomName { get; set; }

    [Required]
    public Guid SaveId { get; set; }

    [Required]
    public DateTime SavedAt { get; set; }
}
