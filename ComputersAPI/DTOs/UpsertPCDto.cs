using System.ComponentModel.DataAnnotations;

namespace ComputersAPI.DTOs;

public class UpsertPCDto
{
    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = null!;

    [Range(0.01, double.MaxValue)]
    public float Weight { get; set; }

    [Range(0, int.MaxValue)]
    public int Warranty { get; set; }

    public DateTime CreatedAt { get; set; }

    [Range(0, int.MaxValue)]
    public int Stock { get; set; }
}
