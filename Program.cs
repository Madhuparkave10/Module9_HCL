using Microsoft.Extensions.Logging;

var loggerFactory = LoggerFactory.Create(builder =>
{
    builder.AddConsole();
});

ILogger logger = loggerFactory.CreateLogger<Program>();

logger.LogInformation("Application started");
logger.LogWarning("This is a warning message");
logger.LogError("This is an error message");

Console.WriteLine("Logging completed");