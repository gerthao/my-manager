using System.Diagnostics;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using MyManager.Common;
using MyManager.Common.Extensions;
using MyManager.Modules.ProjectBoard.Domain.Errors;
using MyManager.Routing.Attributes;

namespace MyManager.Modules.ProjectBoard.Features.Columns.GetColumnById;

using GetColumnByIdResult = Results<NotFound<ProblemDetails>, Ok<GetColumnByIdResponse>>;

public static class GetColumnByIdEndpoint
{
    [MapGet("/api/project-board/boards/{boardId:int}/columns/{columnId:int}")]
    [WithName("GetColumnById")]
    [WithTags("Columns")]
    [WithSummary("Get a column by its ID.")]
    public static async Task<GetColumnByIdResult> HandleEndpoint(
        [AsParameters] GetColumnByIdRequest getColumnByIdRequest,
        [AsParameters] GetColumnByIdServices getColumnByIdServices,
        CancellationToken ct = default) =>
        await getColumnByIdServices.Handler.Handle(getColumnByIdRequest, ct) switch
        {
            Left<ColumnNotFound>(var columnNotFound) => new ProblemDetails
            {
                Title = "Column not found",
                Detail = columnNotFound.Description,
                Instance = $"/api/project-board/boards/{getColumnByIdRequest.BoardId}/columns/{getColumnByIdRequest.ColumnId}",
                Extensions = new Dictionary<string, object?>
                {
                    ["traceId"] = Activity.Current?.Id,
                },
            }.Pipe(TypedResults.NotFound),
            Right<GetColumnByIdResponse> (var response) => response.Pipe(TypedResults.Ok),
        };
}
