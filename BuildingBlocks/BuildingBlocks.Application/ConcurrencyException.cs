namespace BuildingBlocks.Application;

/// <summary>
/// Thrown when an aggregate was changed by another operation between loading it and saving it.
/// Command handlers usually let it propagate (the API maps it to HTTP 409) and background jobs
/// catch it and skip the item, because the next run will see the new state.
/// </summary>
public sealed class ConcurrencyException : Exception
{
    public ConcurrencyException(string message, Exception? innerException = null)
        : base(message, innerException) { }
}
