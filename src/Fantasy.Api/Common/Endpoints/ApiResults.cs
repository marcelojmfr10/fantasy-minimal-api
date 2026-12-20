namespace Fantasy.Api.Common.Endpoints;

/// <summary>Los códigos ERRxxx viajan como texto plano, igual que en el backend con controladores.</summary>
public static class ApiResults
{
    public static IResult BadRequest(string? message) => Results.Text(message ?? string.Empty, statusCode: StatusCodes.Status400BadRequest);

    public static IResult NotFound(string message) => Results.Text(message, statusCode: StatusCodes.Status404NotFound);
}
