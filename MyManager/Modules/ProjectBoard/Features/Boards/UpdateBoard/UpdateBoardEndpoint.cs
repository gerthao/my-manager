using System.Diagnostics;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using MyManager.Common;
using MyManager.Common.Extensions;
using MyManager.Modules.ProjectBoard.Domain.Errors;
using MyManager.Routing.Attributes;

namespace MyManager.Modules.ProjectBoard.Features.Boards.UpdateBoard;

using UpdateBoardResult = Results<BadRequest<ValidationProblemDetails>, NotFound<ProblemDetails>, NoContent, Ok<UpdateBoardResponse>>;

public static class UpdateBoardEndpoint
{
    [MapPatch("/api/project-board/boards/{boardId:int}")]
    [WithTags("Boards")]
    [WithName("UpdateBoard")]
    [WithSummary("Updates an existing board")]
    public static async Task<UpdateBoardResult> HandleEndpoint(
        [AsParameters] UpdateBoardRequest updateBoardRequest,
        [AsParameters] UpdateBoardServices updateBoardServices,
        HttpContext httpContext,
        CancellationToken ct = default) =>
        updateBoardServices.Validator.Validate(updateBoardRequest) switch
        {
            Invalid<ValidationError>(var validationErrors) => validationErrors.AsValidationProblem(
                    title: "Board could not be updated",
                    detail: $"Could not update board with id {updateBoardRequest.BoardId}. Request is invalid.",
                    instance: httpContext.Request.Path.Value,
                    extensions: new Dictionary<string, object?>
                    {
                        ["traceId"] = Activity.Current?.Id,
                    })
                .Pipe(TypedResults.BadRequest),
            Valid<UpdateBoardCommand>(var command) => await updateBoardServices.Handler.Handle(command, ct) switch
            {
                Left<UpdateBoardError>(BoardNotFound boardNotFound) => new ProblemDetails
                {
                    Title = "Board could not be updated",
                    Detail = $"Could not update board with id {updateBoardRequest.BoardId}. Board does not exist.",
                    Instance = httpContext.Request.Path.Value,
                    Extensions =
                    {
                        ["traceId"] = Activity.Current?.Id,
                    },
                }.Pipe(TypedResults.NotFound),
                Left<UpdateBoardError>(BoardUnchanged boardUnchanged) => TypedResults.NoContent(),
                Right<UpdateBoardResponse>(var updated) => updated.Tap(u => UpdateBoardLogs.LogUpdated(updateBoardServices.Logger, u.BoardId, u.Slug))
                    .Pipe(TypedResults.Ok),
            },
        };
}
