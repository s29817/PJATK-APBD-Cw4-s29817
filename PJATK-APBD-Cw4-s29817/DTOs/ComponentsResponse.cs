namespace PJATK_APBD_Cw4_s29817.DTOs;

public record ComponentsResponse(
    string Code,
    string Name,
    string Description,
    int ComponentManufacturerId,
    int ComponentTypesId);