using task2.DTOs;
using task2.Exceptions;
using task2.Services;
using Microsoft.AspNetCore.Mvc;

namespace task2.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContainersController : ControllerBase
{
    private readonly IContainerService _containerService;

    public ContainersController(IContainerService containerService)
    {
        _containerService = containerService;
    }

    [HttpGet]
    public ActionResult<List<ContainerDto>> GetAll()
    {
        try
        {
            var containers = _containerService.GetAllContainers();
            return Ok(containers);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpGet("{serialNumber}")]
    public ActionResult<ContainerDto> Get(string serialNumber)
    {
        try
        {
            var container = _containerService.GetContainer(serialNumber);
            return Ok(container);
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

    [HttpPost("liquid")]
    public ActionResult<ContainerDto> CreateLiquid([FromBody] CreateLiquidContainerDto dto)
    {
        try
        {
            var container = _containerService.CreateLiquidContainer(dto);
            return CreatedAtAction(nameof(Get), new { serialNumber = container.SerialNumber }, container);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpPost("gas")]
    public ActionResult<ContainerDto> CreateGas([FromBody] CreateGasContainerDto dto)
    {
        try
        {
            var container = _containerService.CreateGasContainer(dto);
            return CreatedAtAction(nameof(Get), new { serialNumber = container.SerialNumber }, container);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpPost("refrigerated")]
    public ActionResult<ContainerDto> CreateRefrigerated([FromBody] CreateRefrigeratedContainerDto dto)
    {
        try
        {
            var container = _containerService.CreateRefrigeratedContainer(dto);
            return CreatedAtAction(nameof(Get), new { serialNumber = container.SerialNumber }, container);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }

    [HttpPost("{serialNumber}/load")]
    public ActionResult LoadCargo(string serialNumber, [FromBody] LoadCargoDto dto)
    {
        try
        {
            _containerService.LoadCargo(serialNumber, dto);
            return Ok(new { message = $"Cargo loaded successfully into container {serialNumber}" });
        }
        catch (OverfillException ex)
        {
            return BadRequest(new { error = ex.Message });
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

    [HttpPost("{serialNumber}/load-refrigerated")]
    public ActionResult LoadRefrigeratedCargo(string serialNumber, [FromBody] LoadRefrigeratedCargoDto dto)
    {
        try
        {
            _containerService.LoadRefrigeratedCargo(serialNumber, dto);
            return Ok(new { message = $"Cargo loaded successfully into refrigerated container {serialNumber}" });
        }
        catch (OverfillException ex)
        {
            return BadRequest(new { error = ex.Message });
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

    [HttpPost("{serialNumber}/empty")]
    public ActionResult EmptyCargo(string serialNumber)
    {
        try
        {
            _containerService.EmptyCargo(serialNumber);
            return Ok(new { message = $"Container {serialNumber} emptied successfully" });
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

    [HttpDelete("{serialNumber}")]
    public ActionResult Delete(string serialNumber)
    {
        try
        {
            _containerService.DeleteContainer(serialNumber);
            return Ok(new { message = $"Container {serialNumber} deleted successfully" });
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