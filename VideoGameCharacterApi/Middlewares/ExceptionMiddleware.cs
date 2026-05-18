using System.Net;
using System.Text.Json;
using VideoGameCharacterApi.Dtos;

namespace VideoGameCharacterApi.Middlewares
{
    public class ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger, IHostEnvironment env)
    {
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await next(context);
            }
            catch (Exception e)
            {
                // 1. Logging: mencatat detail error ke console/file
                logger.LogError(e, "Terjadi error yang tidak ditangani: {Message}", e.Message);

                // 2. Setting response
                context.Response.ContentType = "application/json";
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

                // 3. Buat response rapi
                // Jika di mode Development, tampilkan stack trace. Jika Production, pesan umum saja.
                var response = env.IsDevelopment() ? new ErrorResponse(context.Response.StatusCode, e.Message, e.StackTrace?.ToString()) :
                    new ErrorResponse(context.Response.StatusCode, "Internal Server Error. Silahkan hubungi admin.");

                var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
                var json = JsonSerializer.Serialize(response, options);

                await context.Response.WriteAsync(json);
            }
        }
    }
}
