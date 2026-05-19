using Microsoft.EntityFrameworkCore;
using PJATK_APBD_Cw4_s29817.DTOs;
using PJATK_APBD_Cw4_s29817.Exceptions;
using PJATK_APBD_Cw4_s29817.Infrastructure;
using PJATK_APBD_Cw4_s29817.Models;

namespace PJATK_APBD_Cw4_s29817.Services;

public class PCsService(DatabaseContext ctx) : IPCsService
{
    public async Task<IEnumerable<PCsResponse>> GetAllPCsAsync(CancellationToken cancellationToken)
    {
        return await ctx.PCs.Select(pcs => new PCsResponse(
            pcs.Id,
            pcs.Name,
            pcs.Weight,
            pcs.Warranty,
            pcs.CreatedAt,
            pcs.Stock
        )).ToListAsync(cancellationToken);
    }

    public async Task<PCsDetailsResponse> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await ctx.PCs.Where(pcs => pcs.Id == id).Select(pcs => new PCsDetailsResponse(
                       pcs.Id,
                       pcs.Name,
                       pcs.Weight,
                       pcs.Warranty,
                       pcs.CreatedAt,
                       pcs.Stock,
                       pcs.Components.Select(pcComponents => new ComponentsResponse(
                           pcComponents.Component.Code,
                           pcComponents.Component.Name,
                           pcComponents.Component.Description,
                           pcComponents.Component.ComponentManufacturerId,
                           pcComponents.Component.ComponentTypesId))))
                   .FirstOrDefaultAsync(cancellationToken)
               ?? throw new NotFoundException($"PC with id {id} not found");
    }

    public async Task<PCsResponse> AddAsync(CreatePCsRequest request, CancellationToken cancellationToken)
    {
        var PCs = new PCs
        {
            Name = request.Name,
            Weight = request.Weight,
            Warranty = request.Warranty,
            CreatedAt = request.CreatedAt,
            Stock = request.Stock
        };

        ctx.Add(PCs);
        await ctx.SaveChangesAsync(cancellationToken);

        return new PCsResponse(PCs.Id, PCs.Name, PCs.Weight, PCs.Warranty, PCs.CreatedAt, PCs.Stock);
    }

    public async Task UpdateAsync(int id, UpdatePCsRequest request, CancellationToken cancellationToken)
    {
        var PCs = await ctx.PCs.FirstOrDefaultAsync(pcs => pcs.Id == id, cancellationToken);
        if (PCs == null) throw new NotFoundException($"PC with id {id} not found");

        PCs.Name = request.Name;
        PCs.Weight = request.Weight;
        PCs.Warranty = request.Warranty;
        PCs.CreatedAt = request.CreatedAt;
        PCs.Stock = request.Stock;
        await ctx.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var PCs = await ctx.PCs.FirstOrDefaultAsync(pcs => pcs.Id == id, cancellationToken);
        if (PCs == null) throw new NotFoundException($"PC with id {id} not found");

        ctx.PCs.Remove(PCs);
        await ctx.SaveChangesAsync(cancellationToken);
    }
}