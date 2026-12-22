using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using MyManager.Common;
using MyManager.Common.Extensions;
using MyManager.Routing.Attributes;

namespace MyManager.Modules.ProjectBoard.Features.Boards.DeleteBoard;

using DeleteBoardResult = Results<NotFound<ProblemDetails>, NoContent>;

public static class DeleteBoardEndpoint
{
    [MapDelete("/api/project-board/boards/{boardId:int}")]
    [WithName("DeleteBoard")]
    [WithSummary("Deletes an existing board")]
    [WithTags("Boards")]
    public static async Task<DeleteBoardResult> HandleEndpoint(
        [AsParameters] DeleteBoardRequest deleteBoardRequest,
        [AsParameters] DeleteBoardServices deleteBoardServices,
        HttpContext httpContext,
        CancellationToken ct = default) =>
        await deleteBoardServices.Handler.Handle(new DeleteBoardCommand(deleteBoardRequest.BoardId), ct) switch
        {
            None => new ProblemDetails
            {
                Type = "Board cannot be deleted",
                Detail = $"No board to be deleted.",
                Instance = httpContext.Request.Path.Value,
            }.Pipe(TypedResults.NotFound),
            Some<DeleteBoardResponse>(var cmd) => TypedResults.NoContent(),
        };
}
