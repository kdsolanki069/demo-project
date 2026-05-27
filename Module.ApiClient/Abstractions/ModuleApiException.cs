using Module.ApiClient.Generated;

namespace Module.ApiClient.Abstractions;

public sealed class ModuleApiException : Exception
{
    public ModuleApiException(string message, int statusCode, ProblemDetails? problemDetails, Exception? innerException = null)
        : base(message, innerException)
    {
        StatusCode = statusCode;
        ProblemDetails = problemDetails;
    }

    public int StatusCode { get; }

    public ProblemDetails? ProblemDetails { get; }
}
