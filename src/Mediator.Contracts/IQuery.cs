namespace Light.Mediator
{
    /// <summary>A query that returns <typeparamref name="TResponse"/>. Dispatched exactly like <see cref="IRequest{TResponse}"/>.</summary>
    public interface IQuery<out TResponse> : IRequest<TResponse>
    { }
}
