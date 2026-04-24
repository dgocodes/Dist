using Dist.Api.Core.Abstractions;

namespace Dist.Api.Core.Extensions;

public static class ResultExtensions
{
    public static IResult ToProcessResult(this Result result)
    {
        if (result.IsSuccess) return Results.Ok();

        return result.Error.Code switch
        {
            var code when code.Contains("NotFound") => Results.NotFound(result.Error),
            var code when code.Contains("Invalid") || code.Contains("Empty") => Results.BadRequest(result.Error),
            var code when code.Contains("Unauthorized") => Results.Unauthorized(),
            var code when code.Contains("Conflict") => Results.Conflict(result.Error),
            _ => Results.UnprocessableEntity(result.Error)
        };
    }

    public static IResult ToProcessResult<T>(this Result<T> result)
    {
        if (result.IsSuccess) return Results.Ok(result.Value);

        return ((Result)result).ToProcessResult();
    }
}