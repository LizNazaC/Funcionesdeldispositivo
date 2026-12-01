using SQLite;

namespace Funcionesdeldispositivo.Modelos;

[Table("Personas")]
public class Persona
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull]
    public string Nombre { get; set; } = string.Empty;

    [NotNull]
    public string Apellidos { get; set; } = string.Empty;

    public string? FotografiaBase64 { get; set; }

    public double? Latitud { get; set; }

    public double? Longitud { get; set; }
}
