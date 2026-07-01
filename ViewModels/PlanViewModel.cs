using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModels;

public class PlanViewModel
{
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    public string Name { get; set; } = string.Empty;

    [StringLength(200)]
    public string? Description { get; set; }

    [Range(1, 365)]
    public int DurationDays { get; set; }

    [Range(0, 999999)]
    public decimal Price { get; set; }

    public bool IsActive { get; set; }
}