using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyManager.Attributes;
using MyManager.Common;
using MyManager.Common.Extensions;
using MyManager.Http;
using MyManager.Modules.ProjectBoard.Domain.Errors;
using MyManager.Routing.Attributes;

namespace MyManager.Modules.ProjectBoard.Features.Cards;

using MoveCardEndpointResult = Results<NotFound<ProblemDetails>, NoContent>;

public static class MoveCardEndpoint
{
    [MapPost("/api/project-board/boards/{boardId:int}/cards/move")]
    [WithName("MoveCard")]
    [WithSummary("Move a card for a project board.")]
    [WithTags("Cards")]
    public static async Task<MoveCardEndpointResult> HandleEndpoint(
        [AsParameters] MoveCardRequest moveCardRequest,
        [AsParameters] MoveCardServices moveCardServices,
        HttpContext httpContext,
        CancellationToken ct = default)
    {
        var command = new MoveCardCommand(
            moveCardRequest.BoardId,
            moveCardRequest.CardId,
            moveCardRequest.Body.SourceColumnId,
            moveCardRequest.Body.TargetColumnId,
            moveCardRequest.Body.BeforeCardId.ToOption(),
            moveCardRequest.Body.AfterCardId.ToOption());

        return await moveCardServices.CommandHandler.Handle(command, ct) switch
        {
            Left<CardNotFound>(var cardNotFound) => new ProblemDetails
            {
                Title = "Card could not be moved",
                Detail = "Could not move card. Card does not exist.",
                Instance = httpContext.Request.Path.Value,
            }.Pipe(TypedResults.NotFound),
            Right<Unit> => TypedResults.NoContent(),
        };
    }
}

public readonly record struct MoveCardServices(
    IRequestHandler<MoveCardCommand, CardNotFound, Unit> CommandHandler,
    ILogger<ProjectBoardModule> Logger);

public sealed record MoveCardRequest(int BoardId, int CardId, [FromBody] MoveCardRequestBody Body);

public sealed record MoveCardRequestBody(int SourceColumnId, int TargetColumnId, int? BeforeCardId, int? AfterCardId);

public sealed record MoveCardResponse(
    int BoardId,
    int ColumnId,
    int CardId,
    string Name,
    string? Description,
    int Position);

public sealed record MoveCardCommand(
    int BoardId,
    int CardId,
    int SourceColumnId,
    int TargetColumnId,
    Option<int> BeforeCardId,
    Option<int> AfterCardId);

[RegisterScoped]
public sealed class MoveCardToColumnCommandHandler(ProjectBoardDbContext db)
    : IRequestHandler<MoveCardCommand, CardNotFound, Unit>
{
    public async Task<Either<CardNotFound, Unit>> Handle(MoveCardCommand command, CancellationToken ct = default)
    {
        var cardToMove = await db.Cards.FindAsync([command.CardId,], ct);

        if (cardToMove is null)
            return new CardNotFound(command.BoardId, command.CardId);

        var beforePosition = await command.BeforeCardId.FlatMapAsync(id =>
            db.Cards.Where(c => c.CardId == id && c.ColumnId == command.TargetColumnId)
                .Select(c => (double?)c.Position)
                .FirstOptionAsync(ct));

        var afterPosition = await command.AfterCardId.FlatMapAsync(id =>
            db.Cards.Where(c => c.CardId == id && c.ColumnId == command.TargetColumnId)
                .Select(c => (double?)c.Position)
                .FirstOptionAsync(ct));

        cardToMove.Position = FractionalPosition.ComputePosition(beforePosition, afterPosition);
        cardToMove.ColumnId = command.TargetColumnId;

        await db.SaveChangesAsync(ct);

        return Unit.Default;
    }
}

public static class FractionalPosition
{
    private const double Buffer = 16384;
    private const double MinGap = 0.01;

    public static double ComputePosition(Option<double> prevPosition, Option<double> nextPosition) =>
        (prevPosition, nextPosition) switch
        {
            (None, None) => 1.0,
            (None, Some<double>(var next)) => next / 2,
            (Some<double>(var prev), None) => prev + Buffer,
            (Some<double>(var next), Some<double>(var prev)) => (prev + next) / 2,
        };

    public static bool NeedsRenumber(double prevPosition, double nextPosition) => nextPosition - prevPosition < MinGap;

    public static List<(int CardId, double NewPosition)> Renumber(List<(int CardId, double Position)> cards) =>
    [
        .. cards.OrderBy(c => c.Position).Select((c, i) => (c.CardId, (double)(i + 1))),
    ];
}