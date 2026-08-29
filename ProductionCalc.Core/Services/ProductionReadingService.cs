using ProductionCalc.Core.Models;
using System.Text.Json;

namespace ProductionCalc.Core.Services
{
    public class ProductionReadingService
    {
        private readonly string _storagePath;

        public ProductionReadingService()
        {
            var folder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                "ProductionCalc");

            Directory.CreateDirectory(folder);

            _storagePath = Path.Combine(folder, "production_readings.json");
        }

        public List<ProductionReading> GetAllReadings()
        {
            if (!File.Exists(_storagePath))
                return new List<ProductionReading>();

            var json = File.ReadAllText(_storagePath);

            if (string.IsNullOrWhiteSpace(json))
                return new List<ProductionReading>();

            return JsonSerializer.Deserialize<List<ProductionReading>>(json)
                   ?? new List<ProductionReading>();
        }

        public void SaveReading(ProductionReading reading)
        {
            var readings = GetAllReadings();

            readings.Add(reading);

            var json = JsonSerializer.Serialize(
                readings,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

            File.WriteAllText(_storagePath, json);
        }
    }
}