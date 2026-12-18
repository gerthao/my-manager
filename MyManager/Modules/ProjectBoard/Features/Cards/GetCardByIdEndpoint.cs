using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyManager.Attributes;
using MyManager.Common;
using MyManager.Common.Extensions;
using MyManager.Http;
using MyManager.Routing.Attributes;

namespace MyManager.Modules.ProjectBoard.Features.Cards;

using GetCardByIdResult = Results<NotFound<ProblemDetails>, Ok<GetCardByIdResponse>>;

public static class GetCardByIdEndpoint
{
    [MapGet("/api/project-board/boards/{boardId:int}/cards/{cardId:int}")]
    [WithTags("Cards")]
    [WithName("GetCard")]
    [WithSummary("Get a card from a board by ID.")]
    public static async Task<GetCardByIdResult> HandleEndpoint(
        [AsParameters] GetCardByIdRequest getCardByIdRequest,
        [AsParameters] GetCardByIdServices getCardByIdServices,
        HttpContext httpContext,
        CancellationToken ct = default) =>
        await getCardByIdServices.Handler.Handle(getCardByIdRequest, ct) switch
        {
            None => new ProblemDetails
            {
                Title = "Card not found",
                Detail = "Could not find card.",
                Instance = httpContext.Request.Path.Value,
            }.Pipe(TypedResults.NotFound),
            Some<GetCardByIdResponse>(var response) => TypedResults.Ok(response),
        };
}

public sealed record GetCardByIdRequest(int BoardId, int ColumnId, int CardId);

public sealed record GetCardByIdResponse(
    string Name,
    string? Description,
    DateTimeOffset CreatedAt,
    DateTimeOffset ModifiedAt);

[RegisterScoped]
public sealed class GetCardByIdHandler(ProjectBoardDbContext db)
    : IRequestHandler<GetCardByIdRequest, Option<GetCardByIdResponse>>
{
    public async Task<Option<GetCardByIdResponse>> Handle(GetCardByIdRequest request, CancellationToken ct = default) =>
        await db.Cards
            .Where(c => c.CardId == request.CardId && request.ColumnId == c.ColumnId && c.BoardId == request.BoardId)
            .Select(c => new GetCardByIdResponse(c.Name, c.Description, c.CreatedAt, c.ModifiedAt))
            .FirstOptionAsync(ct);
}

public readonly record struct GetCardByIdServices(
    [FromServices] IRequestHandler<GetCardByIdRequest, Option<GetCardByIdResponse>> Handler,
    [FromServices] ILogger<ProjectBoardModule> Logger);