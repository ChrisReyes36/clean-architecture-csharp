namespace API.Errors
{
    public class CodeErrorResponse(int statusCode, string? message = null)
    {
        public int StatusCode { get; set; } = statusCode;
        public string Message { get; set; } = message ?? GetDefaultMessageStatusCode(statusCode);

        private static string GetDefaultMessageStatusCode(int statusCode)
        {
            return statusCode switch
            {
                400 => "The submitted request contains errors",
                401 => "You do not have authorization for this resource",
                404 => "The requested resource was not found",
                500 => "Errors occurred on the server",
                _ => string.Empty
            };
        }
    }
}
