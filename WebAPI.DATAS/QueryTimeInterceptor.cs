using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace WebAPI.DATAS
{
    public class QueryTimeInterceptor : DbCommandInterceptor
    {
        private readonly ILogger<QueryTimeInterceptor> _logger;
        private const long SLOW_QUERY_THRESHOLD_MS = 100; // Umbral de consulta lenta

        public QueryTimeInterceptor(ILogger<QueryTimeInterceptor> logger)
        {
            _logger = logger;
        }

        // 1. ReaderExecuting: No hace nada, ya que la duración se calcula automáticamente.
        public override InterceptionResult<DbDataReader> ReaderExecuting(
            DbCommand command,
            CommandEventData eventData,
            InterceptionResult<DbDataReader> result)
        {
            return result;
        }

        // 2. ReaderExecutedAsync: Aquí capturamos la duración.
        public override ValueTask<DbDataReader> ReaderExecutedAsync(
            DbCommand command,
            CommandExecutedEventData eventData, // <-- Este objeto ya contiene el tiempo.
            DbDataReader result,
            CancellationToken cancellationToken = default)
        {
            // OBTENER DURACIÓN: Usamos la propiedad Duration del evento de datos
            var elapsedMs = eventData.Duration.TotalMilliseconds;

            // MÉTRICA DE TIEMPO DE BASE DE DATOS
            _logger.LogInformation(
                "DB Metric: Query Executed. Duration: {DurationMs}ms, Command: {CommandText}",
                elapsedMs, command.CommandText.Replace(Environment.NewLine, " "));

            // MÉTRICA DE CONSULTAS LENTAS
            if (elapsedMs > SLOW_QUERY_THRESHOLD_MS)
            {
                _logger.LogWarning(
                    "DB Metric: SLOW QUERY Detected! Duration: {DurationMs}ms, Command: {CommandText}",
                    elapsedMs, command.CommandText.Replace(Environment.NewLine, " "));
            }

            return new ValueTask<DbDataReader>(result);
        }
    }

}

