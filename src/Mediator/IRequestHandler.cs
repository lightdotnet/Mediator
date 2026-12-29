using System.Threading;
using System.Threading.Tasks;

namespace Light.Mediator
{
    /// <summary>Handles a request that returns <typeparamref name="TResponse"/>.</summary>
    public interface IRequestHandler<in TRequest, TResponse>
        where TRequest : IRequest<TResponse>
    {
        /// <summary>Handles the request and returns its response.</summary>
        Task<TResponse> Handle(TRequest request, CancellationToken cancellationToken);
    }

    /// <summary>Handles a request that returns no value.</summary>
    public interface IRequestHandler<in TRequest>
        where TRequest : IRequest<Unit>
    {
        /// <summary>Handles the request.</summary>
        Task Handle(TRequest request, CancellationToken cancellationToken);
    }
}
