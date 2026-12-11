namespace App.Shared.Errors;

public abstract class AppException(int status, string code, string message, string? field = null) : Exception(message)
{
    public int Status => status;
    public string Code => code;
    public string? Field => field;
}

public sealed class NotFoundException(string message) : AppException(404, "NOT_FOUND", message);

public sealed class ConflictException(string message, string? field = null) : AppException(409, "CONFLICT", message, field);

public sealed class BusinessRuleException(string code, string message) : AppException(422, code, message);

public sealed class UnauthorizedException(string code, string message) : AppException(401, code, message);
