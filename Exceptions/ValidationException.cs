namespace Lokallagsportalen.Exceptions;

// Mapped to 400 by AppExceptionHandler.
public class ValidationException(string message) : Exception(message);
