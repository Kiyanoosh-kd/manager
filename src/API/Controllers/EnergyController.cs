
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;

namespace API.Controllers;

[ApiController]
[Route("api/v1/energy")]
public sealed class EnergyController : ControllerBase
{
    private readonly IEnergyService _energyService;

    public EnergyController(IEnergyService energyService)
    {
        _energyService = energyService;
    }

    [HttpGet("status")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetEnergyStatus(
        CancellationToken cancellationToken)
    {
        var result = await _energyService.GetEnergyStatusAsync(
            cancellationToken);

        return Ok(result);
    }
}
