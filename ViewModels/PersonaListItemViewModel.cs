using Funcionesdeldispositivo.Modelos;

namespace Funcionesdeldispositivo.ViewModels;

public sealed class PersonaListItemViewModel
{
    public PersonaListItemViewModel(Persona persona)
    {
        Persona = persona;
        FotografiaSource = CrearImagen(persona.FotografiaBase64);
    }

    public Persona Persona { get; }
    public string NombreCompleto => $"{Persona.Nombre} {Persona.Apellidos}";
    public bool TieneUbicacion => Persona.Latitud.HasValue && Persona.Longitud.HasValue;
    public string TextoUbicacion => TieneUbicacion
        ? $"Latitud: {Persona.Latitud:F6} · Longitud: {Persona.Longitud:F6}"
        : "Sin ubicación guardada";
    public ImageSource FotografiaSource { get; }

    private static ImageSource CrearImagen(string? fotografiaBase64)
    {
        if (string.IsNullOrWhiteSpace(fotografiaBase64))
            return ImageSource.FromFile("person_placeholder.png");

        try
        {
            var bytes = Convert.FromBase64String(fotografiaBase64);
            return bytes.Length == 0
                ? ImageSource.FromFile("person_placeholder.png")
                : ImageSource.FromStream(() => new MemoryStream(bytes));
        }
        catch (FormatException)
        {
            return ImageSource.FromFile("person_placeholder.png");
        }
    }
}
