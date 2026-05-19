using System.ComponentModel.DataAnnotations;

namespace PJATK_APBD_Cw4_s29817.DTOs;

public record CreatePCsRequest(
    [MaxLength(50)] string Name,
    float Weight,
    int Warranty,
    DateTime CreatedAt,
    int Stock
);