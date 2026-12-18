using Microsoft.EntityFrameworkCore;
using MyManager.Attributes;
using MyManager.Common;
using MyManager.Common.Extensions;
using MyManager.Http;
using MyManager.Modules.ProjectBoard.Domain.Errors;

namespace MyManager.Modules.ProjectBoard.Features.Columns.GetColumnById;

[RegisterScoped]
public sealed class GetColumnByIdHandler(ProjectBoardDbContext db)
    : IRequestHandler<GetColumnByIdRequest, ColumnNotFound, GetColumnByIdResponse>
{
    public async Task<Either<ColumnNotFound, GetColumnByIdResponse>> Handle(
        GetColumnByIdRequest request,
        CancellationToken ct = default)
    {
        var column = await db.Columns.Where(c => c.ColumnId == request.ColumnId && c.BoardId == request.BoardId)
            .Select(c => new GetColumnByIdResponse(c.ColumnId, c.BoardId, c.Name, c.ModifiedAt))
            .FirstOptionAsync(ct);

        return column.ToRight(() => new ColumnNotFound(
            request.ColumnId,
            request.BoardId,
            $"Unable to find column with id {request.ColumnId} for board id {request.BoardId}"));
    }
}