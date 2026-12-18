using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using MyManager.Attributes;
using MyManager.Common;
using MyManager.Common.Extensions;
using MyManager.Http;
using MyManager.Modules.ProjectBoard.Domain.Entities;
using MyManager.Modules.ProjectBoard.Domain.Errors;
using MyManager.Routing.Attributes;

namespace MyManager.Modules.ProjectBoard.Features.Cards;

using DeleteCardEndpointResult = Results<NotFound<ProblemDetails>, NoContent>;

public static class DeleteCardEndpoint
{
    [MapDelete("/api/project-board/boards/{BoardId}/cards/{CardId}")]
    [WithTags("Cards")]
    [WithName("DeleteCard")]
    [WithSummary("Delete a card from a board by ID.")]
    public static async Task<DeleteCardEndpointResult> HandleEndpoint(
        [AsParameters] DeleteCardRequest deleteCardRequest,
        [AsParameters] DeleteCardServices deleteCardServices,
        HttpContext httpContext,
        CancellationToken ct = default)
    {
        var command = new DeleteCardCommand(deleteCardRequest.BoardId, deleteCardRequest.CardId);

        return await deleteCardServices.CommandHandler.Handle(command, ct) switch
        {
            Left<CardNotFound>(var cardNotFound) => new ProblemDetails
            {
                Title = "Card not deleted",
                Detail = "Card not deleted. Card does not exists.",
                Instance = httpContext.Request.Path.Value,
            }.Pipe(TypedResults.NotFound),
            Right<DeleteCardResponse>(var deleteCardResponse) => deleteCardResponse
                .Tap(r => CardLogs.LogCardDeleted(deleteCardServices.Logger, r.BoardId, r.CardId, r.Name))
                .Pipe(_ => TypedResults.NoContent()),
        };
    }
}

public sealed record DeleteCardRequest(int BoardId, int CardId);

public sealed record DeleteCardCommand(int BoardId, int CardId);

public sealed record DeleteCardResponse(int BoardId, int CardId, string Name);

public readonly record struct DeleteCardServices(
    IRequestHandler<DeleteCardCommand, CardNotFound, DeleteCardResponse> CommandHandler,
    ILogger<ProjectBoardModule> Logger);

[RegisterScoped]
public sealed class DeleteCardCommandHandler(ProjectBoardDbContext db)
    : IRequestHandler<DeleteCardCommand, CardNotFound, DeleteCardResponse>
{
    public async Task<Either<CardNotFound, DeleteCardResponse>> Handle(
        DeleteCardCommand request,
        CancellationToken ct = default)
    {
        var cardToDelete = (await db.Cards.FindOptionAsync([request.CardId,], ct))
            .ToRight(() => new CardNotFound(request.BoardId, request.CardId))
            .Tap(db.Cards.Remove)
            .Map(card => new DeleteCardResponse(card.BoardId, card.CardId, card.Name));

        await db.SaveChangesAsync(ct);

        return cardToDelete;
    }
}