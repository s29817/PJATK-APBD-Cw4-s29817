using PJATK_APBD_Cw4_s29817.DTOs;

namespace PJATK_APBD_Cw4_s29817.Services;

public interface IPCsService
{
    Task<IEnumerable<PCsResponse>> GetAllPCsAsync(CancellationToken cancellationToken);
    Task<PCsDetailsResponse> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<PCsResponse> AddAsync(CreatePCsRequest request, CancellationToken cancellationToken);
    Task UpdateAsync(int id, UpdatePCsRequest request, CancellationToken cancellationToken);
    Task DeleteAsync(int id, CancellationToken cancellationToken);
}