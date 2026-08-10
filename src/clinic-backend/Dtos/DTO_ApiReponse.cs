using System.Collections.Generic;


namespace Dtos
{

    //Hàm do AI sinh ra

    public class SuccessDetail
    {
        public string? Field { get; set; }
        public string? Issue { get; set; }
    }

    public class SuccessResponse
    {
        public SuccessDetailInfo Success { get; set; } = new();

        public object? DataReponse { get; set; }
    }

    public class SuccessDetailInfo
    {
        public string Code { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public List<SuccessDetail>? Details { get; set; }
    }
    public class ErrorDetail
    {
        public string? Field { get; set; }
        public string? Issue { get; set; }
    }

    public class ErrorResponse
    {
        public ErrorDetailInfo Error { get; set; } = new();
    }

    public class ErrorDetailInfo
    {
        public string Code { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public List<ErrorDetail>? Details { get; set; }
    }
}
