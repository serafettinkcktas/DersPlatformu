using Domain.Exceptions;
using Domain.Exceptions.Department;
using Domain.Exceptions.Faculty;
using Domain.Exceptions.Semester;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Api;

public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var (status, title) = exception switch
        {
            NotFoundException => (StatusCodes.Status404NotFound, "Bulunamadı"),
            ConflictException => (StatusCodes.Status409Conflict, "Çakışma"),
            UnauthorizedException => (StatusCodes.Status401Unauthorized, "Yetkisiz"),
            DomainException   => (StatusCodes.Status400BadRequest, "Geçersiz istek"),
            _                 => (StatusCodes.Status500InternalServerError, "Sunucu hatası")
        };

        if (status == StatusCodes.Status500InternalServerError)
            logger.LogError(exception, "Beklenmeyen hata");

        var problem = new ProblemDetails
        {
            Status = status,
            Title = title,
            Detail = status == 500 ? "Beklenmeyen bir hata oluştu." : exception.Message
        };
        // cakisma varsa geri donuste bir id verecegim ki bolume git yapilabilsin.
        // TODO : bolume git kisminda yetki kontrolu yapilmali yani a fakultesindeki bir ksii b fakultesine gidememeli 
        switch (exception)
        {
            case DepartmentNameExistsException dex:
                problem.Extensions["bolumId"] = dex.bolumId;
                problem.Extensions["bolumAdi"] = dex.bolumAdi;
                break;
            case ActiveSemesterExistsException sex:
                problem.Extensions["donemId"] = sex.donemId;
                problem.Extensions["donemAdi"] = sex.donemAdi;
                break;
        }

        httpContext.Response.StatusCode = status;
        await httpContext.Response.WriteAsJsonAsync(problem, cancellationToken);
        return true;
    }
}