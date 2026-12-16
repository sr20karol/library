using library.Loans.Domain.Exceptions;

namespace library.Loans.Domain.Exceptions;

public sealed class LoanExtensionNotAllowedException : DomainException
{
    public int MaximumExtensions { get; }
    public int CurrentExtensions { get; }

    public LoanExtensionNotAllowedException(
        int maximumExtensions,
        int currentExtensions)
        : base(
            "LOAN_EXTENSION_NOT_ALLOWED",
            $"Loan cannot be extended. Maximum extensions: {maximumExtensions}.")
    {
        MaximumExtensions = maximumExtensions;
        CurrentExtensions = currentExtensions;
    }
}