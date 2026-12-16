namespace library.Readers.Domain.Exceptions;

public sealed class PaymentRejectedException : DomainException
{
    public PaymentRejectedException(string message)
        : base(message)
    {
    }
}