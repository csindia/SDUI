using Microsoft.AspNetCore.Mvc;
using SDUI.API.DTOs;
using SDUI.API.Services;

namespace SDUI.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SDUIController : ControllerBase
{
    private readonly ISDUIService _sduiService;

    public SDUIController(ISDUIService sduiService)
    {
        _sduiService = sduiService;
    }

    /// <summary>
    /// Get UI schema for a specific screen/route
    /// This is the main SDUI endpoint that returns the complete UI structure with data
    /// </summary>
    [HttpGet("screen")]
    public async Task<ActionResult<UIScreenDto>> GetScreen([FromQuery] string route = "/")
    {
        var screen = await _sduiService.GetScreenAsync(route);
        if (screen == null) return NotFound(new { message = $"Screen not found for route: {route}" });
        return Ok(screen);
    }

    /// <summary>
    /// Get all available component types
    /// </summary>
    [HttpGet("components")]
    public async Task<ActionResult<List<UIComponentTypeDto>>> GetComponentTypes()
    {
        var components = await _sduiService.GetComponentTypesAsync();
        return Ok(components);
    }

    /// <summary>
    /// Get all UI templates
    /// </summary>
    [HttpGet("templates")]
    public async Task<ActionResult<List<UITemplateDto>>> GetTemplates()
    {
        var templates = await _sduiService.GetTemplatesAsync();
        return Ok(templates);
    }
}
