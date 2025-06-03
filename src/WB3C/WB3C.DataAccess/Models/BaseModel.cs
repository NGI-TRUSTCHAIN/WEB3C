using System.ComponentModel.DataAnnotations;

namespace WB3C.DataAccess.Models;

public abstract class BaseModel
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAt { get; set; }
    [Required]
    public string User { get; set; }
}
