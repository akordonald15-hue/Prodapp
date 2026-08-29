using Microsoft.ML.Data;

namespace ProductionCalc.ML.Models;

public sealed class ProductionModelInput
{
    public string Date { get; set; } = "";
    public string RecordId { get; set; } = "";
    public float GrossOilProductionBopd { get; set; }
    public float GrossOilProductionLag1 { get; set; }
    public float GrossOilProductionLag7 { get; set; }
    public float GrossOilProductionLag30 { get; set; }
    public float RollingMean7 { get; set; }
    public float RollingMean30 { get; set; }
    public float DayOfYear { get; set; }
    public float Label { get; set; }
}

public sealed class ProductionPrediction
{
    [ColumnName("Score")]
    public float PredictedGrossOilProductionBopd { get; set; }
}

public sealed class ScoredProductionRow
{
    public float Label { get; set; }
    [ColumnName("Score")]
    public float Score { get; set; }
}

public sealed record DatedPredictionResult(
    DateTime Date, float Actual, float Predicted, float Residual, float AbsoluteError,
    float? PercentageError, float BaselinePrediction, float BaselineAbsoluteError);

public sealed record ModelEvaluationResult(
    double Mae, double Rmse, double RSquared, double Wape, double DirectionalAccuracy,
    double Bias, double MeanActual, double MeanPredicted, double MedianAbsoluteError,
    double MaximumAbsoluteError, int RowCount, int NegativePredictionCount);

public sealed record ModelConfiguration(
    string Name, string Algorithm, IReadOnlyList<string> Features,
    IReadOnlyDictionary<string, object> Hyperparameters);

public sealed record TrainingRunSummary(
    ModelConfiguration Configuration, ModelEvaluationResult TrainingMetrics,
    ModelEvaluationResult ValidationMetrics, double TrainingDurationSeconds,
    long ModelSizeBytes, bool PossibleOverfitting);

public sealed record ProductionForecastResult(
    float PredictedGrossOilProductionBopd, float CurrentGrossOilProductionBopd,
    float ExpectedChangeBopd, float? ExpectedChangePercent, string Trend,
    string ModelVersion, DateTime PredictionDate, IReadOnlyList<string> Warnings);

public sealed record ProductionHistoryRecord(DateTime Date, float GrossOilProductionBopd);

public static class FeatureSets
{
    public static readonly IReadOnlyList<string> Minimal = Array.AsReadOnly(new[]
    {
        nameof(ProductionModelInput.GrossOilProductionBopd),
        nameof(ProductionModelInput.GrossOilProductionLag1),
        nameof(ProductionModelInput.GrossOilProductionLag7),
        nameof(ProductionModelInput.GrossOilProductionLag30),
        nameof(ProductionModelInput.RollingMean7),
        nameof(ProductionModelInput.RollingMean30),
        nameof(ProductionModelInput.DayOfYear)
    });
}

