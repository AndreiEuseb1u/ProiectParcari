using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

using System.Text.Json;

namespace ProiectParcari.Infrastructure.Persistence
{
    public sealed class JsonFileStorage
    {
        private readonly ILogger<JsonFileStorage> _logger;

        public JsonFileStorage(ILogger<JsonFileStorage> logger)
        {
            _logger = logger;
        }

        public List<T> Load<T>(string filePath)
        {
            try
            {
                if (!File.Exists(filePath))
                {
                    _logger.LogWarning("Fisierul nu exista: {FilePath}", filePath);
                    return new List<T>();
                }

                var json = File.ReadAllText(filePath);
                var data = JsonSerializer.Deserialize<List<T>>(json);
                _logger.LogInformation("Date incarcate din: {FilePath}, Numar de elemente: {Count}", filePath, data?.Count ?? 0);
                return data ?? new List<T>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Eroare la incarcarea datelor din: {FilePath}", filePath);
                return new List<T>();
            }
        }

        public void Save<T>(string filePath, List<T> data)
        {
            try
            {
                var json = JsonSerializer.Serialize(data, new JsonSerializerOptions
                {
                    WriteIndented = true
                });
                File.WriteAllText(filePath, json);
                _logger.LogInformation("Date salvate in: {FilePath}, Numar de elemente: {Count}", filePath, data.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Eroare la salvarea datelor in: {FilePath}", filePath);
            }
        }
    }
}