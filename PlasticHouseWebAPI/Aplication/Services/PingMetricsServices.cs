using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PlasticHouseWebAPI.WebAPI.MODEL.Models;
using PlasticHouseWebAPI.WebAPI.MODEL.Repositories;
using System;
using System.Diagnostics;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace PlasticHouseWebAPI.Application.Services
{
    public class PingMetricsSettings
    {
        public int IntervalSeconds { get; set; } = 10;
    }

    public class PingMetricsService : BackgroundService
    {
        private readonly ILogger<PingMetricsService> _logger;
        private readonly PingMetricsSettings _settings;
        private readonly IPingMetricsRepository _repository;
        private readonly HttpClient _httpClient;

        public PingMetricsService(
            ILogger<PingMetricsService> logger,
            IOptions<PingMetricsSettings> settings,
            IPingMetricsRepository repository)
        {
            _logger = logger;
            _settings = settings.Value;
            _repository = repository;
            _httpClient = new HttpClient();
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("PingMetricsService iniciado.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var stopwatch = Stopwatch.StartNew();

                    var response = await _httpClient.GetAsync("http://localhost:5059/health", stoppingToken);
                    stopwatch.Stop();

                    var metric = new PingMetric
                    {
                        ResponseTimeMs = stopwatch.Elapsed.TotalMilliseconds,
                        Status = response.IsSuccessStatusCode ? "OK" : "FAIL"
                    };

                    await _repository.AddAsync(metric);

                    _logger.LogInformation($"Ping registrado: {metric.ResponseTimeMs} ms, Status: {metric.Status}");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error en PingMetricsService");
                }

                await Task.Delay(TimeSpan.FromSeconds(_settings.IntervalSeconds), stoppingToken);
            }
        }
    }
}
