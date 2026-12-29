namespace Light.Mediator
{
    /// <summary>A request that is handled by a single handler and returns <typeparamref name="TResponse"/>.</summary>
    public interface IRequest<out TResponse>
    { }

    /// <summary>A request that returns no value.</summary>
    public interface IRequest : IRequest<Unit>
    { }
}
