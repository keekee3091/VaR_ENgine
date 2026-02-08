namespace RiskEngine.Domain.Exceptions;

public sealed class InvalidMoneyOperationException : DomainException
{
    public InvalidMoneyOperationException(string message) : base(message) { }
}
