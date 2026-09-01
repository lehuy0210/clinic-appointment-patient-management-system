using Dtos;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using System;
using System.ComponentModel;
using System.Net;
using System.Reflection;
using System.Text.Json;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace API.Middlewares
{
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
                // BẮT TRỰC TIẾP MÃ LỖI (SQL ERROR NUMBERS) TỪ T-SQL BẠN ĐÃ VIẾT
                if (sqlEx.Number == 51001)
                {
                    statusCode = 409;
                    errorCode = "Email_Already_Exists";
                    message = "Email này đã được sử dụng bởi người khác.";
                }
                else if (sqlEx.Number == 51002)
                {
                    statusCode = 409;
                    errorCode = "Phone_Already_Exists";
                    message = "Số điện thoại này đã được sử dụng bởi người khác.";
                }
                else if (sqlEx.Number == 51003 || sqlEx.Message.Contains("User_Already_Exists"))
                {
                    statusCode = 409;
                    errorCode = "User_Already_Exists";
                    message = "Tên đăng nhập đã tồn tại.";
                }
                else if (sqlEx.Number == 51004)
                {
                    statusCode = 404;
                    errorCode = "Account_Not_Found";
                    message = "Tài khoản không tồn tại.";
                }
                else if (sqlEx.Number == 50001 || sqlEx.Message.Contains("SHIFT_OVERLAP:"))
                {
                    statusCode = 409;
                    errorCode = "SHIFT_OVERLAP";
                    message = sqlEx.Message.Substring(sqlEx.Message.IndexOf(':') + 1).Trim();
                }
                else if (sqlEx.Number == 50002 || sqlEx.Message.Contains("FULL_SLOT:"))
                {
                    statusCode = 409;
                    errorCode = "FULL_SLOT";
                    message = sqlEx.Message.Substring(sqlEx.Message.IndexOf(':') + 1).Trim();
                }
                else if (sqlEx.Number == 50003 || sqlEx.Message.Contains("TIMESLOT_CONFLICT:"))
                {
                    statusCode = 409;
                    errorCode = "TIMESLOT_CONFLICT";
                    message = sqlEx.Message.Substring(sqlEx.Message.IndexOf(':') + 1).Trim();
                }

                else if (sqlEx.Message.Contains("NOT_FOUND:") || sqlEx.Message.Contains("DOCTOR_NOT_FOUND:"))
                {
                    statusCode = 404;
                    errorCode = "NOT_FOUND";
                    message = sqlEx.Message.Substring(sqlEx.Message.IndexOf(':') + 1).Trim();
                }
                else if (sqlEx.Message.Contains("DUPLICATE_JOB:"))
                {
                    statusCode = 409;
                    errorCode = "DUPLICATE_JOB";
                    message = sqlEx.Message.Substring(sqlEx.Message.IndexOf(':') + 1).Trim();
                }
                else if (sqlEx.Message.Contains("DAYOFF_CONFLICT:"))
                {
                    statusCode = 409;
                    errorCode = "DAYOFF_CONFLICT";
                    message = sqlEx.Message.Substring(sqlEx.Message.IndexOf(':') + 1).Trim();
                }
                else if (sqlEx.Message.Contains("OUT_OF_STOCK:"))
                {
                    statusCode = 409;
                    errorCode = "OUT_OF_STOCK";
                    message = sqlEx.Message.Substring(sqlEx.Message.IndexOf(':') + 1).Trim();
                }
                else if (sqlEx.Message.Contains("PRESCRIPTION_ALREADY_EXISTS:"))
                {
                    statusCode = 409;
                    errorCode = "PRESCRIPTION_ALREADY_EXISTS";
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
                else if (sqlEx.Message.Contains("UNAUTHORIZED_DOCTOR:") || sqlEx.Message.Contains("DOCTOR_NOT_AUTHORIZED:") || sqlEx.Message.Contains("FORBIDDEN:"))
                {
                    statusCode = 403;
                    errorCode = "FORBIDDEN";
                    message = sqlEx.Message.Substring(sqlEx.Message.IndexOf(':') + 1).Trim();
                }
                else if (sqlEx.Message.Contains("UNAUTHORIZED:"))
                {
                    statusCode = 401;
                    errorCode = "UNAUTHORIZED";
                    message = sqlEx.Message.Substring(sqlEx.Message.IndexOf(':') + 1).Trim();
                }
                else if (sqlEx.Message.Contains("INVALID_QUANTITY:"))
                {
                    statusCode = 400;
                    errorCode = "BAD_REQUEST";
                    message = sqlEx.Message.Substring(sqlEx.Message.IndexOf(':') + 1).Trim();
                }
                else if (sqlEx.Message.Contains("BAD_REQUEST:"))
                {
                    statusCode = 400;
                    errorCode = "BAD_REQUEST";
                    message = sqlEx.Message.Substring(sqlEx.Message.IndexOf(':') + 1).Trim();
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
                else if (exception.Message.StartsWith("DAYOFF_CONFLICT:"))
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
