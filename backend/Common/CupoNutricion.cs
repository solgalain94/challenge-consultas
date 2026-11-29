using ConsultasPlan.Models;

namespace ConsultasPlan.Common;

/// <summary>
/// Reglas de la política de cupo de consultas de nutrición:
/// 6 consultas de nutrición por año, no más de 1 por mes, aplica a presenciales.
/// Centraliza la definición de qué consultas consumen cupo para reutilizarla tanto en la
/// validación al crear como en el cálculo mostrado en el listado de afiliados.
/// </summary>
public static class CupoNutricion
{
    public const int LimiteAnual = 6;
    public const string Especialidad = "Nutrición";

    /// <summary>
    /// Consultas que consumen cupo: de un profesional de nutrición, presenciales y no canceladas.
    /// Una cancelación libera el cupo; una inasistencia lo consume igual (penalidad por faltar).
    /// </summary>
    public static IQueryable<Consulta> QueConsumenCupo(IQueryable<Consulta> consultas)
        => consultas.Where(c =>
            c.Modalidad == ModalidadConsulta.Presencial &&
            c.Estado != EstadoConsulta.Cancelado &&
            c.Profesional!.Especialidad == Especialidad);
}
