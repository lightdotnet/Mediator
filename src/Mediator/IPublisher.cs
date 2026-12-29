using System.Threading;
using System.Threading.Tasks;

namespace Light.Mediator
{
    /// <summary>Publishes notifications to their handlers.</summary>
    public interface IPublisher
    {
        /// <summary>Runs every handler registered for the runtime type of <paramref name="notification"/>, one after another.</summary>
        /// <exception cref="System.AggregateException">One or more handlers failed. Thrown after the remaining handlers have run, or as soon as a later handler is cancelled.</exception>
        /// <exception cref="System.OperationCanceledException">A handler was cancelled and no earlier handler had failed. Later handlers do not run.</exception>
        Task Publish(INotification notification, CancellationToken cancellationToken = default);
    }
}
