namespace MyManager.Modules.ProjectBoard.Domain.Errors;

public sealed record CardNotFound(int BoardId, int CardId);

public sealed record CardAlreadyExists(string Description);

public sealed record CardCouldNotBeMoved(string Description);
