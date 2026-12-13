using System.Text.Json;
using Server.Models;

namespace Server.Services;

public class PlantStore
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true
    };

    private readonly string _filePath;
    private readonly SemaphoreSlim _fileLock = new(1, 1);

    public PlantStore(IWebHostEnvironment environment)
    {
        _filePath = Path.Combine(environment.ContentRootPath, "Data", "plants.json");
    }

    public async Task<IReadOnlyList<Plant>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        await _fileLock.WaitAsync(cancellationToken);
        try
        {
            return await ReadAllAsync(cancellationToken);
        }
        finally
        {
            _fileLock.Release();
        }
    }

    public async Task<Plant> AddAsync(Plant plant, CancellationToken cancellationToken = default)
    {
        await _fileLock.WaitAsync(cancellationToken);
        try
        {
            var plants = await ReadAllAsync(cancellationToken);
            plants.Add(plant);
            await WriteAllAsync(plants, cancellationToken);

            return plant;
        }
        finally
        {
            _fileLock.Release();
        }
    }

    public async Task<bool> UpdateAsync(Plant plant, CancellationToken cancellationToken = default)
    {
        await _fileLock.WaitAsync(cancellationToken);
        try
        {
            var plants = await ReadAllAsync(cancellationToken);
            var index = plants.FindIndex(existingPlant => existingPlant.Id == plant.Id);
            if (index < 0)
            {
                return false;
            }

            plants[index] = plant;
            await WriteAllAsync(plants, cancellationToken);

            return true;
        }
        finally
        {
            _fileLock.Release();
        }
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _fileLock.WaitAsync(cancellationToken);
        try
        {
            var plants = await ReadAllAsync(cancellationToken);
            if (plants.RemoveAll(plant => plant.Id == id) == 0)
            {
                return false;
            }

            await WriteAllAsync(plants, cancellationToken);
            return true;
        }
        finally
        {
            _fileLock.Release();
        }
    }

    private async Task WriteAllAsync(List<Plant> plants, CancellationToken cancellationToken)
    {
        var directory = Path.GetDirectoryName(_filePath)
            ?? throw new InvalidOperationException("The plant data directory could not be determined.");
        Directory.CreateDirectory(directory);

        var json = JsonSerializer.Serialize(plants, JsonOptions);
        await File.WriteAllTextAsync(_filePath, json, cancellationToken);
    }

    private async Task<List<Plant>> ReadAllAsync(CancellationToken cancellationToken)
    {
        if (!File.Exists(_filePath))
        {
            return [];
        }

        if (new FileInfo(_filePath).Length == 0)
        {
            return [];
        }

        await using var stream = File.OpenRead(_filePath);
        return await JsonSerializer.DeserializeAsync<List<Plant>>(stream, JsonOptions, cancellationToken)
            ?? throw new InvalidDataException("The plant data file does not contain a valid plant list.");
    }
}
