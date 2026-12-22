using Microsoft.AspNetCore.Http.HttpResults;
using MyManager.Routing.Attributes;

namespace MyManager.Modules.ProjectBoard.Features.Boards.ListBoards;

using ListBoardsResult = Ok<List<ListBoardsResponse>>;

public static class ListBoardsEndpoint
{
    [MapGet("/api/project-board/boards")]
    [WithName("ListBoards")]
    [WithSummary("List boards")]
    [WithTags("Boards")]
    public static async Task<ListBoardsResult> HandleEndpoint(
        [AsParameters] ListBoardsRequest listBoardsRequest,
        [AsParameters] ListBoardsServices listBoardsServices,
        CancellationToken ct = default) =>
        TypedResults.Ok(await listBoardsServices.Handler.Handle(new ListBoardsQuery(listBoardsRequest.Name), ct));
}
