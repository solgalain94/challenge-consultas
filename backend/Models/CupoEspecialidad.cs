namespace ConsultasPlan.Models;

/// <summary>
/// Define el cupo de consultas para una combinación de plan y especialidad.
/// Permite configurar los límites por dato (en lugar de hardcodearlos), anticipando el
/// crecimiento del sistema a múltiples planes y/o especialidades con sus propios cupos.
/// Se referencia plan y especialidad por nombre, consistente con los campos de texto ya
/// existentes en Afiliado.Plan y Profesional.Especialidad.
/// </summary>
public class CupoEspecialidad
{
    public int Id { get; set; }
    public string Plan { get; set; } = string.Empty;
    public string Especialidad { get; set; } = string.Empty;
    public int LimiteAnual { get; set; }
    public int LimiteMensual { get; set; }
}
