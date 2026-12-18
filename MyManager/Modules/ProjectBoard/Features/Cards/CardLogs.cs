namespace MyManager.Modules.ProjectBoard.Features.Cards;

public static partial class CardLogs
{
    [LoggerMessage(
        EventId = 1001,
        Level = LogLevel.Information,
        EventName = "Card.Created",
        Message = "Card {CardId} created in board {BoardId}")]
    public static partial void LogCardCreated(ILogger<ProjectBoardModule> logger, int boardId, int cardId);

    [LoggerMessage(
        EventId = 1002,
        Level = LogLevel.Information,
        EventName = "Card.Updated",
        Message = "Card {CardId} \"{CardName}\" updated in board {BoardId}")]
    public static partial void LogCardUpdated(
        ILogger<ProjectBoardModule> logger,
        int boardId,
        int cardId,
        string cardName);

    [LoggerMessage(
        EventId = 1003,
        Level = LogLevel.Information,
        EventName = "Card.Moved",
        Message =
            "Card {CardId} \"{CardName}\" moved from column {ColumnId} to column {TargetColumnId} in board {BoardId}")]
    public static partial void LogCardMoved(
        ILogger<ProjectBoardModule> logger,
        int boardId,
        int columnId,
        int cardId,
        string cardName,
        int targetColumnId);

    [LoggerMessage(
        EventId = 1004,
        Level = LogLevel.Information,
        EventName = "Card.Deleted",
        Message = "Card {CardId} \"{CardName}\" deleted from board {boardId}")]
    public static partial void LogCardDeleted(
        ILogger<ProjectBoardModule> logger,
        int boardId,
        int cardId,
        string cardName);
}