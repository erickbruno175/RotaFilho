using RotaFilho.ApiExeptions;
using RotaFilho.ApiResponse;
using RotaFilho.ApiExeptions;
using System.Net;
using System.Text.Json;

namespace RotaFilho.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (AppException ex)
            {
                await HandleAppException(context, ex);
            }
            catch (Exception ex)
            {
                await HandleGenericException(context, ex);
            }
            finally
            {
                await _next(context); // garante que a requisição continue mesmo após tratar a exceção, para evitar bloqueios


            }
        }

        private static async Task HandleAppException(HttpContext context, AppException ex)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = ex.StatusCode;

            var response = new ApiResponse<string>
            {
                Success = false,
                Message = ex.Message,
                Errors = new List<string> { ex.Message }
            };

            await context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }

        private static async Task HandleGenericException(HttpContext context, Exception ex)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

            var response = new ApiResponse<string>
            {
                Success = false,
                Message = "Erro interno no servidor",
                Errors = new List<string> { ex.Message }
            };

            await context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }
    }
}