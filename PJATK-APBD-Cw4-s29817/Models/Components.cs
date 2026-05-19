using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PJATK_APBD_Cw4_s29817.Models;

[Table("Components")]
public class Components
{
    [Key] [Column(TypeName = "char(10)")] public string Code { get; set; } = string.Empty;

    [MaxLength(300)] public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public int ComponentManufacturerId { get; set; }

    public int ComponentTypesId { get; set; }

    public IEnumerable<PCComponents> PCs { get; set; } = [];

    [ForeignKey(nameof(ComponentManufacturerId))]
    public ComponentManufacturers ComponentManufacturer { get; set; } = null;

    [ForeignKey(nameof(ComponentTypesId))] public ComponentTypes ComponentType { get; set; } = null;
}