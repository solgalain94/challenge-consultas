using Microsoft.AspNetCore.Mvc;
using ConsultasPlan.Common;
using ConsultasPlan.Models;
using ConsultasPlan.Services;

namespace ConsultasPlan.Controllers;

[ApiController]
[Route("[controller]")]
public class AfiliadosController : ControllerBase
{
    private readonly AfiliadosService _service;

    public AfiliadosController(AfiliadosService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] bool incluirInactivos = false)
    {
        var result = await _service.GetAll(incluirInactivos);
        return Ok(result.Value);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _service.GetById(id);
        if (!result.Success) return result.ToErrorActionResult();
        return Ok(result.Value);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Afiliado afiliado)
    {
        var result = await _service.Create(afiliado);
        if (!result.Success) return result.ToErrorActionResult();
        return CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] Afiliado afiliado)
    {
        var result = await _service.Update(id, afiliado);
        if (!result.Success) return result.ToErrorActionResult();
        return Ok(result.Value);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _service.Delete(id);
        if (!result.Success) return result.ToErrorActionResult();
        return NoContent();
    }

    [HttpPut("{id}/reactivar")]
    public async Task<IActionResult> Reactivar(int id)
    {
        var result = await _service.Reactivar(id);
        if (!result.Success) return result.ToErrorActionResult();
        return Ok(result.Value);
    }
}
