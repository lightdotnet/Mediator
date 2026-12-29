namespace Light.Mediator
{
    /// <summary>A command that returns <typeparamref name="TResponse"/>. Dispatched exactly like <see cref="IRequest{TResponse}"/>.</summary>
    public interface ICommand<out TResponse> : IRequest<TResponse>
    { }

    /// <summary>A command that returns no value.</summary>
    public interface ICommand : ICommand<Unit>
    { }
}
