namespace Light.Mediator
{
    /// <summary>Handles a query that returns <typeparamref name="TResponse"/>.</summary>
    public interface IQueryHandler<in TRequest, TResponse>
        : IRequestHandler<TRequest, TResponse>
        where TRequest : IQuery<TResponse>
    { }
}
