using Microsoft.AspNetCore.Mvc;
using PJATK_APBD_Cw4_s29817.DTOs;
using PJATK_APBD_Cw4_s29817.Exceptions;
using PJATK_APBD_Cw4_s29817.Services;

namespace PJATK_APBD_Cw4_s29817.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PCsController(IPCsService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        return Ok(await service.GetAllPCsAsync(cancellationToken));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById([FromRoute] int id, CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await service.GetByIdAsync(id, cancellationToken));
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
    }

    [HttpPost]
    public async Task<IActionResult> Add([FromBody] CreatePCsRequest request, CancellationToken cancellationToken)
    {
        var PCs = await service.AddAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = PCs.Id }, PCs);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update([FromRoute] int id, [FromBody] UpdatePCsRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            await service.UpdateAsync(id, request, cancellationToken);
            return NoContent();
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken cancellationToken)
    {
        try
        {
            await service.DeleteAsync(id, cancellationToken);
            return NoContent();
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
    }
}