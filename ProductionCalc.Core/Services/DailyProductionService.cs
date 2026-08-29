using ProductionCalc.Core.Models;

namespace ProductionCalc.Core.Services
{
    public class DailyProductionService
    {
        private readonly ProductionReadingService _readingService;

        public DailyProductionService()
        {
            _readingService = new ProductionReadingService();
        }

        public List<DailyProductionRecord> GetDailyProductionHistory()
        {
            var readings = _readingService.GetAllReadings();

            var daily = readings
                .Where(r =>
                    DateTime.TryParse(r.Timestamp, out _) &&
                    double.TryParse(r.LiqBOPD, out _))
                .GroupBy(r => DateTime.Parse(r.Timestamp).Date)
                .Select(group =>
                {
                    var validValues = group
                        .Where(r => double.TryParse(r.LiqBOPD, out _))
                        .Select(r => double.Parse(r.LiqBOPD))
                        .ToList();

                    return new DailyProductionRecord
                    {
                        Date = group.Key,
                        GrossOilProductionBopd = validValues.Any()
                            ? validValues.Average()
                            : 0
                    };
                })
                .OrderBy(x => x.Date)
                .ToList();

            return daily;
        }

        public List<DailyProductionRecord> GetLatestConsecutiveDays(int days = 31)
        {
            var history = GetDailyProductionHistory();

            if (history.Count < days)
                return new List<DailyProductionRecord>();

            for (int end = history.Count - 1; end >= days - 1; end--)
            {
                var candidate = history
                    .Skip(end - days + 1)
                    .Take(days)
                    .ToList();

                bool consecutive = true;

                for (int i = 1; i < candidate.Count; i++)
                {
                    if ((candidate[i].Date - candidate[i - 1].Date).Days != 1)
                    {
                        consecutive = false;
                        break;
                    }
                }

                if (consecutive)
                    return candidate;
            }

            return new List<DailyProductionRecord>();
        }
    }

    public class DailyProductionRecord
    {
        public DateTime Date { get; set; }

        public double GrossOilProductionBopd { get; set; }
    }
}