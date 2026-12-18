using System.Diagnostics;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyManager.Attributes;
using MyManager.Common;
using MyManager.Common.Extensions;
using MyManager.Http;
using MyManager.Modules.ProjectBoard.Domain.Entities;
using MyManager.Modules.ProjectBoard.Domain.Errors;
using MyManager.Routing.Attributes;

namespace MyManager.Modules.ProjectBoard.Features.Cards;

using CreateCardResult =
    Results<BadRequest<ValidationProblemDetails>, NotFound<ProblemDetails>, Ok<CreateCardResponse>>;

public static class CreateCardEndpoint
{
    [MapPost("/api/project-board/boards/{boardId:int}/columns/{columnId:int}/cards")]
    [WithName("CreateCard")]
    [WithSummary("Create a card for a project board.")]
    [WithTags("Cards")]
    public static async Task<CreateCardResult> HandleEndpoint(
        [AsParameters] CreateCardRequest createCardRequest,
        [AsParameters] CreateCardServices createCardServices,
        CancellationToken ct = default) =>
        createCardServices.Validator.Validate(createCardRequest) switch
        {
            Invalid<ValidationError>(var validationErrors) => validationErrors.AsValidationProblem(
                    title: "Card could not be created",
                    detail: "Could not create card. Request is invalid.",
                    instance:
                    $"/api/project-board/boards/{createCardRequest.BoardId}/columns/{createCardRequest.ColumnId}/cards",
                    extensions: new Dictionary<string, object?> { ["traceId"] = Activity.Current?.Id, })
                .Pipe(TypedResults.BadRequest),
            Valid<CreateCardCommand>(var createCardCommand) => await createCardServices.CommandHandler.Handle(
                    createCardCommand,
                    ct) switch
                {
                    Left<ColumnNotFound>(var columnNotFound) => new ProblemDetails
                    {
                        Title = "Card could not be created",
                        Detail = "Could not create card. Column not found.",
                        Instance =
                            $"/api/project-board/boards/{createCardRequest.BoardId}/columns/{createCardRequest.ColumnId}/cards",
                        Extensions = new Dictionary<string, object?> { ["traceId"] = Activity.Current?.Id, },
                    }.Pipe(TypedResults.NotFound),
                    Right<CreateCardResponse>(var createCardResponse) => createCardResponse.Pipe(TypedResults.Ok),
                },
        };
}

public sealed record CreateCardRequest(
    [FromRoute] int BoardId,
    [FromRoute] int ColumnId,
    [FromBody] CreateCardRequestBody Body);

public sealed record CreateCardRequestBody(string Name);

public sealed record CreateCardCommand(int BoardId, int ColumnId, string Name);

public sealed record CreateCardResponse(
    int BoardId,
    int ColumnId,
    string Name,
    DateTimeOffset CreatedAt,
    DateTimeOffset ModifiedAt);

[RegisterScoped]
public sealed class CreateCardCommandHandler(ProjectBoardDbContext db)
    : IRequestHandler<CreateCardCommand, ColumnNotFound, CreateCardResponse>
{
    public async Task<Either<ColumnNotFound, CreateCardResponse>> Handle(
        CreateCardCommand command,
        CancellationToken ct = default)
    {
        var columnExists = await db.Columns.AnyAsync(
            c => c.BoardId == command.BoardId && c.ColumnId == command.ColumnId,
            ct);

        if (!columnExists)
            return new ColumnNotFound(command.ColumnId, command.BoardId);

        var card = new Card { BoardId = command.BoardId, ColumnId = command.ColumnId, Name = command.Name, };

        await db.Cards.AddAsync(card, ct);
        await db.SaveChangesAsync(ct);

        return new CreateCardResponse(card.BoardId, card.ColumnId, card.Name, card.CreatedAt, card.ModifiedAt);
    }
}

public record struct CreateCardServices(
    [FromServices] IValidator<CreateCardRequest, CreateCardCommand> Validator,
    [FromServices] IRequestHandler<CreateCardCommand, ColumnNotFound, CreateCardResponse> CommandHandler,
    [FromServices] ILogger<ProjectBoardModule> Logger);

[RegisterSingleton]
public sealed class CreateCardValidator : IValidator<CreateCardRequest, CreateCardCommand>
{
    public Validated<ValidationError, CreateCardCommand> Validate(CreateCardRequest request) =>
        ValidateName(request.Body.Name).Map(n => new CreateCardCommand(request.BoardId, request.ColumnId, n));

    private static Validated<ValidationError, string> ValidateName(string name)
    {
        var n = name.Trim();

        if (string.IsNullOrWhiteSpace(n))
            return new ValidationError("name", "Card name must be at least 1 character long.");

        if (n.Length > 100)
            return new ValidationError("name", "Card name cannot exceed 100 characters.");

        return n;
    }

    private static Validated<ValidationError, Option<string>> ValidateDescription(Option<string> description) =>
        description.Map(static d => d.Trim()).FilterNot(static d => d == "");
}