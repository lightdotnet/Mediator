namespace Light.Mediator
{
    /// <summary>Handles a command that returns <typeparamref name="TResponse"/>.</summary>
    public interface ICommandHandler<in TRequest, TResponse>
        : IRequestHandler<TRequest, TResponse>
        where TRequest : ICommand<TResponse>
    { }

    /// <summary>Handles a command that returns no value.</summary>
    public interface ICommandHandler<in TRequest> : IRequestHandler<TRequest>
        where TRequest : ICommand<Unit>
    { }
}
