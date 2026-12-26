using NLog;

public static class LoggerHelper
{
    private static readonly Logger logger =
        LogManager.GetCurrentClassLogger();

    public static void Info(string message)
    {
        logger.Info(message);
    }

    public static void Error(string message)
    {
        logger.Error(message);
    }

    public static void Warn(string message)
    {
        logger.Warn(message);
    }
}