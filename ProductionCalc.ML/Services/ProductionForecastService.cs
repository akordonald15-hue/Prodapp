using System.Text.Json;
using Microsoft.ML;
using ProductionCalc.ML.Models;

namespace ProductionCalc.ML.Services;

public interface IProductionForecastService
{
    ProductionForecastResult Predict(ProductionModelInput input, DateTime predictionDate);
    JsonDocument Metadata { get; }
}

public sealed class ProductionForecastService : IProductionForecastService, IDisposable
{
    private readonly MLContext _ml = new(seed: 42);
    private readonly ITransformer _model;
    private readonly object _gate = new();
    private readonly PredictionEngine<ProductionModelInput, ProductionPrediction> _engine;
    private readonly string _version;
    public JsonDocument Metadata { get; }
    public const float StableThresholdPercent = 2f;

    public ProductionForecastService(string modelPath, string metadataPath)
    {
        _model = _ml.Model.Load(modelPath, out _);
        _engine = _ml.Model.CreatePredictionEngine<ProductionModelInput, ProductionPrediction>(_model);
        Metadata = JsonDocument.Parse(File.ReadAllText(metadataPath));
        _version = Metadata.RootElement.GetProperty("modelVersion").GetString() ?? "unknown";
    }

    public ProductionForecastResult Predict(ProductionModelInput input, DateTime predictionDate)
    {
        Validate(input);
        ProductionPrediction prediction;
        lock (_gate) prediction = _engine.Predict(input);
        if (!float.IsFinite(prediction.PredictedGrossOilProductionBopd))
            throw new InvalidOperationException("Model returned a non-finite prediction.");
        var change = prediction.PredictedGrossOilProductionBopd - input.GrossOilProductionBopd;
        float? pct = input.GrossOilProductionBopd == 0 ? null : change / input.GrossOilProductionBopd * 100;
        var trend = pct is null ? (change == 0 ? "Stable" : change > 0 ? "Increasing" : "Declining")
            : Math.Abs(pct.Value) <= StableThresholdPercent ? "Stable"
            : pct.Value > 0 ? "Increasing" : "Declining";
        var warnings = prediction.PredictedGrossOilProductionBopd < 0
            ? new[] { "Model produced a negative forecast; value was not clamped." } : Array.Empty<string>();
        return new(prediction.PredictedGrossOilProductionBopd, input.GrossOilProductionBopd,
            change, pct, trend, _version, predictionDate, warnings);
    }

    private static void Validate(ProductionModelInput x)
    {
        foreach (var value in new[] { x.GrossOilProductionBopd, x.GrossOilProductionLag1,
            x.GrossOilProductionLag7, x.GrossOilProductionLag30, x.RollingMean7, x.RollingMean30, x.DayOfYear })
            if (!float.IsFinite(value)) throw new ArgumentException("All model inputs must be finite.");
        if (x.DayOfYear is < 1 or > 366) throw new ArgumentOutOfRangeException(nameof(x.DayOfYear));
    }

    public void Dispose()
    {
        _engine.Dispose();
        Metadata.Dispose();
    }
}

