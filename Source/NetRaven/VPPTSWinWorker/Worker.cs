using static VPPTSWinXWorker.Responses;

namespace VPPTSWinXWorker
{

    public class Worker(ILogger<Worker> logger) : BackgroundService
    {
        protected override Task ExecuteAsync(CancellationToken stoppingToken) =>
            Task.WhenAll(HeartbeatAsync(stoppingToken), PipeLoopAsync(stoppingToken));

        private async Task HeartbeatAsync(CancellationToken Token)
        {
            while (!Token.IsCancellationRequested)
            {
                logger.LogInformation(FormatLogMessage("ALIVE", LogType.Info));
                await Task.Delay(7500, Token);
            }
        }

        private async Task PipeLoopAsync(CancellationToken Token)
        {
            var Handling = new AsyncHandling();
            while (!Token.IsCancellationRequested)
            {
                try { await Handling.InitPipeAsync(Token, logger); }
                catch (Exception ex) when (ex is IOException or TimeoutException)
                {
                    logger.LogWarning(FormatLogMessage($"PIPE > ? TimeoutOrIO : {ex.Message}", LogType.Warn));
                    await Task.Delay(1000, Token);
                }
            }
        }
    }
}

