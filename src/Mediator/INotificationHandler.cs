using System.Threading;
using System.Threading.Tasks;

namespace Light.Mediator
{
    /// <summary>Handles a published notification. A notification can have any number of handlers.</summary>
    public interface INotificationHandler<in TNotification>
        where TNotification : INotification
    {
        /// <summary>Handles the notification.</summary>
        Task Handle(TNotification notification, CancellationToken cancellationToken);
    }
}
