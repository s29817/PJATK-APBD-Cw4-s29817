using System.ComponentModel.DataAnnotations;

namespace PJATK_APBD_Cw4_s29817.Models;

public class ComponentManufacturers
{
    [Key] public int Id { get; set; }

    [MaxLength(30)] public string Abbreviation { get; set; } = string.Empty;

    [MaxLength(300)] public string FullName { get; set; } = string.Empty;

    public DateOnly FoundationDate { get; set; }

    public IEnumerable<Components> Component { get; set; } = [];
}