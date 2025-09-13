using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Mvc.Filters;
using AlnaseejErp.Shared.Helpers.ClaimsHelper;

namespace AlnaseejErp.Shared.ActionFilter
{
    public class TokenValidatorAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var path = context.HttpContext.Request.Path.Value;
            var header = context.HttpContext.Request.Headers;

            base.OnActionExecuting(context);
        }
    }
}
