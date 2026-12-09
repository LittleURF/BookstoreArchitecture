namespace BookstoreArchitecture.Core.Application.Exceptions;

public sealed class InvalidBookException(string message) : Exception(message);
