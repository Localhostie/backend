namespace Lokallagsportalen.Exceptions;

// Mapped to 409 by AppExceptionHandler.
public class ConflictException(string message) : Exception(message);
