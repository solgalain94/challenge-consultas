using Microsoft.EntityFrameworkCore;
using ConsultasPlan.Data;
using ConsultasPlan.Models;

namespace ConsultasPlan.Services;

/// <summary>
/// Política de cupo de consultas, configurable por plan y especialidad (tabla CupoEspecialidad).
/// Centraliza la validación al crear y los conteos usados en el listado, para no duplicar la
/// definición de qué consultas consumen cupo (presenciales, no canceladas).
/// </summary>
public class CupoService
{
    public const string EspecialidadNutricion = "Nutrición";

    private readonly AppDbContext _context;

    public CupoService(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Valida el cupo para una consulta nueva según el plan del afiliado y la especialidad del
    /// profesional. Devuelve el mensaje de error si se excede, o null si está permitido o no aplica
    /// (modalidad no presencial, o sin regla de cupo para esa combinación de plan y especialidad).
    /// </summary>
    public async Task<string?> Validar(Afiliado afiliado, Profesional profesional, Consulta consulta)
    {
        if (consulta.Modalidad != ModalidadConsulta.Presencial)
            return null;

        var regla = await _context.CuposEspecialidad
            .FirstOrDefaultAsync(r => r.Plan == afiliado.Plan && r.Especialidad == profesional.Especialidad);
        if (regla == null)
            return null;

        var fechas = await FechasQueConsumenCupo(afiliado.Id, profesional.Especialidad);
        var anio = consulta.FechaHora.Year;
        var mes = consulta.FechaHora.Month;

        if (fechas.Count(f => f.Year == anio) >= regla.LimiteAnual)
            return $"El afiliado alcanzó el cupo de {regla.LimiteAnual} consultas de {profesional.Especialidad} en el año.";

        if (regla.LimiteMensual > 0 && fechas.Count(f => f.Year == anio && f.Month == mes) >= regla.LimiteMensual)
            return $"El afiliado ya alcanzó el cupo de consultas de {profesional.Especialidad} este mes.";

        return null;
    }

    /// <summary>
    /// Consultas de una especialidad que consumen cupo, por afiliado, en un año dado
    /// (presenciales y no canceladas). Devuelve afiliadoId → cantidad.
    /// </summary>
    public async Task<Dictionary<int, int>> UsosEnAnio(string especialidad, int anio)
    {
        var filas = await _context.Consultas
            .Where(c => c.AfiliadoId != null
                && c.Modalidad == ModalidadConsulta.Presencial
                && c.Estado != EstadoConsulta.Cancelado
                && c.Profesional!.Especialidad == especialidad)
            .Select(c => new { c.AfiliadoId, c.FechaHora })
            .ToListAsync();

        return filas
            .Where(f => f.FechaHora.Year == anio)
            .GroupBy(f => f.AfiliadoId!.Value)
            .ToDictionary(g => g.Key, g => g.Count());
    }

    /// <summary>Límite anual de una especialidad por nombre de plan (plan → límite).</summary>
    public async Task<Dictionary<string, int>> LimitesAnuales(string especialidad)
        => await _context.CuposEspecialidad
            .Where(r => r.Especialidad == especialidad)
            .ToDictionaryAsync(r => r.Plan, r => r.LimiteAnual);

    private async Task<List<DateTime>> FechasQueConsumenCupo(int afiliadoId, string especialidad)
        => await _context.Consultas
            .Where(c => c.AfiliadoId == afiliadoId
                && c.Modalidad == ModalidadConsulta.Presencial
                && c.Estado != EstadoConsulta.Cancelado
                && c.Profesional!.Especialidad == especialidad)
            .Select(c => c.FechaHora)
            .ToListAsync();
}
