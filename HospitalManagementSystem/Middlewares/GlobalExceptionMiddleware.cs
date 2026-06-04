using Microsoft.Data.SqlClient;
using System.Net;
using System.Text.Json;

namespace Middlewares
{
    public class GlobalExceptionMiddleware
    {
        //to go to the next middleware/component
        private readonly RequestDelegate _next;

        //to logg the exceptions (overall exceptions)
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        //this constructor will automatically provide next middleware and logger services
        public GlobalExceptionMiddleware(RequestDelegate next,ILogger<GlobalExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        // a helper method inorder to dont repeat the code in two catch blocks
       private async Task HandleExceptionAsync(HttpContext context,string message,int statusCode,string error)
        {
            context.Response.ContentType = "application/json";

            context.Response.StatusCode = statusCode;

            var response = new //object to store the exception info
            {
                Success = false,
                Message = message,
                Error = error
            };

            var json = JsonSerializer.Serialize(response); // object -> json

            await context.Response.WriteAsync(json); //sending the info to client in json format
        }

        //invoke async method - automatically executes for every request
        public async Task InvokeAsync(HttpContext context) //context variable contains the all entire info about the http req
        {
            try
            {
                await _next(context); // to pass the req to next thing

            }
            catch(SqlException e)
            {
                _logger.LogError(e, e.Message); //logs the exception

                await HandleExceptionAsync(context,"Databse Error",500,e.Message);

            }
            catch(Exception ex)
            {
                _logger.LogError(ex, ex.Message); //logs the exception


                await HandleExceptionAsync(context, "Internal Server Error", 500,ex.Message);

            }

        }

    }
}
