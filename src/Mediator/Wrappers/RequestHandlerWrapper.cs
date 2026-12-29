using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Light.Mediator.Wrappers
{
    internal interface IRequestHandlerWrapper<TResponse>
    {
        Task<TResponse> Handle(IRequest<TResponse> request, IServiceProvider serviceProvider, CancellationToken cancellationToken);
    }

    internal class RequestHandlerWrapper<TRequest, TResponse> : IRequestHandlerWrapper<TResponse>
        where TRequest : IRequest<TResponse>
    {
        public Task<TResponse> Handle(IRequest<TResponse> request, IServiceProvider serviceProvider, CancellationToken cancellationToken)
        {
            var behaviors = serviceProvider.GetServices<IPipelineBehavior<TRequest, TResponse>>();

            var array = behaviors is IPipelineBehavior<TRequest, TResponse>[] a
                ? a
                : behaviors.ToArray();

            // Kept separate from ExecutePipeline so that no closure is allocated when there are no behaviors.
            return array.Length == 0
                ? InvokeHandler((TRequest)request, serviceProvider, cancellationToken)
                : ExecutePipeline((TRequest)request, serviceProvider, array, cancellationToken);
        }

        private static Task<TResponse> InvokeHandler(
            TRequest request, IServiceProvider serviceProvider, CancellationToken cancellationToken)
        {
            return serviceProvider
                .GetRequiredService<IRequestHandler<TRequest, TResponse>>()
                .Handle(request, cancellationToken);
        }

        private static Task<TResponse> ExecutePipeline(
            TRequest request,
            IServiceProvider serviceProvider,
            IPipelineBehavior<TRequest, TResponse>[] behaviors,
            CancellationToken cancellationToken)
        {
            RequestHandlerDelegate<TResponse> pipeline = c => InvokeHandler(request, serviceProvider, c);
            for (int i = behaviors.Length - 1; i >= 0; i--)
            {
                var behavior = behaviors[i];
                var next = pipeline;
                pipeline = c => behavior.Handle(request, next, c);
            }

            return pipeline(cancellationToken);
        }
    }
}
