using Microsoft.Maui.Devices.Sensors;

namespace Funcionesdeldispositivo.Servicios;

public interface IDeviceFeaturesService
{
    Task<string?> CapturarFotografiaBase64Async();
    Task<string?> SeleccionarFotografiaBase64Async();
    Task<Location?> ObtenerUbicacionAsync();
    Task AbrirMapaAsync(double latitud, double longitud, string nombre);
}
