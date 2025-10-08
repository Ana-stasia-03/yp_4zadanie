namespace CleanPlanet.Domain.Logging;

public interface ILogWriter
{
    Task WriteAsync(string user, string action, string details);
}
