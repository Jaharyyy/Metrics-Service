using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace PlasticHouseWebAPI.HealthChecks
{
    public class MemoryHealthCheck : IHealthCheck
    {
        public Task<HealthCheckResult> CheckHealthAsync(
            HealthCheckContext context,
            CancellationToken cancellationToken = default)
        {
            var memory = GC.GetTotalMemory(false) / 1024 / 1024;

            return Task.FromResult(
                memory > 800
                    ? HealthCheckResult.Unhealthy($"Memoria alta: {memory} MB")
                    : HealthCheckResult.Healthy($"Memoria OK: {memory} MB")
            );
        }
    }
}
