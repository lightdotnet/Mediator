using System.Threading;
using System.Threading.Tasks;

namespace Light.Mediator
{
    /// <summary>Sends requests to their handler.</summary>
    public interface ISender
    {
        /// <summary>Sends the request through its pipeline behaviors to its handler and returns the response.</summary>
        /// <exception cref="System.InvalidOperationException">No handler is registered for the request.</exception>
        Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default);
    }
}
