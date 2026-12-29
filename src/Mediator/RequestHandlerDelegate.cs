using System.Threading;
using System.Threading.Tasks;

namespace Light.Mediator
{
    /// <summary>Runs the rest of the pipeline: the next behavior, or the handler if there are none left.</summary>
    public delegate Task<TResponse> RequestHandlerDelegate<TResponse>(CancellationToken cancellationToken);
}
