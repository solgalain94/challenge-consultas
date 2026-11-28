using Microsoft.EntityFrameworkCore;
using ConsultasPlan.Common;
using ConsultasPlan.Data;
using ConsultasPlan.Models;

namespace ConsultasPlan.Services;

public class AfiliadosService
{
    private readonly AppDbContext _context;

    public AfiliadosService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ServiceResult<List<Afiliado>>> GetAll(bool incluirInactivos = false)
    {
        var query = _context.Afiliados.AsQueryable();
        if (!incluirInactivos)
            query = query.Where(a => a.isActive);

        var afiliados = await query.ToListAsync();
        return ServiceResult<List<Afiliado>>.Ok(afiliados);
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
        afiliado.createdAt = DateTime.UtcNow;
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
