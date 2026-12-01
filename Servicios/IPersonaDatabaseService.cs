using Funcionesdeldispositivo.Modelos;

namespace Funcionesdeldispositivo.Servicios;

public interface IPersonaDatabaseService
{
    Task<IReadOnlyList<Persona>> ObtenerPersonasAsync();
    Task GuardarPersonaAsync(Persona persona);
}
