namespace ConsultasPlan.Dtos;

/// <summary>
/// Afiliado tal como se muestra en el listado, con el dato calculado de cupo de nutrición
/// consumido en el año en curso. Se usa un DTO en lugar de la entidad para no exponer/mutar el
/// modelo y para incluir el cálculo en vivo (no se persiste un contador estático).
/// </summary>
public class AfiliadoListadoDto
{
    public int Id { get; set; }
    public string NombreCompleto { get; set; } = string.Empty;
    public string DNI { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public string Plan { get; set; } = string.Empty;
    public bool Bloqueado { get; set; }
    public bool isActive { get; set; }
    public int ConsultasNutricion { get; set; }
    public int LimiteNutricion { get; set; }
}
