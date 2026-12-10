namespace WhatShouldIWatch.Application.Common;

/// <summary>Base for errors the API maps to a specific HTTP status.</summary>
public abstract class AppException(string message) : Exception(message);

public sealed class NotFoundException(string message) : AppException(message);

public sealed class ConflictException(string message) : AppException(message);

public sealed class ForbiddenException(string message) : AppException(message);

public sealed class ValidationFailedException(IDictionary<string, string[]> errors)
    : AppException("One or more validation errors occurred.")
{
    public IDictionary<string, string[]> Errors { get; } = errors;
}

/// <summary>Raised when TMDB cannot be reached or rejects a request.</summary>
public sealed class ExternalServiceException(string service, string message, int? statusCode = null)
    : AppException($"{service}: {message}")
{
    public string Service { get; } = service;
    public int? StatusCode { get; } = statusCode;
}
