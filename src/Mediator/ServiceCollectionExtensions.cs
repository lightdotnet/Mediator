using Light.Mediator.Adapters;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Light.Mediator
{
    /// <summary>Registers the mediator, its handlers and its pipeline behaviors.</summary>
    public static class ServiceCollectionExtensions
    {
        /// <summary>Registers the mediator and every request and notification handler found in <paramref name="assemblies"/>.</summary>
        /// <remarks>
        /// Each request has a single handler. If several are found, the first one registered is used and the others are
        /// ignored, so a handler registered before this call takes precedence over the scanned ones.
        /// </remarks>
        public static IServiceCollection AddMediatorFromAssemblies(
            this IServiceCollection services,
            params Assembly[] assemblies)
        {
            if (services == null)
                throw new ArgumentNullException(nameof(services));

            if (assemblies == null || assemblies.Length == 0)
                throw new ArgumentException(
                    "At least one assembly must be provided.", nameof(assemblies));

            foreach (var assembly in assemblies)
            {
                if (assembly == null)
                    throw new ArgumentNullException(nameof(assemblies), "Assembly cannot be null.");
            }

            services.TryAddTransient<Mediator>();
            services.TryAddTransient<IMediator>(sp => sp.GetRequiredService<Mediator>());
            services.TryAddTransient<ISender>(sp => sp.GetRequiredService<Mediator>());
            services.TryAddTransient<IPublisher>(sp => sp.GetRequiredService<Mediator>());

            var concreteTypes = assemblies
                .SelectMany(GetLoadableTypes)
                .Where(t => !t.IsAbstract && !t.IsInterface && !t.IsGenericTypeDefinition);

            var registered = GetRegisteredPairs(services);

            foreach (var type in concreteTypes)
            {
                foreach (var iface in type.GetInterfaces().Where(i => i.IsGenericType))
                {
                    var def = iface.GetGenericTypeDefinition();

                    if (def == typeof(IRequestHandler<,>))
                    {
                        services.TryAddTransient(iface, type);
                    }
                    else if (def == typeof(IRequestHandler<>))
                    {
                        services.TryAddTransient(iface, type);

                        var requestType = iface.GetGenericArguments()[0];
                        var adapterInterface = typeof(IRequestHandler<,>).MakeGenericType(requestType, typeof(Unit));
                        var adapterImpl = typeof(VoidRequestHandlerAdapter<>).MakeGenericType(requestType);
                        services.TryAddTransient(adapterInterface, adapterImpl);
                    }
                    else if (def == typeof(INotificationHandler<>))
                    {
                        if (registered.Add((iface, type)))
                        {
                            services.AddTransient(iface, type);
                        }
                    }
                }
            }

            return services;
        }

        /// <summary>Registers pipeline behaviors in execution order: the first one is the outermost.</summary>
        /// <exception cref="ArgumentException">A type is abstract, does not implement <see cref="IPipelineBehavior{TRequest, TResponse}"/>, or is an open generic whose type parameters are not exactly that interface's.</exception>
        public static IServiceCollection AddBehaviors(
            this IServiceCollection services,
            params Type[] behaviorTypes)
        {
            if (services == null)
                throw new ArgumentNullException(nameof(services));

            if (behaviorTypes == null || behaviorTypes.Length == 0)
                return services;

            var registered = GetRegisteredPairs(services);

            foreach (var behaviorType in behaviorTypes)
            {
                if (behaviorType == null)
                    throw new ArgumentNullException(
                        nameof(behaviorTypes), "Behavior type cannot be null.");

                var pipelineInterfaces = behaviorType
                    .GetInterfaces()
                    .Where(i => i.IsGenericType &&
                        i.GetGenericTypeDefinition() == typeof(IPipelineBehavior<,>))
                    .ToArray();

                if (pipelineInterfaces.Length == 0)
                    throw new ArgumentException(
                        $"{behaviorType.Name} does not implement IPipelineBehavior<,>.");

                if (behaviorType.IsAbstract)
                    throw new ArgumentException(
                        $"{behaviorType.Name} is abstract and cannot be registered as a pipeline behavior.");

                if (behaviorType.IsGenericTypeDefinition)
                {
                    // The container closes the behavior with the service type's own arguments, so its
                    // type parameters must line up one-to-one with <TRequest, TResponse>.
                    var typeParameters = behaviorType.GetGenericArguments();

                    if (!pipelineInterfaces.Any(i => i.GetGenericArguments().SequenceEqual(typeParameters)))
                        throw new ArgumentException(
                            $"{behaviorType.Name} must declare exactly two type parameters, <TRequest, TResponse>, " +
                            "in the same order as IPipelineBehavior<TRequest, TResponse> to be registered as an open " +
                            "generic. Otherwise, register a closed type for each request instead.");

                    if (registered.Add((typeof(IPipelineBehavior<,>), behaviorType)))
                    {
                        services.Add(new ServiceDescriptor(
                            typeof(IPipelineBehavior<,>),
                            behaviorType,
                            ServiceLifetime.Transient));
                    }
                }
                else
                {
                    foreach (var closedInterface in pipelineInterfaces)
                    {
                        if (registered.Add((closedInterface, behaviorType)))
                        {
                            services.Add(new ServiceDescriptor(
                                closedInterface,
                                behaviorType,
                                ServiceLifetime.Transient));
                        }
                    }
                }
            }

            return services;
        }

        private static HashSet<(Type ServiceType, Type ImplementationType)> GetRegisteredPairs(
            IServiceCollection services)
        {
            return new HashSet<(Type, Type)>(
                services
                    .Where(d => d.ImplementationType != null)
                    .Select(d => (d.ServiceType, d.ImplementationType!)));
        }

        private static Type[] GetLoadableTypes(Assembly assembly)
        {
            try
            {
                return assembly.GetTypes();
            }
            catch (ReflectionTypeLoadException ex)
            {
                return ex.Types.OfType<Type>().ToArray();
            }
        }
    }
}
