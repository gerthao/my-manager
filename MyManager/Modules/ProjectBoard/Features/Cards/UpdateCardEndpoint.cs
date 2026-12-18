using System.Text.Json.Serialization;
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

using UpdateCardEndpointResult =
    Results<BadRequest<ValidationProblemDetails>, NotFound<ProblemDetails>, Ok<UpdateCardResponse>>;

public static class UpdateCardEndpoint
{
    [MapPatch("/api/project-board/boards/{boardId:int}/columns/{columnId:int}/cards/{cardId:int}")]
    [WithName("UpdateCard")]
    [WithSummary("Update a card for a project board.")]
    [WithTags("Cards")]
    public static async Task<UpdateCardEndpointResult> HandleEndpoint(
        [AsParameters] UpdateCardRequest updateCardRequest,
        [AsParameters] UpdateCardServices updateCardServices,
        HttpContext httpContext,
        CancellationToken ct = default) =>
        updateCardServices.RequestValidator.Validate(updateCardRequest) switch
        {
            Invalid<ValidationError>(var validationErrors) => validationErrors.AsValidationProblem(
                    title: "Card not updated",
                    detail: "Card could not be updated. Request is invalid.",
                    instance: httpContext.Request.Path.Value)
                .Pipe(TypedResults.BadRequest),
            Valid<UpdateCardCommand>(var updateCardCommand) => await updateCardServices.CommandHandler.Handle(
                    updateCardCommand,
                    ct) switch
                {
                    Left<CardNotFound>(var cardNotFound) => new ProblemDetails
                    {
                        Title = "Card not updated",
                        Detail = "Card could not be updated. Card does not exist.",
                        Instance = httpContext.Request.Path.Value,
                    }.Pipe(TypedResults.NotFound),
                    Right<UpdateCardResponse>(var updateCardResponse) => updateCardResponse
                        .Tap(r => CardLogs.LogCardUpdated(updateCardServices.Logger, r.BoardId, r.CardId, r.Name))
                        .Pipe(TypedResults.Ok),
                },
        };
}

public sealed record UpdateCardRequest(
    [FromRoute] int BoardId,
    [FromRoute] int ColumnId,
    [FromRoute] int CardId,
    [FromBody] UpdateCardRequestBody Body);

public sealed record UpdateCardResponse(
    int BoardId,
    int ColumnId,
    int CardId,
    string Name,
    string? Description,
    DateTimeOffset ModifiedAt);

public sealed record UpdateCardRequestBody(string? Name, string? Description);

public sealed record UpdateCardCommand(
    int BoardId,
    int ColumnId,
    int CardId,
    Option<string> Name,
    Option<string> Description);

public readonly record struct UpdateCardServices(
    IValidator<UpdateCardRequest, UpdateCardCommand> RequestValidator,
    IRequestHandler<UpdateCardCommand, CardNotFound, UpdateCardResponse> CommandHandler,
    ILogger<ProjectBoardModule> Logger);

[RegisterScoped]
public sealed class UpdateCardHandler(ProjectBoardDbContext db)
    : IRequestHandler<UpdateCardCommand, CardNotFound, UpdateCardResponse>
{
    public async Task<Either<CardNotFound, UpdateCardResponse>> Handle(
        UpdateCardCommand command,
        CancellationToken ct = default)
    {
        var cardToUpdate = await db.Cards.FirstOrDefaultAsync(
            c => c.BoardId == command.BoardId && c.ColumnId == command.ColumnId && c.CardId == command.CardId,
            ct);

        if (cardToUpdate is null)
            return new CardNotFound(command.BoardId, command.CardId);

        command.Name.ForEach(n => cardToUpdate.Name = n);
        command.Description.ForEach(d => cardToUpdate.Description = d);

        await db.SaveChangesAsync(ct);

        return new UpdateCardResponse(
            cardToUpdate.BoardId,
            cardToUpdate.ColumnId,
            cardToUpdate.CardId,
            cardToUpdate.Name,
            cardToUpdate.Description,
            cardToUpdate.ModifiedAt);
    }
}

[RegisterSingleton]
public sealed class UpdateCardValidator : IValidator<UpdateCardRequest, UpdateCardCommand>
{
    public Validated<ValidationError, UpdateCardCommand> Validate(UpdateCardRequest request) =>
        (ValidateName(request.Body.Name), ValidateDescription(request.Body.Description)).MapN((name, description) =>
            new UpdateCardCommand(request.BoardId, request.ColumnId, request.CardId, name, description));

    private static Validated<ValidationError, Option<string>> ValidateName(string? name)
    {
        if (name is null)
            return Option<string>.None;

        var n = name.Trim();

        if (n == "")
            return new ValidationError("name", "Card name must be at least 1 character long.");

        if (n.Length > 100)
            return new ValidationError("name", "Card name cannot exceed 100 characters.");

        return Option<string>.Some(n);
    }

    private static Validated<ValidationError, Option<string>> ValidateDescription(string? description)
    {
        if (description is null)
            return Option<string>.None;

        var d = description.Trim();

        if (d == "")
            return new ValidationError("description", "Card description must be at least 1 character long.");

        return Option<string>.Some(d);
    }
}