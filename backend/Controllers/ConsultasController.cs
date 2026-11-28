using Microsoft.AspNetCore.Mvc;
using ConsultasPlan.Common;
using ConsultasPlan.Models;
using ConsultasPlan.Services;

namespace ConsultasPlan.Controllers;

[ApiController]
[Route("[controller]")]
public class ConsultasController : ControllerBase
{
    private readonly ConsultasService _service;

    public ConsultasController(ConsultasService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _service.GetAll();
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
    public async Task<IActionResult> CrearConsulta([FromBody] Consulta consulta)
    {
        var result = await _service.Crear(consulta);
        if (!result.Success) return result.ToErrorActionResult();
        return CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value);
    }

    [HttpGet("cancelar/{id}")]
    public async Task<IActionResult> CancelarConsulta(int id)
    {
        var result = await _service.Cancelar(id);
        if (!result.Success) return result.ToErrorActionResult();
        return Ok(result.Value);
    }

    [HttpPost("{id}/confirmar")]
    public async Task<IActionResult> Confirmar(int id)
    {
        var result = await _service.Confirmar(id);
        if (!result.Success) return result.ToErrorActionResult();
        return Ok(result.Value);
    }

    [HttpPost("{id}/inasistencia")]
    public async Task<IActionResult> MarcarInasistencia(int id)
    {
        var result = await _service.MarcarInasistencia(id);
        if (!result.Success) return result.ToErrorActionResult();
        return Ok(result.Value);
    }

    [HttpPost("{id}/atencion")]
    public async Task<IActionResult> RegistrarAtencion(int id)
    {
        var result = await _service.RegistrarAtencion(id);
        if (!result.Success) return result.ToErrorActionResult();
        return Ok(result.Value);
    }

    [HttpPut("{id}/estado")]
    public async Task<IActionResult> ActualizarEstado(int id, [FromBody] ActualizarEstadoRequest request)
    {
        var result = await _service.ActualizarEstado(id, request.Estado);
        if (!result.Success) return result.ToErrorActionResult();
        return Ok(result.Value);
    }
}

public class ActualizarEstadoRequest
{
    public EstadoConsulta Estado { get; set; }
}
