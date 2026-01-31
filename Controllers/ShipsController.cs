using task2.DTOs;
using task2.Services;
using Microsoft.AspNetCore.Mvc;

namespace task2.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ShipsController : ControllerBase
{
    private readonly IContainerShipService _shipService;

    public ShipsController(IContainerShipService shipService)
    {
        _shipService = shipService;
    }

    [HttpGet]
    public ActionResult<List<ContainerShipDto>> GetAll()
    {
        try
        {
            var ships = _shipService.GetAllShips();
            return Ok(ships);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpGet("{shipName}")]
    public ActionResult<ContainerShipDto> Get(string shipName)
    {
        try
        {
            var ship = _shipService.GetShip(shipName);
            return Ok(ship);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpPost]
    public ActionResult<ContainerShipDto> Create([FromBody] CreateContainerShipDto dto)
    {
        try
        {
            var ship = _shipService.CreateShip(dto);
            return CreatedAtAction(nameof(Get), new { shipName = ship.Name }, ship);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpPost("{shipName}/load-container")]
    public ActionResult LoadContainer(string shipName, [FromBody] LoadContainerToShipDto dto)
    {
        try
        {
            _shipService.LoadContainerOnShip(shipName, dto);
            return Ok(new { message = $"Container {dto.ContainerSerialNumber} loaded successfully onto ship {shipName}" });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpPost("{shipName}/load-containers")]
    public ActionResult LoadContainers(string shipName, [FromBody] LoadContainersToShipDto dto)
    {
        try
        {
            _shipService.LoadContainersOnShip(shipName, dto);
            return Ok(new { message = $"{dto.ContainerSerialNumbers.Count} containers loaded successfully onto ship {shipName}" });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpDelete("{shipName}/containers/{containerSerialNumber}")]
    public ActionResult RemoveContainer(string shipName, string containerSerialNumber)
    {
        try
        {
            _shipService.RemoveContainerFromShip(shipName, containerSerialNumber);
            return Ok(new { message = $"Container {containerSerialNumber} removed successfully from ship {shipName}" });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpPut("{shipName}/replace-container")]
    public ActionResult ReplaceContainer(string shipName, [FromBody] ReplaceContainerDto dto)
    {
        try
        {
            _shipService.ReplaceContainer(shipName, dto);
            return Ok(new { message = $"Container {dto.OldContainerSerialNumber} replaced with {dto.NewContainerSerialNumber} on ship {shipName}" });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpPost("transfer-container")]
    public ActionResult TransferContainer([FromBody] TransferContainerDto dto)
    {
        try
        {
            _shipService.TransferContainer(dto);
            return Ok(new { message = $"Container {dto.ContainerSerialNumber} transferred from {dto.FromShipName} to {dto.ToShipName}" });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpDelete("{shipName}")]
    public ActionResult Delete(string shipName)
    {
        try
        {
            _shipService.DeleteShip(shipName);
            return Ok(new { message = $"Ship {shipName} deleted successfully" });
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }
}