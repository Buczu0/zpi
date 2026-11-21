using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace WebStore.Web.Api;

public sealed class ApiExceptionFilter(ILogger<ApiExceptionFilter> logger) : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        var (status, title) = context.Exception switch
        {
            ArgumentException => (400, "Niepoprawne dane żądania."),
            KeyNotFoundException => (404, "Nie znaleziono wskazanego zasobu."),
            InvalidOperationException => (409, "Operacja narusza reguły danych."),
            _ => (500, "Wystąpił błąd serwera.")
        };
        if (status == 500) logger.LogError(context.Exception, "Nieoczekiwana awaria obsługi API.");
        context.Result = new ObjectResult(new ProblemDetails
        {
            Status = status, Title = title,
            Detail = status == 500 ? "Nie udało się wykonać operacji." : context.Exception.Message,
            Instance = context.HttpContext.Request.Path
        }) { StatusCode = status, ContentTypes = { "application/problem+json" } };
        context.ExceptionHandled = true;
    }
}
