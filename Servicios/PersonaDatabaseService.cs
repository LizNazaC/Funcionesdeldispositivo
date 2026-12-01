using Funcionesdeldispositivo.Modelos;
using SQLite;

namespace Funcionesdeldispositivo.Servicios;

public sealed class PersonaDatabaseService : IPersonaDatabaseService
{
    private readonly SQLiteAsyncConnection _database;
    private readonly SemaphoreSlim _initializationLock = new(1, 1);
    private bool _initialized;

    public PersonaDatabaseService()
    {
        var databasePath = Path.Combine(FileSystem.AppDataDirectory, "personas.db3");
        _database = new SQLiteAsyncConnection(databasePath);
    }

    public async Task<IReadOnlyList<Persona>> ObtenerPersonasAsync()
    {
        await InicializarAsync();
        return await _database.QueryAsync<Persona>("SELECT * FROM Personas ORDER BY Apellidos, Nombre");
    }

    public async Task GuardarPersonaAsync(Persona persona)
    {
        await InicializarAsync();

        if (persona.Id == 0)
        {
            await _database.InsertAsync(persona);
            return;
        }

        var existente = await _database.FindAsync<Persona>(persona.Id);
        if (existente is not null)
        {
            persona.FotografiaBase64 ??= existente.FotografiaBase64;
            persona.Latitud ??= existente.Latitud;
            persona.Longitud ??= existente.Longitud;
            await _database.UpdateAsync(persona);
        }
        else
        {
            await _database.InsertAsync(persona);
        }
    }

    private async Task InicializarAsync()
    {
        if (_initialized)
            return;

        await _initializationLock.WaitAsync();
        try
        {
            if (_initialized)
                return;

            await _database.CreateTableAsync<Persona>();
            var columns = await _database.QueryAsync<DatabaseColumn>("PRAGMA table_info(Personas)");
            var columnNames = columns.Select(column => column.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);

            if (!columnNames.Contains(nameof(Persona.FotografiaBase64)))
                await _database.ExecuteAsync("ALTER TABLE Personas ADD COLUMN FotografiaBase64 TEXT NULL");
            if (!columnNames.Contains(nameof(Persona.Latitud)))
                await _database.ExecuteAsync("ALTER TABLE Personas ADD COLUMN Latitud REAL NULL");
            if (!columnNames.Contains(nameof(Persona.Longitud)))
                await _database.ExecuteAsync("ALTER TABLE Personas ADD COLUMN Longitud REAL NULL");

            _initialized = true;
        }
        finally
        {
            _initializationLock.Release();
        }
    }

    private sealed class DatabaseColumn
    {
        [Column("name")]
        public string Name { get; set; } = string.Empty;
    }
}
