namespace FinTrack.API.Common;

public abstract class AppException : Exception
{
    public int StatusCode { get; }
    protected AppException(int statusCode, string message) : base(message) => StatusCode = statusCode;
}

public sealed class BadRequestException : AppException
{
    public BadRequestException(string message) : base(StatusCodes.Status400BadRequest, message) { }
}

public sealed class UnauthorizedAppException : AppException
{
    public UnauthorizedAppException(string message = "Unauthorized.") : base(StatusCodes.Status401Unauthorized, message) { }
}

public sealed class NotFoundException : AppException
{
    public NotFoundException(string message) : base(StatusCodes.Status404NotFound, message) { }
}

public sealed class ConflictException : AppException
{
    public ConflictException(string message) : base(StatusCodes.Status409Conflict, message) { }
}

/// <summary>Valid request, but violates a business rule (e.g. insufficient balance).</summary>
public sealed class BusinessRuleException : AppException
{
    public BusinessRuleException(string message) : base(StatusCodes.Status422UnprocessableEntity, message) { }
}
