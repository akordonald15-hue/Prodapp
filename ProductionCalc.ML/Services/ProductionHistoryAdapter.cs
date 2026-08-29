using Microsoft.VisualBasic.FileIO;
using ProductionCalc.Core.Services;
using ProductionCalc.ML.Models;
using System.Globalization;

namespace ProductionCalc.ML.Services
{
    public class ProductionHistoryAdapter
    {
        private readonly DailyProductionService _dailyProductionService;

        public ProductionHistoryAdapter()
        {
            _dailyProductionService = new DailyProductionService();
        }

        // Existing method:
        // Uses production history accumulated by the desktop application.
        public List<ProductionHistoryRecord> GetLatestHistory(int days = 31)
        {
            var dailyHistory =
                _dailyProductionService.GetLatestConsecutiveDays(days);

            return dailyHistory
                .Select(x => new ProductionHistoryRecord(
                    x.Date,
                    (float)x.GrossOilProductionBopd))
                .ToList();
        }

        // New method:
        // Uses the historical daily dataset included with the application.
        public List<ProductionHistoryRecord> GetLatestHistoryFromCsv(
            string csvPath,
            int days = 31)
        {
            if (!File.Exists(csvPath))
            {
                throw new FileNotFoundException(
                    "Historical production dataset was not found.",
                    csvPath);
            }

            var allRecords = new List<ProductionHistoryRecord>();

            using var parser = new TextFieldParser(csvPath);

            parser.TextFieldType = FieldType.Delimited;
            parser.SetDelimiters(",");
            parser.HasFieldsEnclosedInQuotes = true;

            if (parser.EndOfData)
                return allRecords;

            // Read headers
            string[]? headers = parser.ReadFields();

            if (headers == null)
                throw new InvalidOperationException(
                    "Historical production CSV does not contain a header row.");

            int dateIndex = Array.FindIndex(
                headers,
                h => h.Trim().Equals(
                    "Date",
                    StringComparison.OrdinalIgnoreCase));

            int bopdIndex = Array.FindIndex(
                headers,
                h => h.Trim().Equals(
                    "GrossOilProductionBopd",
                    StringComparison.OrdinalIgnoreCase));

            if (dateIndex < 0)
                throw new InvalidOperationException(
                    "Date column was not found in historical production CSV.");

            if (bopdIndex < 0)
                throw new InvalidOperationException(
                    "GrossOilProductionBopd column was not found in historical production CSV.");

            while (!parser.EndOfData)
            {
                string[]? fields;

                try
                {
                    fields = parser.ReadFields();
                }
                catch
                {
                    continue;
                }

                if (fields == null)
                    continue;

                if (dateIndex >= fields.Length ||
                    bopdIndex >= fields.Length)
                    continue;

                if (!DateTime.TryParse(
                        fields[dateIndex],
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out DateTime date))
                {
                    continue;
                }

                if (!float.TryParse(
                        fields[bopdIndex],
                        NumberStyles.Float,
                        CultureInfo.InvariantCulture,
                        out float bopd))
                {
                    continue;
                }

                if (!float.IsFinite(bopd) || bopd < 0)
                    continue;

                allRecords.Add(
                    new ProductionHistoryRecord(
                        date.Date,
                        bopd));
            }

            // Remove duplicate dates and sort chronologically.
            var ordered = allRecords
                .GroupBy(x => x.Date.Date)
                .Select(g => g.Last())
                .OrderBy(x => x.Date)
                .ToList();

            if (ordered.Count < days)
                return new List<ProductionHistoryRecord>();

            // Search backwards for the latest valid consecutive window.
            for (int end = ordered.Count - 1;
                 end >= days - 1;
                 end--)
            {
                var candidate = ordered
                    .Skip(end - days + 1)
                    .Take(days)
                    .ToList();

                bool consecutive = true;

                for (int i = 1; i < candidate.Count; i++)
                {
                    if ((candidate[i].Date.Date -
                         candidate[i - 1].Date.Date).Days != 1)
                    {
                        consecutive = false;
                        break;
                    }
                }

                if (consecutive)
                    return candidate;
            }

            return new List<ProductionHistoryRecord>();
        }
    }
}