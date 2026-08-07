using Dtos;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using System;
using System.ComponentModel;
using System.Net;
using System.Reflection;
using System.Text.Json;
using System.Threading.Tasks;

namespace API.Middlewares
{
    //Hàm do AI sinh ra
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        public GlobalExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";

            int statusCode = (int)HttpStatusCode.InternalServerError;
            string errorCode = "INTERNAL_SERVER_ERROR";
            string message = "Đã có lỗi xảy ra trong quá trình xử lý hệ thống.";
            string fieldName = "";

            if (exception is SqlException sqlEx)
            {
                int errorCodeFromSql = sqlEx.Number - 50000;

                if (errorCodeFromSql == (int)DTO_ErrorCode.Account_Not_Found)
                {
                    statusCode = 404;
                    errorCode = DTO_ErrorCode.Account_Not_Found.ToString();
                    message = GetEnumDescription(DTO_ErrorCode.Account_Not_Found);
                    fieldName = "id";
                }
                else if (errorCodeFromSql == (int)DTO_ErrorCode.User_Already_Exists)
                {
                    statusCode = 409;
                    errorCode = DTO_ErrorCode.User_Already_Exists.ToString();
                    message = GetEnumDescription(DTO_ErrorCode.User_Already_Exists);
                    fieldName = "username";
                }
                else
                {
                    statusCode = (int)HttpStatusCode.BadRequest;
                    errorCode = "DATABASE_ERROR";
                    message = sqlEx.Message;
                }
            }
            else if (exception is ArgumentException || exception is InvalidOperationException)
            {
                if (exception.Message.StartsWith("DAYOFF_CONFLICT:"))
                {
                    statusCode = 409;
                    errorCode = "DAYOFF_CONFLICT";
                    message = exception.Message.Replace("DAYOFF_CONFLICT: ", "");
                }
                else
                {
                    statusCode = (int)HttpStatusCode.BadRequest;
                    errorCode = "BAD_REQUEST";
                    message = exception.Message;
                }
            }

            context.Response.StatusCode = statusCode;

            var errorResponse = new ErrorResponse
            {
                Error = new ErrorDetailInfo
                {
                    Code = errorCode,
                    Message = message,
                    Details = new List<ErrorDetail>
                    {
                        new ErrorDetail { Field = fieldName, Issue = errorCode }
                    }
                }
            };

            var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
            var jsonResponse = JsonSerializer.Serialize(errorResponse, options);

            return context.Response.WriteAsync(jsonResponse);
        }
        private static string GetEnumDescription(Enum value)
        {
            FieldInfo field = value.GetType().GetField(value.ToString());
            if (field != null)
            {
                var attribute = Attribute.GetCustomAttribute(field, typeof(DescriptionAttribute)) as DescriptionAttribute;
                if (attribute != null)
                {
                    return attribute.Description;
                }
            }
            return value.ToString();
        }
    }
}
