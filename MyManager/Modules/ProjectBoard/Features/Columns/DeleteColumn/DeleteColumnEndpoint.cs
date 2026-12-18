using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyManager.Attributes;
using MyManager.Common;
using MyManager.Http;
using MyManager.Modules.ProjectBoard.Domain.Errors;
using MyManager.Routing.Attributes;

namespace MyManager.Modules.ProjectBoard.Features.Columns.DeleteColumn;

using DeleteColumnResult = Results<NotFound<ProblemDetails>, Conflict<ProblemDetails>, NoContent>;

public static class DeleteColumnEndpoint
{
    [MapDelete("/api/project-board/boards/{boardId:int}/columns/{columnId:int}")]
    [WithTags("Columns")]
    [WithName("DeleteColumn")]
    [WithSummary("Delete a column from its board")]
    public static async Task<DeleteColumnResult> HandleEndpoint(
        [AsParameters] DeleteColumnRequest deleteColumnRequest,
        [AsParameters] DeleteColumnServices deleteColumnServices,
        HttpContext httpContext,
        CancellationToken ct = default) =>
        await deleteColumnServices.Handler.Handle(deleteColumnRequest, ct) switch
        {
            Left<DeleteColumnError>(ColumnNotFound columnNotFound) => TypedResults.NotFound(
                new ProblemDetails
                {
                    Title = "Column not deleted",
                    Detail = "Could not delete column. Column does not exist.",
                    Instance = httpContext.Request.Path.Value,
                }),
            Left<DeleteColumnError>(ColumnToDeleteHasCards columnToDeleteHasCards) => TypedResults.Conflict(
                new ProblemDetails
                {
                    Title = "Column not deleted",
                    Detail = "Could not delete column.  Column must be empty to be deleted.",
                    Instance = httpContext.Request.Path.Value,
                }),
            Right<Unit> => TypedResults.NoContent(),
        };
}

public sealed record DeleteColumnRequest([FromRoute] int BoardId, [FromRoute] int ColumnId);

public sealed record DeleteColumnResponse(int BoardId, int ColumnId, string Name, DateTimeOffset ModifiedAt);

[Union]
public readonly record struct DeleteColumnError : IUnion
{
    public DeleteColumnError(ColumnNotFound value) => Value = value;

    public DeleteColumnError(ColumnToDeleteHasCards value) => Value = value;

    public object Value { get; }
}

public readonly record struct DeleteColumnServices(
    IRequestHandler<DeleteColumnRequest, DeleteColumnError, Unit> Handler,
    ILogger<ProjectBoardModule> Logger);

[RegisterScoped]
public sealed class DeleteColumnHandler(ProjectBoardDbContext db)
    : IRequestHandler<DeleteColumnRequest, DeleteColumnError, Unit>
{
    public async Task<Either<DeleteColumnError, Unit>> Handle(
        DeleteColumnRequest request,
        CancellationToken ct = default)
    {
        var column = await db.Columns.FirstOrDefaultAsync(
            c => c.BoardId == request.BoardId && c.ColumnId == request.ColumnId,
            ct);

        if (column is null)
            return new DeleteColumnError(new ColumnNotFound());

        var cardsExist = await db.Cards.AnyAsync(
            c => c.ColumnId == request.ColumnId && c.BoardId == request.BoardId,
            ct);

        if (cardsExist)
            return new DeleteColumnError(new ColumnToDeleteHasCards());

        db.Columns.Remove(column);

        await db.SaveChangesAsync(ct);

        return Unit.Default;
        // return new DeleteColumnResponse(column.BoardId, column.ColumnId, column.Name, column.ModifiedAt);
    }
}