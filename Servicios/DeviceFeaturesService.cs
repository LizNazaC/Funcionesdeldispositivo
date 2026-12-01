using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Devices.Sensors;

namespace Funcionesdeldispositivo.Servicios;

public sealed class DeviceFeaturesService : IDeviceFeaturesService
{
    public async Task<string?> CapturarFotografiaBase64Async()
    {
        try
        {
            if (!MediaPicker.Default.IsCaptureSupported)
                throw new InvalidOperationException("Este dispositivo no permite tomar fotografías.");

            await SolicitarPermisoCamaraAsync();
            var photo = await MediaPicker.Default.CapturePhotoAsync();
            return photo is null ? null : await ConvertirBase64Async(photo);
        }
        catch (InvalidOperationException)
        {
            throw;
        }
        catch (Exception exception)
        {
            throw new InvalidOperationException("No se pudo tomar la fotografía. Comprueba el permiso de cámara e inténtalo de nuevo.", exception);
        }
    }

    public async Task<string?> SeleccionarFotografiaBase64Async()
    {
        try
        {
            var photo = await MediaPicker.Default.PickPhotoAsync();
            return photo is null ? null : await ConvertirBase64Async(photo);
        }
        catch (Exception exception)
        {
            throw new InvalidOperationException("No se pudo seleccionar la fotografía.", exception);
        }
    }

    public async Task<Location?> ObtenerUbicacionAsync()
    {
        try
        {
            await SolicitarPermisoUbicacionAsync();
            return await Geolocation.Default.GetLocationAsync(
                new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(10)));
        }
        catch (Exception exception)
        {
            if (exception is FeatureNotEnabledException)
                throw new InvalidOperationException("Activa el GPS o los servicios de ubicación e inténtalo de nuevo.", exception);
            if (exception is FeatureNotSupportedException)
                throw new InvalidOperationException("Este dispositivo no admite la geolocalización.", exception);
            if (exception is InvalidOperationException)
                throw;

            throw new InvalidOperationException("No se pudo obtener la ubicación. Comprueba los permisos y el GPS.", exception);
        }
    }

    public async Task AbrirMapaAsync(double latitud, double longitud, string nombre)
    {
        if (latitud is < -90 or > 90 || longitud is < -180 or > 180)
            throw new InvalidOperationException("Las coordenadas guardadas no son válidas.");

        try
        {
            await Microsoft.Maui.ApplicationModel.Map.OpenAsync(
                new Location(latitud, longitud), new MapLaunchOptions { Name = nombre });
        }
        catch (Exception exception)
        {
            throw new InvalidOperationException("No se pudo abrir la ubicación. Comprueba que haya una aplicación de mapas disponible.", exception);
        }
    }

    private static async Task SolicitarPermisoCamaraAsync()
    {
        var status = await Permissions.CheckStatusAsync<Permissions.Camera>();
        if (status != PermissionStatus.Granted)
            status = await Permissions.RequestAsync<Permissions.Camera>();

        if (status != PermissionStatus.Granted)
            throw new InvalidOperationException("Se necesita el permiso de cámara para tomar una fotografía. Puedes seleccionar una imagen de la galería.");
    }

    private static async Task SolicitarPermisoUbicacionAsync()
    {
        var status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();
        if (status != PermissionStatus.Granted)
            status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();

        if (status != PermissionStatus.Granted)
            throw new InvalidOperationException("Se necesita el permiso de ubicación para obtener las coordenadas. Puedes guardar la persona sin ubicación.");
    }

    private static async Task<string> ConvertirBase64Async(FileResult photo)
    {
        await using var source = await photo.OpenReadAsync();
        await using var buffer = new MemoryStream();
        await source.CopyToAsync(buffer);
        var bytes = buffer.ToArray();
        if (bytes.Length == 0)
            throw new InvalidOperationException("La fotografía seleccionada está vacía o no es válida.");

        return Convert.ToBase64String(bytes);
    }
}
