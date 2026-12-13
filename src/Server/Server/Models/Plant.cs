using System.ComponentModel.DataAnnotations;

namespace Server.Models;

public class Plant
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    public string Name { get; set; } = string.Empty;

    public string Species { get; set; } = string.Empty;

    public DateTime? WateringDate { get; set; }

    public string Notes { get; set; } = string.Empty;
}
