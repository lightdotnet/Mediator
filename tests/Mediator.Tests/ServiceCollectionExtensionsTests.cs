using Light.Mediator;
using Microsoft.Extensions.DependencyInjection;

namespace Mediator.Tests;

public class CountingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly List<string> _log;
    public CountingBehavior(List<string> log) => _log = log;

    public Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct)
    {
        _log.Add(nameof(CountingBehavior<TRequest, TResponse>));
        return next(ct);
    }
}

public class OtherCountingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly List<string> _log;
    public OtherCountingBehavior(List<string> log) => _log = log;

    public Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct)
    {
        _log.Add(nameof(OtherCountingBehavior<TRequest, TResponse>));
        return next(ct);
    }
}

public class ClosedCountingBehavior : IPipelineBehavior<PingRequest, PongResponse>
{
    private readonly List<string> _log;
    public ClosedCountingBehavior(List<string> log) => _log = log;

    public Task<PongResponse> Handle(
        PingRequest request, RequestHandlerDelegate<PongResponse> next, CancellationToken ct)
    {
        _log.Add(nameof(ClosedCountingBehavior));
        return next(ct);
    }
}

public class NotAPipelineBehavior<TRequest, TResponse>
{
}

public class MultiInterfaceBehavior : IPipelineBehavior<PingRequest, PongResponse>, IPipelineBehavior<DeleteOrder>
{
    private readonly List<string> _log;
    public MultiInterfaceBehavior(List<string> log) => _log = log;

    public Task<PongResponse> Handle(
        PingRequest request, RequestHandlerDelegate<PongResponse> next, CancellationToken ct)
    {
        _log.Add("Ping");
        return next(ct);
    }

    public Task<Unit> Handle(DeleteOrder request, RequestHandlerDelegate<Unit> next, CancellationToken ct)
    {
        _log.Add("Delete");
        return next(ct);
    }
}

public class VoidOnlyOpenBehavior<TRequest> : IPipelineBehavior<TRequest>
    where TRequest : IRequest<Unit>
{
    public Task<Unit> Handle(TRequest request, RequestHandlerDelegate<Unit> next, CancellationToken ct)
        => next(ct);
}

public class SwappedParametersBehavior<TResponse, TRequest> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    public Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct)
        => next(ct);
}

public abstract class AbstractClosedBehavior : IPipelineBehavior<DeleteOrder>
{
    public Task<Unit> Handle(DeleteOrder request, RequestHandlerDelegate<Unit> next, CancellationToken ct)
        => next(ct);
}

public abstract class AbstractOpenBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    public Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct)
        => next(ct);
}

public record DuplicatedRequest : IRequest<string>;

public class FirstDuplicatedHandler : IRequestHandler<DuplicatedRequest, string>
{
    public Task<string> Handle(DuplicatedRequest request, CancellationToken ct)
        => Task.FromResult(nameof(FirstDuplicatedHandler));
}

public class SecondDuplicatedHandler : IRequestHandler<DuplicatedRequest, string>
{
    public Task<string> Handle(DuplicatedRequest request, CancellationToken ct)
        => Task.FromResult(nameof(SecondDuplicatedHandler));
}

[TestFixture]
public class ServiceCollectionExtensionsTests
{
    private static IServiceProvider BuildProvider(List<string> log, params Type[] behaviorTypes)
    {
        var services = new ServiceCollection();
        services.AddSingleton(log);
        services.AddMediatorFromAssemblies(typeof(PingHandler).Assembly);
        services.AddBehaviors(behaviorTypes);
        return services.BuildServiceProvider();
    }

    [Test]
    public async Task AddBehaviors_CalledTwiceWithSameOpenGenericType_RegistersOnlyOnce()
    {
        var log = new List<string>();
        var provider = BuildProvider(log, typeof(CountingBehavior<,>), typeof(CountingBehavior<,>));
        var mediator = provider.GetRequiredService<IMediator>();

        await mediator.Send(new PingRequest("hi"));

        Assert.ShouldHaveCount(log, 1);
    }

