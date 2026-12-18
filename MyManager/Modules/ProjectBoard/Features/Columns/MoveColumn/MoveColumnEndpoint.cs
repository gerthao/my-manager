using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyManager.Attributes;
using MyManager.Common;
using MyManager.Http;
using MyManager.Modules.ProjectBoard.Domain.Errors;
using MyManager.Routing.Attributes;

namespace MyManager.Modules.ProjectBoard.Features.Columns.MoveColumn;

using MoveColumnEndpointResult = Results<NotFound<ProblemDetails>, NoContent>;

public static class MoveColumnEndpoint
{
    [MapPost("/api/project-board/boards/{boardId:int}/columns/{columnId:int}/move")]
    [WithName("MoveColumn")]
    [WithSummary("Move a column to a different position within a project board")]
    [WithTags("Columns")]
    public static async Task<MoveColumnEndpointResult> HandleEndpoint(
        [AsParameters] MoveColumnRequest moveColumnRequest,
        [AsParameters] MoveColumnServices moveColumnServices,
        HttpContext httpContext,
        CancellationToken ct = default)
    {
        var command = new MoveColumnCommand(
            moveColumnRequest.BoardId,
            moveColumnRequest.ColumnId,
            moveColumnRequest.Body.Position);

        return await moveColumnServices.CommandHandler.Handle(command, ct) switch
        {
            Left<ColumnNotFound>(var columnNotFound) => TypedResults.NotFound(
                new ProblemDetails
                {
                    Title = "Card could not be moved.",
                    Detail = "Could not move card. Card does not exist.",
                    Instance = httpContext.Request.Path.Value,
                }),
            Right<Unit> => TypedResults.NoContent(),
        };
    }
}

public readonly record struct MoveColumnServices(
    IRequestHandler<MoveColumnCommand, ColumnNotFound, Unit> CommandHandler,
    ILogger<ProjectBoardModule> Logger);

public sealed record MoveColumnRequest(int BoardId, int ColumnId, [FromBody] MoveColumnRequestBody Body);

public sealed record MoveColumnRequestBody(int Position);

public sealed record MoveColumnCommand(int BoardId, int ColumnId, int TargetPosition);
// public union MoveColumnError(ColumnNotFound, ColumnNotMoved);

[RegisterScoped]
public sealed class MoveColumnCommandHandler(ProjectBoardDbContext db)
    : IRequestHandler<MoveColumnCommand, ColumnNotFound, Unit>
{
    public async Task<Either<ColumnNotFound, Unit>> Handle(MoveColumnCommand command, CancellationToken ct = default)
    {
        var columns = await db.Columns.Where(c => c.BoardId == command.BoardId)
            .OrderBy(c => c.Position)
            .ToListAsync(ct);

        var columnToMove = columns.FirstOrDefault(c => c.ColumnId == command.ColumnId);

        if (columnToMove is null)
            return new ColumnNotFound(command.ColumnId, command.BoardId);

        var target = Math.Clamp(command.TargetPosition, 0, columns.Count - 1);

        // if (target == command.TargetPosition)
        //     return new MoveColumnError(new ColumnNotMoved(command.ColumnId, command.BoardId));

        columns.Remove(columnToMove);
        columns.Insert(target, columnToMove);

        for (var i = 0; i < columns.Count; i++)
            columns[i].Position = i;

        await db.SaveChangesAsync(ct);

        return Unit.Default;
        // return columns
        //     .Select(c => new ListColumnsResponse(c.BoardId, c.ColumnId, c.Name, c.Position))
        //     .ToList();
    }
}