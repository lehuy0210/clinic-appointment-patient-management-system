using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class DTO_ApiResponse<T>
    {
        public bool Success { get; set; }
        public string Notification { get; set; }

        public T Data { get; set; }
        public List<string> Errors { get; set; }
        public DTO_ApiResponse()
        {
        }

        public static DTO_ApiResponse<T> Ok(T data, string notification = "Thành công")
        {
            return new DTO_ApiResponse<T>
            {
                Success = true,
                Notification = notification,
                Data = data,
                Errors = null
            };
        }

        public static DTO_ApiResponse<T> Fail(string notification, List<string> errors = null)
        {
            return new DTO_ApiResponse<T>
            {
                Success = false,
                Notification = notification,
                Data = default(T),
                Errors = errors
            };
        }
    }
}