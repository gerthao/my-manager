namespace MyManager.Modules.ProjectBoard.Features.Columns;

public static partial class ColumnLogs
{
    [LoggerMessage(
        EventId = 1001,
        Level = LogLevel.Information,
        EventName = "Column.Created",
        Message = "Column {ColumnId} \"{Name}\" created in board {BoardId}")]
    public static partial void LogColumnCreated(
        ILogger<ProjectBoardModule> logger,
        int boardId,
        int columnId,
        string name);

    [LoggerMessage(
        EventId = 1002,
        Level = LogLevel.Information,
        EventName = "Column.Updated",
        Message = "Column {ColumnId} \"{Name}\" updated in board {BoardId}")]
    public static partial void LogColumnUpdated(
        ILogger<ProjectBoardModule> logger,
        int boardId,
        int columnId,
        string name);

    [LoggerMessage(
        EventId = 1003,
        Level = LogLevel.Information,
        EventName = "Column.Moved",
        Message = "Column {ColumnId} \"{Name}\" moved in board {BoardId}")]
    public static partial void LogColumnMoved(
        ILogger<ProjectBoardModule> logger,
        int boardId,
        int columnId,
        string name);

    [LoggerMessage(
        EventId = 1004,
        Level = LogLevel.Information,
        EventName = "Column.Deleted",
        Message = "Column {ColumnId} \"{Name}\" deleted from board {BoardId}")]
    public static partial void LogColumnDeleted(
        ILogger<ProjectBoardModule> logger,
        int boardId,
        int columnId,
        string name);
}