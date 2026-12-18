namespace MyManager.Modules.ProjectBoard.Features.Boards;

public static partial class BoardLogs
{
    [LoggerMessage(Level = LogLevel.Information, Message = "Board {Id} - {Slug} has been created")]
    public static partial void LogCreated(ILogger<ProjectBoardModule> logger, int id, string slug);

    [LoggerMessage(Level = LogLevel.Information, Message = "Board {Id} - {Slug} has been updated")]
    public static partial void LogUpdated(ILogger<ProjectBoardModule> logger, int id, string slug);

    [LoggerMessage(Level = LogLevel.Information, Message = "Board {Id} - {Slug} has been deleted")]
    public static partial void LogDeleted(ILogger<ProjectBoardModule> logger, int id, string slug);
}
