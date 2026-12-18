using System.Diagnostics;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using MyManager.Common;
using MyManager.Common.Extensions;
using MyManager.Routing.Attributes;

namespace MyManager.Modules.ProjectBoard.Features.Boards.GetBoardBySlug;

using GetBoardBySlugResult = Results<NotFound<ProblemDetails>, Ok<GetBoardBySlugResponse>>;

public static class GetBoardBySlugEndpoint
{
    [MapGet("/api/project-board/boards/{boardId:int}-{slug}")]
    [WithName("GetBoardBySlug")]
    [WithSummary("Gets a board by slug and ID")]
    [WithTags("Boards")]
    public static async Task<GetBoardBySlugResult> HandleEndpoint(
        [AsParameters] GetBoardBySlugRequest getBoardBySlugRequest,
        [AsParameters] GetBoardBySlugServices getBoardBySlugServices,
        CancellationToken ct = default) =>
        await getBoardBySlugServices.Handler.Handle(
                new GetBoardBySlugQuery(getBoardBySlugRequest.BoardId, getBoardBySlugRequest.Slug),
                ct) switch
            {
                None => new ProblemDetails
                {
                    Title = "Board not found",
                    Detail = $"Could not find board with slug {getBoardBySlugRequest.Slug}",
                    Instance =
                        $"/api/project-board/boards/{getBoardBySlugRequest.Slug}-{getBoardBySlugRequest.BoardId}",
                    Extensions = { ["traceId"] = Activity.Current?.Id, },
                }.Pipe(TypedResults.NotFound),
                Some<GetBoardBySlugResponse>(var r) => r.Pipe(TypedResults.Ok),
            };
}