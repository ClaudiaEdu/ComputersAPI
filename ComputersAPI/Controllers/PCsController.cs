using ComputersAPI.DTOs;
using ComputersAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace ComputersAPI.Controllers;

[ApiController]
[Route("api/pcs")]
public class PCsController : ControllerBase
{
    private readonly IPCsService _pcsService;

    public PCsController(IPCsService pcsService)
    {
        _pcsService = pcsService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<PCDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<PCDto>>> GetAll()
    {
        var pcs = await _pcsService.GetAllAsync();
        return Ok(pcs);
    }

    [HttpGet("{id:int}/components")]
    [ProducesResponseType(typeof(PCComponentsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PCComponentsDto>> GetComponents(int id)
    {
        var pc = await _pcsService.GetComponentsAsync(id);
        if (pc is null)
        {
            return NotFound();
        }

        return Ok(pc);
    }

    [HttpPost]
    [ProducesResponseType(typeof(PCDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PCDto>> Create(UpsertPCDto dto)
    {
        var createdPc = await _pcsService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetComponents), new { id = createdPc.Id }, createdPc);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(PCDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PCDto>> Update(int id, UpsertPCDto dto)
    {
        var updatedPc = await _pcsService.UpdateAsync(id, dto);
        if (updatedPc is null)
        {
            return NotFound();
        }

        return Ok(updatedPc);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _pcsService.DeleteAsync(id);
        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}
