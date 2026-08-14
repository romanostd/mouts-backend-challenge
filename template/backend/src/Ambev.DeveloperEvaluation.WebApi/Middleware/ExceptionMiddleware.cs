using Ambev.DeveloperEvaluation.Common.Validation;
using Ambev.DeveloperEvaluation.Domain.Exceptions;
using Ambev.DeveloperEvaluation.WebApi.Common;
using FluentValidation;
using System.Text.Json;

namespace Ambev.DeveloperEvaluation.WebApi.Middleware;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;

    public ExceptionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ValidationException ex)
        {
            await WriteAsync(context, StatusCodes.Status400BadRequest, new ApiResponse
            {
                Success = false,
                Message = "Validation Failed",
                Errors = ex.Errors.Select(error => (ValidationErrorDetail)error)
            }, "ValidationError", "Invalid input data", ex.Message);
        }
        catch (DomainException ex)
        {
            await WriteAsync(context, StatusCodes.Status400BadRequest, new ApiResponse
            {
                Success = false,
                Message = ex.Message
            }, "BusinessRuleError", "Business rule violation", ex.Message);
        }
        catch (KeyNotFoundException ex)
        {
            await WriteAsync(context, StatusCodes.Status404NotFound, new ApiResponse
            {
                Success = false,
                Message = ex.Message
            }, "ResourceNotFound", "Resource not found", ex.Message);
        }
        catch (UnauthorizedAccessException ex)
        {
            await WriteAsync(context, StatusCodes.Status401Unauthorized, new ApiResponse
            {
                Success = false,
                Message = ex.Message
            }, "AuthenticationError", "Authentication failed", ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            await WriteAsync(context, StatusCodes.Status400BadRequest, new ApiResponse
            {
                Success = false,
                Message = ex.Message
            }, "OperationError", "Invalid operation", ex.Message);
        }
    }

    private static Task WriteAsync(
        HttpContext context,
        int statusCode,
        ApiResponse response,
        string type,
        string error,
        string detail)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = statusCode;

        var payload = new
        {
            type,
            error,
            detail,
            response.Success,
            response.Message,
            response.Errors
        };

        var jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        return context.Response.WriteAsync(JsonSerializer.Serialize(payload, jsonOptions));
    }
}
