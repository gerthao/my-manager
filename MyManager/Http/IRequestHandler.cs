using MyManager.Common;
using MyManager.Modules.ProjectBoard.Features.Cards;

namespace MyManager.Http;

public interface IRequestHandler<in TRequest, TError, TSuccess> where TError : notnull where TSuccess : notnull
{
    Task<Either<TError, TSuccess>> Handle(TRequest request, CancellationToken ct = default);
}

public interface IRequestHandler<in TRequest, TResult>
{
    Task<TResult> Handle(TRequest request, CancellationToken ct = default);
}

public interface IRequestHandler<in TRequest>
{
    Task Handle(TRequest request, CancellationToken ct = default);
}
