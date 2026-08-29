namespace ProductionCalc.Core.Models
{
    public class ProductionReading
    {
        public string Timestamp { get; set; } = "";
        public string ChokeSize { get; set; } = "";
        public string ChokeWHP { get; set; } = "";
        public string ChokeWHT { get; set; } = "";
        public string ChokeFLP { get; set; } = "";
        public string ChokeCasing { get; set; } = "";
        public string ChokeArrival { get; set; } = "";
        public string ChokeBSW { get; set; } = "";
        public string ReservoirPressure { get; set; } = "";
        public string OilAPI { get; set; } = "";
        public string GasDP { get; set; } = "";
        public string GasDownstream { get; set; } = "";
        public string GasTemp { get; set; } = "";
        public string GasSG { get; set; } = "";
        public string GasMeterD { get; set; } = "";
        public string GasOrificeD { get; set; } = "";
        public string GasCO2 { get; set; } = "";
        public string GasN2 { get; set; } = "";
        public string GasH2S { get; set; } = "";
        public string GasUpstream { get; set; } = "";
        public string GasMW { get; set; } = "";
        public string GasZBase { get; set; } = "";
        public string GasZFlowing { get; set; } = "";
        public string GasFlowVol { get; set; } = "";
        public string GasQ { get; set; } = "";
        public string LiqMeterStart { get; set; } = "";
        public string LiqMeterEnd { get; set; } = "";
        public string LiqBSW { get; set; } = "";
        public string LiqShrinkage { get; set; } = "";
        public string LiqTimeFactor { get; set; } = "";
        public string LiqGrossVol { get; set; } = "";
        public string LiqBLPD { get; set; } = "";
        public string LiqBOPD { get; set; } = "";
        public string LiqBWPD { get; set; } = "";
        public string LiqMeterDifference { get; set; } = "";
    }
}