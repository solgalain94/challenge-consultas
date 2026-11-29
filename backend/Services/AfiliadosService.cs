using Microsoft.EntityFrameworkCore;
using ConsultasPlan.Common;
using ConsultasPlan.Data;
using ConsultasPlan.Dtos;
using ConsultasPlan.Models;

namespace ConsultasPlan.Services;

public class AfiliadosService
{
    private readonly AppDbContext _context;
    private readonly CupoService _cupo;

    public AfiliadosService(AppDbContext context, CupoService cupo)
    {
        _context = context;
        _cupo = cupo;
    }

    public async Task<ServiceResult<List<AfiliadoListadoDto>>> GetAll(bool incluirInactivos = false)
    {
        var query = _context.Afiliados.AsQueryable();
        if (!incluirInactivos)
            query = query.Where(a => a.isActive);

        var afiliados = await query.ToListAsync();

        // Cupo de nutrición usado en el año en curso y el límite según el plan de cada afiliado.
        var anio = DateTime.Now.Year;
        var usos = await _cupo.UsosEnAnio(CupoService.EspecialidadNutricion, anio);
        var limites = await _cupo.LimitesAnuales(CupoService.EspecialidadNutricion);

        var dtos = afiliados.Select(a => new AfiliadoListadoDto
        {
            Id = a.Id,
            NombreCompleto = a.NombreCompleto,
            DNI = a.DNI,
            Email = a.Email,
            Telefono = a.Telefono,
            Plan = a.Plan,
            Bloqueado = a.Bloqueado,
            isActive = a.isActive,
            ConsultasNutricion = usos.GetValueOrDefault(a.Id, 0),
            LimiteNutricion = limites.GetValueOrDefault(a.Plan, 0)
        }).ToList();

        return ServiceResult<List<AfiliadoListadoDto>>.Ok(dtos);
    }

    public async Task<ServiceResult<Afiliado>> GetById(int id)
    {
        var afiliado = await _context.Afiliados.FindAsync(id);
        if (afiliado == null)
            return ServiceResult<Afiliado>.NotFound("Afiliado no encontrado.");

        return ServiceResult<Afiliado>.Ok(afiliado);
    }

    public async Task<ServiceResult<Afiliado>> Create(Afiliado afiliado)
    {
        afiliado.createdAt = DateTime.Now;
        afiliado.isActive = true;
        _context.Afiliados.Add(afiliado);
        await _context.SaveChangesAsync();
        return ServiceResult<Afiliado>.Ok(afiliado);
    }

    public async Task<ServiceResult<Afiliado>> Update(int id, Afiliado afiliado)
    {
        var existing = await _context.Afiliados.FindAsync(id);
        if (existing == null)
            return ServiceResult<Afiliado>.NotFound("Afiliado no encontrado.");

        existing.NombreCompleto = afiliado.NombreCompleto;
        existing.DNI = afiliado.DNI;
        existing.Email = afiliado.Email;
        existing.Telefono = afiliado.Telefono;

        await _context.SaveChangesAsync();
        return ServiceResult<Afiliado>.Ok(existing);
    }

    public async Task<ServiceResult<Afiliado>> Delete(int id)
    {
        var afiliado = await _context.Afiliados.FindAsync(id);
        if (afiliado == null)
            return ServiceResult<Afiliado>.NotFound("Afiliado no encontrado.");

        afiliado.isActive = false;
        await _context.SaveChangesAsync();
        return ServiceResult<Afiliado>.Ok(afiliado);
    }

    public async Task<ServiceResult<Afiliado>> Reactivar(int id)
    {
        var afiliado = await _context.Afiliados.FindAsync(id);
        if (afiliado == null)
            return ServiceResult<Afiliado>.NotFound("Afiliado no encontrado.");

        if (afiliado.isActive)
            return ServiceResult<Afiliado>.BadRequest("El afiliado ya se encuentra activo.");

        afiliado.isActive = true;
        await _context.SaveChangesAsync();
        return ServiceResult<Afiliado>.Ok(afiliado);
    }
}
