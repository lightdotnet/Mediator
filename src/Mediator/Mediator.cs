using Light.Mediator.Wrappers;
using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;

namespace Light.Mediator
{
    /// <summary>Default <see cref="IMediator"/> implementation, resolving handlers and behaviors from an <see cref="IServiceProvider"/>.</summary>
    public class Mediator : IMediator
    {
        private readonly IServiceProvider _serviceProvider;

        private static readonly ConcurrentDictionary<Type, INotificationHandlerWrapper> _notificationWrappers
            = new ConcurrentDictionary<Type, INotificationHandlerWrapper>();

        /// <summary>Creates a mediator that resolves handlers and behaviors from <paramref name="serviceProvider"/>.</summary>
        public Mediator(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider
                ?? throw new ArgumentNullException(nameof(serviceProvider));
        }

        /// <inheritdoc/>
        public Task<TResponse> Send<TResponse>(
            IRequest<TResponse> request,
            CancellationToken cancellationToken = default)
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request));

            var requestType = request.GetType();

            if (!WrapperCache<TResponse>.Wrappers.TryGetValue(requestType, out var wrapper))
            {
                wrapper = WrapperCache<TResponse>.Wrappers.GetOrAdd(requestType,
                    t => CreateWrapper<IRequestHandlerWrapper<TResponse>>(
                        typeof(RequestHandlerWrapper<,>), t, typeof(TResponse)));
            }

            return wrapper.Handle(request, _serviceProvider, cancellationToken);
        }

        /// <inheritdoc/>
        public Task Publish(
            INotification notification,
            CancellationToken cancellationToken = default)
        {
            if (notification == null)
                throw new ArgumentNullException(nameof(notification));

            var notificationType = notification.GetType();

            if (!_notificationWrappers.TryGetValue(notificationType, out var wrapper))
            {
                wrapper = _notificationWrappers.GetOrAdd(notificationType,
                    t => CreateWrapper<INotificationHandlerWrapper>(
                        typeof(NotificationHandlerWrapper<>), t));
            }

            return wrapper.Publish(notification, _serviceProvider, cancellationToken);
        }

        private static T CreateWrapper<T>(Type openGenericType, params Type[] typeArgs)
        {
            var closedType = openGenericType.MakeGenericType(typeArgs);
            var instance = Activator.CreateInstance(closedType);
            if (instance == null)
                throw new InvalidOperationException(
                    $"Failed to create wrapper instance of {closedType.FullName}.");
            return (T)instance;
        }

        // One cache per TResponse: IRequest<out TResponse> is covariant, so the same request type
        // can be sent with different response types, and each needs its own wrapper.
        private static class WrapperCache<TResponse>
        {
            public static readonly ConcurrentDictionary<Type, IRequestHandlerWrapper<TResponse>> Wrappers
                = new ConcurrentDictionary<Type, IRequestHandlerWrapper<TResponse>>();
        }
    }
}
