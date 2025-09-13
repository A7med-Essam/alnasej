using Microsoft.AspNetCore.Mvc;

namespace AlnaseejErp.Shared.RequestAndResponse
{
    public class ErrorObjectResult : ObjectResult
    {
        public ErrorObjectResult(int statusCode, object error) : base(error)
        {
            this.StatusCode = statusCode;
        }
    }
}
