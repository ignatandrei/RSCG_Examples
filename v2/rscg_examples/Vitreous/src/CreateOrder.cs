using Vitreous;
using Vitreous.Abstractions;

public sealed record CreateOrderCommand(string Customer) : ICommand<string>;

public sealed class CreateOrderHandler : ICommandHandler<CreateOrderCommand, string>
{
    public ValueTask<Result<string>> Handle(CreateOrderCommand command, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(command.Customer))
            return new(Error.Validation("Customer is required."));

        return new(command.Customer +" -" + Guid.NewGuid());
    }
}
