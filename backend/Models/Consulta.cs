using System.ComponentModel.DataAnnotations.Schema;

namespace ConsultasPlan.Models;

public class Consulta
{
    public int Id { get; set; }
    public int? AfiliadoId { get; set; }
    public Afiliado? Afiliado { get; set; }
    public int ProfesionalId { get; set; }
    public Profesional? Profesional { get; set; }
    public DateTime FechaHora { get; set; }
    public EstadoConsulta Estado { get; set; }
    public ModalidadConsulta Modalidad { get; set; }
    public DateTime FechaCreacion { get; set; }
    public string Motivo { get; set; } = string.Empty;

    // --- Ciclo de vida de la consulta ---
    // Transiciones válidas. Los estados
    // Cancelado, Atendido e Inasistencia son terminales (sin transiciones de salida).
    // Confirmado es un paso opcional: desde Pendiente se puede confirmar o atender directo.
    private static readonly Dictionary<EstadoConsulta, EstadoConsulta[]> TransicionesValidas = new()
    {
        [EstadoConsulta.Pendiente] = new[]
        {
            EstadoConsulta.Confirmado,
            EstadoConsulta.Cancelado,
            EstadoConsulta.Atendido,
            EstadoConsulta.Inasistencia
        },
        [EstadoConsulta.Confirmado] = new[]
        {
            EstadoConsulta.Cancelado,
            EstadoConsulta.Atendido,
            EstadoConsulta.Inasistencia
        },
        [EstadoConsulta.Cancelado]    = Array.Empty<EstadoConsulta>(),
        [EstadoConsulta.Atendido]     = Array.Empty<EstadoConsulta>(),
        [EstadoConsulta.Inasistencia] = Array.Empty<EstadoConsulta>()
    };

    public bool PuedeTransicionarA(EstadoConsulta nuevo) =>
        TransicionesValidas.TryGetValue(Estado, out var validos) && validos.Contains(nuevo);

    // Propiedades de comportamiento derivadas de la matriz. Se serializan en el JSON
    // (se calculan desde Estado) para que el frontend controle la visibilidad de los botones.
    [NotMapped] public bool PuedeConfirmarse        => PuedeTransicionarA(EstadoConsulta.Confirmado);
    [NotMapped] public bool PuedeCancelarse         => PuedeTransicionarA(EstadoConsulta.Cancelado);
    [NotMapped] public bool PuedeAtenderse          => PuedeTransicionarA(EstadoConsulta.Atendido);
    [NotMapped] public bool PuedeMarcarInasistencia => PuedeTransicionarA(EstadoConsulta.Inasistencia);
}
