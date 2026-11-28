namespace Lokallagsportalen.Exceptions;

// Mapped to 404 by AppExceptionHandler.
public class NotFoundException(string message) : Exception(message);
