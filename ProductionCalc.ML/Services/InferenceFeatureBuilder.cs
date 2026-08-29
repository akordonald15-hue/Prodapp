using  ProductionCalc.ML.Models;

namespace ProductionCalc.ML.Services;

public static class InferenceFeatureBuilder
{
    public static ProductionModelInput Build(IReadOnlyList<ProductionHistoryRecord> history)
    {
        if (history.Count < 31) throw new ArgumentException("At least 31 consecutive calendar days are required.");
        var ordered = history.OrderBy(x => x.Date).ToArray();
        if (!history.SequenceEqual(ordered)) throw new ArgumentException("History must be chronological.");
        for (var i = 1; i < ordered.Length; i++)
            if ((ordered[i].Date.Date - ordered[i - 1].Date.Date).Days != 1)
                throw new ArgumentException($"Calendar gap detected before {ordered[i].Date:yyyy-MM-dd}.");
        if (ordered.Any(x => !float.IsFinite(x.GrossOilProductionBopd)))
            throw new ArgumentException("History contains a non-finite production value.");
        var t = ordered[^1];
        // Python rolling features on row t use production through t-1.
        var prior = ordered[..^1];
        return new ProductionModelInput
        {
            Date = t.Date.ToString("yyyy-MM-dd"),
            RecordId = $"CPF-{t.Date:yyyyMMdd}",
            GrossOilProductionBopd = t.GrossOilProductionBopd,
            GrossOilProductionLag1 = prior[^1].GrossOilProductionBopd,
            GrossOilProductionLag7 = ordered[^8].GrossOilProductionBopd,
            GrossOilProductionLag30 = ordered[^31].GrossOilProductionBopd,
            RollingMean7 = prior[^7..].Average(x => x.GrossOilProductionBopd),
            RollingMean30 = prior[^30..].Average(x => x.GrossOilProductionBopd),
            DayOfYear = t.Date.DayOfYear
        };
    }
}

