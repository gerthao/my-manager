using Microsoft.AspNetCore.Http.HttpResults;
using MyManager.Http;
using MyManager.Routing.Attributes;

namespace MyManager.Modules.ProjectBoard.Features.Columns.ListColumns;

using ListColumnsResult = Ok<List<ListColumnsResponse>>;

public static class ListColumnsEndpoint
{
    [MapGet("/api/project-board/boards/{boardId:int}/columns")]
    [WithName("ListColumns")]
    [WithTags("Columns")]
    [WithSummary("List columns for a board")]
    public static async Task<ListColumnsResult> HandleEndpoint(
        [AsParameters] ListColumnsRequest listColumnsRequest,
        IRequestHandler<ListColumnsQuery, List<ListColumnsResponse>> handler,
        CancellationToken ct = default)
    {
        var query = new ListColumnsQuery(listColumnsRequest.BoardId);
        var columnsResult = await handler.Handle(query, ct);

        return TypedResults.Ok(columnsResult);
    }
}
