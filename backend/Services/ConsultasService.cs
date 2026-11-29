using Microsoft.EntityFrameworkCore;
using ConsultasPlan.Common;
using ConsultasPlan.Data;
using ConsultasPlan.Models;
using ConsultasPlan.Helpers;

namespace ConsultasPlan.Services;

public class ConsultasService
{
    private const int BloqueoDuracionDias = 30;

    private readonly AppDbContext _context;

    public ConsultasService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ServiceResult<List<Consulta>>> GetAll()
    {
        var consultas = await _context.Consultas
            .Include(c => c.Afiliado)
            .Include(c => c.Profesional)
            .ToListAsync();
        return ServiceResult<List<Consulta>>.Ok(consultas);
    }

    public async Task<ServiceResult<Consulta>> GetById(int id)
    {
        var consulta = await _context.Consultas
            .Include(c => c.Afiliado)
            .Include(c => c.Profesional)
            .FirstOrDefaultAsync(c => c.Id == id);
        if (consulta == null)
            return ServiceResult<Consulta>.NotFound("Consulta no encontrada.");

        return ServiceResult<Consulta>.Ok(consulta);
    }

    public async Task<ServiceResult<Consulta>> Crear(Consulta consulta)
    {
        if (consulta.FechaHora < DateTime.Now)
            return ServiceResult<Consulta>.BadRequest("No se puede agendar una consulta en una fecha u hora pasada.");

        var afiliado = await _context.Afiliados.FindAsync(consulta.AfiliadoId);
        if (afiliado == null)
            return ServiceResult<Consulta>.NotFound("Afiliado no encontrado.");

        if (afiliado.Bloqueado)
        {
            // Desbloqueo diferido: si el bloqueo superó su vigencia, se levanta al intentar agendar.
            var bloqueoVigente = !afiliado.FechaBloqueo.HasValue
                || afiliado.FechaBloqueo.Value.AddDays(BloqueoDuracionDias) > DateTime.Now;

            if (bloqueoVigente)
                return ServiceResult<Consulta>.BadRequest("El afiliado se encuentra bloqueado para agendar consultas.");

            afiliado.Bloqueado = false;
            afiliado.FechaBloqueo = null;
        }

        var profesional = await _context.Profesionales.FindAsync(consulta.ProfesionalId);
        if (profesional == null)
            return ServiceResult<Consulta>.NotFound("Profesional no encontrado.");

        var consultaConflicto = await _context.Consultas.AnyAsync(c =>
            c.ProfesionalId == consulta.ProfesionalId &&
            c.FechaHora == consulta.FechaHora &&
            c.Estado != EstadoConsulta.Cancelado);
        if (consultaConflicto)
            return ServiceResult<Consulta>.BadRequest("El profesional ya tiene una consulta en ese horario.");

        // Política de cupo de nutrición: aplica solo a consultas presenciales de nutrición.
        if (profesional.Especialidad == CupoNutricion.Especialidad && consulta.Modalidad == ModalidadConsulta.Presencial)
        {
            var fechas = await CupoNutricion.QueConsumenCupo(_context.Consultas)
                .Where(c => c.AfiliadoId == consulta.AfiliadoId)
                .Select(c => c.FechaHora)
                .ToListAsync();

            var anio = consulta.FechaHora.Year;
            var mes = consulta.FechaHora.Month;

            if (fechas.Count(f => f.Year == anio) >= CupoNutricion.LimiteAnual)
                return ServiceResult<Consulta>.BadRequest($"El afiliado alcanzó el cupo de {CupoNutricion.LimiteAnual} consultas de nutrición en el año.");

            if (fechas.Any(f => f.Year == anio && f.Month == mes))
                return ServiceResult<Consulta>.BadRequest("El afiliado ya tiene una consulta de nutrición este mes.");
        }

        consulta.FechaCreacion = DateTime.Now;
        consulta.Estado = EstadoConsulta.Pendiente;
        _context.Consultas.Add(consulta);
        await _context.SaveChangesAsync();
        return ServiceResult<Consulta>.Ok(consulta);
    }

    public async Task<ServiceResult<Consulta>> Confirmar(int id)
    {
        var consulta = await _context.Consultas
            .Include(c => c.Afiliado)
            .Include(c => c.Profesional)
            .FirstOrDefaultAsync(c => c.Id == id);
        if (consulta == null)
            return ServiceResult<Consulta>.NotFound("Consulta no encontrada.");

        if (!consulta.PuedeConfirmarse)
            return ServiceResult<Consulta>.BadRequest($"No se puede confirmar una consulta en estado {consulta.Estado}.");

        consulta.Estado = EstadoConsulta.Confirmado;
        await _context.SaveChangesAsync();
        return ServiceResult<Consulta>.Ok(consulta);
    }

    public async Task<ServiceResult<Consulta>> Cancelar(int id)
    {
        var consulta = await _context.Consultas
            .Include(c => c.Afiliado)
            .Include(c => c.Profesional)
            .FirstOrDefaultAsync(c => c.Id == id);
        if (consulta == null)
            return ServiceResult<Consulta>.NotFound("Consulta no encontrada.");

        if (!consulta.PuedeCancelarse)
            return ServiceResult<Consulta>.BadRequest($"No se puede cancelar una consulta en estado {consulta.Estado}.");

        if (consulta.FechaHora - DateTime.Now < TimeSpan.FromHours(24))
            return ServiceResult<Consulta>.BadRequest("No se puede cancelar con menos de 24 horas de anticipación.");

        consulta.Estado = EstadoConsulta.Cancelado;
        await _context.SaveChangesAsync();
        return ServiceResult<Consulta>.Ok(consulta);
    }

    public async Task<ServiceResult<Consulta>> MarcarInasistencia(int id)
    {
        var consulta = await _context.Consultas
            .Include(c => c.Afiliado)
            .Include(c => c.Profesional)
            .FirstOrDefaultAsync(c => c.Id == id);
        if (consulta == null)
            return ServiceResult<Consulta>.NotFound("Consulta no encontrada.");

        if (!consulta.PuedeMarcarInasistencia)
            return ServiceResult<Consulta>.BadRequest($"No se puede marcar inasistencia en una consulta en estado {consulta.Estado}.");

        if (consulta.FechaHora > DateTime.Now)
            return ServiceResult<Consulta>.BadRequest("No se puede registrar una inasistencia sobre una consulta futura.");

        consulta.Estado = EstadoConsulta.Inasistencia;
        await _context.SaveChangesAsync();
        return ServiceResult<Consulta>.Ok(consulta);
    }

    public async Task<ServiceResult<Consulta>> RegistrarAtencion(int id)
    {
        var consulta = await _context.Consultas
            .Include(c => c.Afiliado)
            .Include(c => c.Profesional)
            .FirstOrDefaultAsync(c => c.Id == id);
        if (consulta == null)
            return ServiceResult<Consulta>.NotFound("Consulta no encontrada.");

        if (!consulta.PuedeAtenderse)
            return ServiceResult<Consulta>.BadRequest($"No se puede registrar atención de una consulta en estado {consulta.Estado}.");

        if (!consulta.FechaHora.IsInCurrentYear())
            return ServiceResult<Consulta>.BadRequest("Solo se pueden registrar atenciones de consultas del año en curso.");

        consulta.Estado = EstadoConsulta.Atendido;
        await _context.SaveChangesAsync();
        return ServiceResult<Consulta>.Ok(consulta);
    }
}
