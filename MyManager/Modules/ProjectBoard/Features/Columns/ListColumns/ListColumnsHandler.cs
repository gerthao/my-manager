using Microsoft.EntityFrameworkCore;
using MyManager.Attributes;
using MyManager.Http;

namespace MyManager.Modules.ProjectBoard.Features.Columns.ListColumns;

[RegisterScoped]
public sealed class ListColumnsHandler(ProjectBoardDbContext db) : IRequestHandler<ListColumnsQuery, List<ListColumnsResponse>>
{
    public async Task<List<ListColumnsResponse>> Handle(ListColumnsQuery query,
        CancellationToken ct = default)
    {
        var columns = await db.Columns
            .Where(c => c.BoardId == query.BoardId)
            .Select(c => new ListColumnsResponse(c.BoardId, c.ColumnId, c.Name, c.Position))
            .ToListAsync(ct);

        return columns;
    }
}
