namespace PlasticHouseWebAPI.Configuration
{
    public class MemoryMetricsSettings
    {
        public int CollectionIntervalSeconds { get; set; }
        public int WarningThresholdMB { get; set; }
        public int CriticalThresholdMB { get; set; }
    }
}
