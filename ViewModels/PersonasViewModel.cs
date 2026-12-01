using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Funcionesdeldispositivo.Modelos;
using Funcionesdeldispositivo.Servicios;
using Microsoft.Maui.Devices.Sensors;

namespace Funcionesdeldispositivo.ViewModels;

public sealed class PersonasViewModel : INotifyPropertyChanged
{
    private readonly IPersonaDatabaseService _database;
    private readonly IDeviceFeaturesService _deviceFeatures;
    private int _editingId;
    private string _nombre = string.Empty;
    private string _apellidos = string.Empty;
    private string? _fotografiaBase64;
    private double? _latitud;
    private double? _longitud;
    private bool _isBusy;
    private string _estadoMensaje = "Añade una persona para comenzar.";

    public PersonasViewModel(IPersonaDatabaseService database, IDeviceFeaturesService deviceFeatures)
    {
        _database = database;
        _deviceFeatures = deviceFeatures;

        CapturarFotografiaCommand = new AsyncCommand(CapturarFotografiaAsync, () => !IsBusy);
        SeleccionarFotografiaCommand = new AsyncCommand(SeleccionarFotografiaAsync, () => !IsBusy);
        ObtenerUbicacionCommand = new AsyncCommand(ObtenerUbicacionAsync, () => !IsBusy);
        GuardarCommand = new AsyncCommand(GuardarAsync, () => !IsBusy);
        CancelarEdicionCommand = new AsyncCommand(CancelarEdicionAsync, () => !IsBusy && _editingId != 0);
        EditarCommand = new AsyncCommand(EditarAsync, () => !IsBusy);
        AbrirMapaCommand = new AsyncCommand(AbrirMapaAsync, () => !IsBusy);
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public ObservableCollection<PersonaListItemViewModel> Personas { get; } = [];
    public AsyncCommand CapturarFotografiaCommand { get; }
    public AsyncCommand SeleccionarFotografiaCommand { get; }
    public AsyncCommand ObtenerUbicacionCommand { get; }
    public AsyncCommand GuardarCommand { get; }
    public AsyncCommand CancelarEdicionCommand { get; }
    public AsyncCommand EditarCommand { get; }
    public AsyncCommand AbrirMapaCommand { get; }

    public string Nombre
    {
        get => _nombre;
        set => SetProperty(ref _nombre, value);
    }

    public string Apellidos
    {
        get => _apellidos;
        set => SetProperty(ref _apellidos, value);
    }

    public bool IsBusy
    {
        get => _isBusy;
        private set
        {
            if (SetProperty(ref _isBusy, value))
            {
                CapturarFotografiaCommand.NotifyCanExecuteChanged();
                SeleccionarFotografiaCommand.NotifyCanExecuteChanged();
                ObtenerUbicacionCommand.NotifyCanExecuteChanged();
                GuardarCommand.NotifyCanExecuteChanged();
                CancelarEdicionCommand.NotifyCanExecuteChanged();
                EditarCommand.NotifyCanExecuteChanged();
                AbrirMapaCommand.NotifyCanExecuteChanged();
            }
        }
    }

    public string EstadoMensaje
    {
        get => _estadoMensaje;
        private set => SetProperty(ref _estadoMensaje, value);
    }

    public string TextoFoto => string.IsNullOrEmpty(_fotografiaBase64)
        ? "No se ha seleccionado una fotografía."
        : "Fotografía lista para guardar.";

    public string TextoUbicacion => _latitud.HasValue && _longitud.HasValue
        ? $"Latitud: {_latitud.Value:F6} · Longitud: {_longitud.Value:F6}"
        : "No se ha obtenido ubicación.";

    public ImageSource FotografiaSource
    {
        get
        {
            if (string.IsNullOrWhiteSpace(_fotografiaBase64))
                return ImageSource.FromFile("person_placeholder.png");

            try
            {
                var bytes = Convert.FromBase64String(_fotografiaBase64);
                return ImageSource.FromStream(() => new MemoryStream(bytes));
            }
            catch (FormatException)
            {
                return ImageSource.FromFile("person_placeholder.png");
            }
        }
    }

    public string TextoGuardar => _editingId == 0 ? "Guardar persona" : "Guardar cambios";
    public bool EstaEditando => _editingId != 0;

    public async Task CargarPersonasAsync()
    {
        try
        {
            var personas = await _database.ObtenerPersonasAsync();
            Personas.Clear();
            foreach (var persona in personas)
                Personas.Add(new PersonaListItemViewModel(persona));
        }
        catch
        {
            EstadoMensaje = "No se pudieron cargar las personas guardadas.";
        }
    }

    private async Task CapturarFotografiaAsync()
    {
        try
        {
            var fotografia = await _deviceFeatures.CapturarFotografiaBase64Async();
            if (fotografia is null)
                return;

            _fotografiaBase64 = fotografia;
            NotificarFotografiaCambiada();
            EstadoMensaje = "Fotografía tomada correctamente.";
        }
        catch (Exception exception)
        {
            EstadoMensaje = exception.Message;
        }
    }

    private async Task SeleccionarFotografiaAsync()
    {
        try
        {
            var fotografia = await _deviceFeatures.SeleccionarFotografiaBase64Async();
            if (fotografia is null)
                return;

            _fotografiaBase64 = fotografia;
            NotificarFotografiaCambiada();
            EstadoMensaje = "Fotografía seleccionada correctamente.";
        }
        catch (Exception exception)
        {
            EstadoMensaje = exception.Message;
        }
    }

    private async Task ObtenerUbicacionAsync()
    {
        try
        {
            var location = await _deviceFeatures.ObtenerUbicacionAsync();
            if (location is null)
            {
                EstadoMensaje = "No se pudo determinar la ubicación. Puedes guardar sin coordenadas.";
                return;
            }

            _latitud = location.Latitude;
            _longitud = location.Longitude;
            OnPropertyChanged(nameof(TextoUbicacion));
            EstadoMensaje = "Ubicación obtenida correctamente.";
        }
        catch (Exception exception)
        {
            EstadoMensaje = exception.Message;
        }
    }

    private async Task GuardarAsync()
    {
        if (string.IsNullOrWhiteSpace(Nombre) || string.IsNullOrWhiteSpace(Apellidos))
        {
            EstadoMensaje = "El nombre y los apellidos son obligatorios.";
            return;
        }

        IsBusy = true;
        try
        {
            await _database.GuardarPersonaAsync(new Persona
            {
                Id = _editingId,
                Nombre = Nombre.Trim(),
                Apellidos = Apellidos.Trim(),
                FotografiaBase64 = _fotografiaBase64,
                Latitud = _latitud,
                Longitud = _longitud
            });

            await CargarPersonasAsync();
            LimpiarFormulario();
            EstadoMensaje = "Persona guardada correctamente.";
        }
        catch
        {
            EstadoMensaje = "No se pudo guardar la persona. Inténtalo de nuevo.";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private Task EditarAsync(object? parameter)
    {
        if (parameter is not PersonaListItemViewModel item)
            return Task.CompletedTask;

        _editingId = item.Persona.Id;
        Nombre = item.Persona.Nombre;
        Apellidos = item.Persona.Apellidos;
        _fotografiaBase64 = item.Persona.FotografiaBase64;
        _latitud = item.Persona.Latitud;
        _longitud = item.Persona.Longitud;
        NotificarFotografiaCambiada();
        OnPropertyChanged(nameof(TextoUbicacion));
        OnPropertyChanged(nameof(TextoGuardar));
        OnPropertyChanged(nameof(EstaEditando));
        CancelarEdicionCommand.NotifyCanExecuteChanged();
        EstadoMensaje = $"Editando a {item.NombreCompleto}.";
        return Task.CompletedTask;
    }

    private Task CancelarEdicionAsync()
    {
        LimpiarFormulario();
        EstadoMensaje = "Edición cancelada.";
        return Task.CompletedTask;
    }

    private async Task AbrirMapaAsync(object? parameter)
    {
        if (parameter is not PersonaListItemViewModel item)
            return;

        if (!item.TieneUbicacion)
        {
            EstadoMensaje = "Esta persona no tiene coordenadas guardadas.";
            return;
        }

        try
        {
            await _deviceFeatures.AbrirMapaAsync(item.Persona.Latitud!.Value, item.Persona.Longitud!.Value, item.NombreCompleto);
        }
        catch (Exception exception)
        {
            EstadoMensaje = exception.Message;
        }
    }

    private void LimpiarFormulario()
    {
        _editingId = 0;
        Nombre = string.Empty;
        Apellidos = string.Empty;
        _fotografiaBase64 = null;
        _latitud = null;
        _longitud = null;
        NotificarFotografiaCambiada();
        OnPropertyChanged(nameof(TextoUbicacion));
        OnPropertyChanged(nameof(TextoGuardar));
        OnPropertyChanged(nameof(EstaEditando));
        CancelarEdicionCommand.NotifyCanExecuteChanged();
    }

    private void NotificarFotografiaCambiada()
    {
        OnPropertyChanged(nameof(FotografiaSource));
        OnPropertyChanged(nameof(TextoFoto));
    }

    private bool SetProperty<T>(ref T storage, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(storage, value))
            return false;

        storage = value;
        OnPropertyChanged(propertyName);
        return true;
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