    [Test]
    public async Task AddBehaviors_CalledTwiceWithSameClosedType_RegistersOnlyOnce()
    {
        var log = new List<string>();
        var provider = BuildProvider(log, typeof(ClosedCountingBehavior), typeof(ClosedCountingBehavior));
        var mediator = provider.GetRequiredService<IMediator>();

        await mediator.Send(new PingRequest("hi"));

        Assert.ShouldHaveCount(log, 1);
    }

    [Test]
    public async Task AddBehaviors_WithTwoDistinctOpenGenericTypes_RegistersBoth()
    {
        var log = new List<string>();
        var provider = BuildProvider(log, typeof(CountingBehavior<,>), typeof(OtherCountingBehavior<,>));
        var mediator = provider.GetRequiredService<IMediator>();

        await mediator.Send(new PingRequest("hi"));

        Assert.ShouldHaveCount(log, 2);
    }

    [Test]
    public async Task AddBehaviors_ClosedTypeImplementingMultipleInterfaces_RegistersAll()
    {
        var log = new List<string>();
        var provider = BuildProvider(log, typeof(MultiInterfaceBehavior));
        var mediator = provider.GetRequiredService<IMediator>();

        await mediator.Send(new PingRequest("hi"));
        await mediator.Send(new DeleteOrder(1));

        Assert.ShouldHaveCount(log, 2);
        Assert.ShouldBe(log[0], "Ping");
        Assert.ShouldBe(log[1], "Delete");
    }

    [Test]
    public async Task Send_VoidCommand_WithGenuinelyAsyncHandler_UsesAwaitedPath()
    {
        var log = new List<string>();
        var provider = BuildProvider(log);
        var mediator = provider.GetRequiredService<IMediator>();

        var result = await mediator.Send(new ArchiveOrder(1));

        Assert.ShouldBe(result, Unit.Value);
    }

    [Test]
    public void AddBehaviors_OpenGenericNotImplementingPipelineBehavior_Throws()
    {
        var services = new ServiceCollection();

        Assert.ShouldThrow<ArgumentException>(
            () => services.AddBehaviors(typeof(NotAPipelineBehavior<,>)));
    }

    [TestCase(typeof(VoidOnlyOpenBehavior<>))]
    [TestCase(typeof(SwappedParametersBehavior<,>))]
    [TestCase(typeof(AbstractClosedBehavior))]
    [TestCase(typeof(AbstractOpenBehavior<,>))]
    public void AddBehaviors_TypeTheContainerCannotConstruct_Throws(Type behaviorType)
    {
        var services = new ServiceCollection();

        Assert.ShouldThrow<ArgumentException>(() => services.AddBehaviors(behaviorType));
        Assert.ShouldHaveCount(services, 0);
    }

    [TestCase(typeof(FirstDuplicatedHandler))]
    [TestCase(typeof(SecondDuplicatedHandler))]
    public async Task AddMediatorFromAssemblies_DuplicateRequestHandlers_KeepsFirstRegistered(Type handlerType)
    {
        var services = new ServiceCollection();
        services.AddTransient(typeof(IRequestHandler<DuplicatedRequest, string>), handlerType);
        services.AddMediatorFromAssemblies(typeof(PingHandler).Assembly);

        var registrations = services
            .Where(d => d.ServiceType == typeof(IRequestHandler<DuplicatedRequest, string>))
            .ToList();
        var mediator = services.BuildServiceProvider().GetRequiredService<IMediator>();

        Assert.ShouldHaveCount(registrations, 1);
        Assert.ShouldBe(await mediator.Send(new DuplicatedRequest()), handlerType.Name);
    }

    [Test]
    public void AddMediatorFromAssemblies_NullAssemblyElement_ThrowsArgumentNullException()
    {
        var services = new ServiceCollection();

        Assert.ShouldThrow<ArgumentNullException>(
            () => services.AddMediatorFromAssemblies(typeof(PingHandler).Assembly, null!));
    }
}
