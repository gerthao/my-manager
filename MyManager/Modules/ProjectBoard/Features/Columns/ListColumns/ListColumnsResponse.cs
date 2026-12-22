namespace MyManager.Modules.ProjectBoard.Features.Columns.ListColumns;

public record ListColumnsResponse(int BoardId, int ColumnId, string Name, int Position);
