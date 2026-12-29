using System.Threading;
using System.Threading.Tasks;

namespace Light.Mediator
{
    /// <summary>Middleware that runs around a request handler.</summary>
    public interface IPipelineBehavior<TRequest, TResponse>
        where TRequest : IRequest<TResponse>
    {
        /// <summary>Handles the request, calling <paramref name="next"/> to continue the pipeline, or returning without it to short-circuit.</summary>
        Task<TResponse> Handle(
            TRequest request,
            RequestHandlerDelegate<TResponse> next,
            CancellationToken cancellationToken);
    }

    /// <summary>Middleware that runs around the handler of a request that returns no value.</summary>
    /// <remarks>
    /// Register closed implementations only. An open generic behavior must implement
    /// <see cref="IPipelineBehavior{TRequest, TResponse}"/> with both type parameters.
    /// </remarks>
    public interface IPipelineBehavior<TRequest> : IPipelineBehavior<TRequest, Unit>
        where TRequest : IRequest<Unit>
    { }
}
