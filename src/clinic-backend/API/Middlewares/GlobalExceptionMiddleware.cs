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

                if (sqlEx.Message.StartsWith("NOT_FOUND:"))
                {
                    statusCode = 404;
                    errorCode = "NOT_FOUND";
                    message = sqlEx.Message.Substring(sqlEx.Message.IndexOf(':') + 1).Trim();
                }
                else if (errorCodeFromSql == (int)DTO_ErrorCode.Account_Not_Found)
                {
                    statusCode = 404;
                    errorCode = DTO_ErrorCode.Account_Not_Found.ToString();
                    message = GetEnumDescription(DTO_ErrorCode.Account_Not_Found);
                }
                else if (errorCodeFromSql == (int)DTO_ErrorCode.User_Already_Exists)
                {
                    statusCode = 409;
                    errorCode = DTO_ErrorCode.User_Already_Exists.ToString();
                    message = GetEnumDescription(DTO_ErrorCode.User_Already_Exists);
                }
                else if (sqlEx.Number == 50001 || errorCodeFromSql == 50001)
                {
                    statusCode = 409;
                    errorCode = "SHIFT_OVERLAP";
                    message = sqlEx.Message.Substring(sqlEx.Message.IndexOf(':') + 1).Trim();
                }
                else if (sqlEx.Number == 50002 || errorCodeFromSql == 50002)
                {
                    statusCode = 409;
                    errorCode = "FULL_SLOT";
                    message = sqlEx.Message.Substring(sqlEx.Message.IndexOf(':') + 1).Trim();
                }
                else if (sqlEx.Message.Contains("ALREADY_CANCELED:"))
                {
                    statusCode = 422;
                    errorCode = "ALREADY_CANCELED";
                    message = sqlEx.Message.Substring(sqlEx.Message.IndexOf(':') + 1).Trim();
                }
                else if (sqlEx.Message.Contains("INVALID_STATUS:"))
                {
                    statusCode = 422;
                    errorCode = "INVALID_STATUS";
                    message = sqlEx.Message.Substring(sqlEx.Message.IndexOf(':') + 1).Trim();
                }
                else if (errorCodeFromSql == (int)DTO_ErrorCode.Email_Already_Exists)
                {
                    statusCode = 409;
                    errorCode = DTO_ErrorCode.Email_Already_Exists.ToString();
                    message = GetEnumDescription(DTO_ErrorCode.Email_Already_Exists);
                }
                else if (errorCodeFromSql == (int)DTO_ErrorCode.Phone_Already_Exists)
                {
                    statusCode = 409;
                    errorCode = DTO_ErrorCode.Phone_Already_Exists.ToString();
                    message = GetEnumDescription(DTO_ErrorCode.Phone_Already_Exists);
                }
                else
                {
                    statusCode = (int)HttpStatusCode.BadRequest;
                    errorCode = "DATABASE_ERROR";
                    message = sqlEx.Message;
                }
            }
            else if (exception is ArgumentException || exception is InvalidOperationException || exception.GetType() == typeof(Exception))
            {
                if (exception.Message.StartsWith("NOT_FOUND:"))
                {
                    statusCode = 404;
                    errorCode = "NOT_FOUND";
                    message = exception.Message.Substring(exception.Message.IndexOf(':') + 1).Trim();
                }
                else if (exception.Message.StartsWith("DUPLICATE_JOB:"))
                {
                    statusCode = 409; 
                    errorCode = "DUPLICATE_JOB";
                    message = exception.Message.Substring(exception.Message.IndexOf(':') + 1).Trim(); 
                }
                else if(exception.Message.StartsWith("DAYOFF_CONFLICT:"))
                {
                    statusCode = 409;
                    errorCode = "DAYOFF_CONFLICT";
                    message = exception.Message.Substring(exception.Message.IndexOf(':') + 1).Trim();
                }
                else if (exception.Message.StartsWith("DATABASE_ERROR:"))
                {
                    statusCode = 500;
                    errorCode = "DATABASE_ERROR";
                    message = exception.Message.Substring(exception.Message.IndexOf(':') + 1).Trim();
                }
                else if (exception.Message.StartsWith("TIME_OUT:"))
                {
                    statusCode = 408; 
                    errorCode = "TIME_OUT";
                    message = exception.Message.Substring(exception.Message.IndexOf(':') + 1).Trim();
                }
                else if (exception.Message.Contains("INTERNAL_ERROR") || exception.Message.Contains("NODE_WORKER_ERROR"))
                {
                    statusCode = 502; 
                    errorCode = "WORKER_CONNECTION_ERROR";
                    message = exception.Message;
                }
                else if (exception.Message.StartsWith("UNAUTHORIZED:"))
                {
                    statusCode = 401;
                    errorCode = "UNAUTHORIZED";
                    message = exception.Message.Substring(exception.Message.IndexOf(':') + 1).Trim();
                }
                else if (exception.Message.StartsWith("FORBIDDEN:"))
                {
                    statusCode = 403;
                    errorCode = "FORBIDDEN";
                    message = exception.Message.Substring(exception.Message.IndexOf(':') + 1).Trim();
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
            FieldInfo? field = value.GetType().GetField(value.ToString());
            if (field != null)
            {
                Attribute? attribute = Attribute.GetCustomAttribute(field, typeof(DescriptionAttribute));
                if (attribute is DescriptionAttribute descriptionAttribute)
                {
                    return descriptionAttribute.Description;
                }
            }
            return value.ToString();
        }
    }
}
