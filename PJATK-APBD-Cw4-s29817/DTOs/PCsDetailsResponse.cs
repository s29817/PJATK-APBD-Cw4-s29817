namespace PJATK_APBD_Cw4_s29817.DTOs;

public record PCsDetailsResponse(
    int Id,
    string Name,
    float Weight,
    int Warranty,
    DateTime CreatedAt,
    int Stock,
    IEnumerable<ComponentsResponse> Components
);