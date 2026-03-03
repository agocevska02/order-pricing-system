namespace Order_Pricing_System.Exceptions;

public abstract class ApiException : Exception
{
    protected ApiException(string message) : base(message)
    {
    }

    public abstract int StatusCode { get; }
}

public sealed class ValidationException : ApiException
{
    public ValidationException(string message) : base(message)
    {
    }

    public override int StatusCode => StatusCodes.Status400BadRequest;
}

public sealed class NotFoundException : ApiException
{
    public NotFoundException(string message) : base(message)
    {
    }

    public override int StatusCode => StatusCodes.Status404NotFound;
}

