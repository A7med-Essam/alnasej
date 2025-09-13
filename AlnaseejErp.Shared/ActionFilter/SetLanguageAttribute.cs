using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Mvc.Filters;
using AlnaseejErp.Shared.Helpers.ClaimsHelper;

namespace AlnaseejErp.Shared.ActionFilter
{
    public class SetLanguageAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var header = context.HttpContext.Request.Headers;

            if (header["Language"].Count > 0)
            {
                GlobalParam.IsArabic = header["Language"].ToString().ToUpper() == "AR";
            }
            base.OnActionExecuting(context);
        }
    }
}
