using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.OpenApi.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AlnaseejErp.API.Extensions;
using AlnaseejErp.Shared.Helpers;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using System.Text.Json.Serialization;
using AlnaseejErp.Shared.RequestAndResponse;
using AlnaseejErp.Domain.Seed;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Diagnostics;
using AlnaseejErp.Shared.Helpers.CustomMessages;
using AlnaseejErp.Shared;

namespace AlnaseejErp.API
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        [Obsolete]
        public void ConfigureServices(IServiceCollection services)
        {

            services.RegisterServices(Configuration);
            //services.AddControllers();
            services.AddControllers()
                .AddNewtonsoftJson(options => options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore);
            // auto Validation Response
            services.AddMvc()
            .SetCompatibilityVersion(CompatibilityVersion.Version_2_2)
            .ConfigureApiBehaviorOptions(options =>
            {
                options.InvalidModelStateResponseFactory = context =>
                {
                    //var problems = new CustomBadRequest(context);
                    //return new  BadRequestObjectResult(problems);
                    var result = new GlobalResponse(context);
                    return new ErrorObjectResult(result.StatusCode, result);
                };
            });
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            app.UseCors(builder =>
                builder.AllowAnyOrigin()
                    .AllowAnyMethod()
                    .AllowAnyHeader()
            );
            //Newtonsoft.Json.JsonConvert.DefaultSettings = () => new JsonSerializerSettings
            //{
            //    ContractResolver = new CamelCasePropertyNamesContractResolver()
            //};
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            //app.ConfigureCustomExceptionMiddleware();
            app.UseExceptionHandler(a => a.Run(async context =>
            {
                var exceptionHandlerPathFeature = context.Features.Get<IExceptionHandlerPathFeature>();
                var exception = exceptionHandlerPathFeature.Error;
                if (exception is BusinessException businessException)
                {
                    var errorMessages = AlnaseejErpMessagesHelper.GetErrorMessageById((int)businessException.ErrorMessageEnum) ?? new List<string>
                                        {
                                           string.Format( Constants.Default_Error_MessageEn , (int)businessException.ErrorMessageEnum),
                                           string.Format(Constants.Default_Error_MessageAr , (int)businessException.ErrorMessageEnum)
                                        };
                    var LocalizedErrorMessage = GlobalParam.IsArabic ? String.Format(errorMessages[1], businessException.MessageArgs) : String.Format(errorMessages[0], businessException.MessageArgs);
                    var result = new GlobalResponse().ErrorResult(LocalizedErrorMessage, errorCode: (int)businessException.ErrorMessageEnum, businessException.StatusCode);
                    context.Response.StatusCode = businessException.StatusCode;
                    await context.Response.WriteAsJsonAsync( result );
                }
                else
                {
                    var defaultErrorResponse = new GlobalResponse().ErrorResult(exception.Message, errorCode: 0, StatusCodes.Status500InternalServerError);
                    context.Response.StatusCode = StatusCodes.Status400BadRequest;
                    await context.Response.WriteAsJsonAsync(defaultErrorResponse);
                }
            }));
            app.SeedDb(env.IsDevelopment());
            app.UseAuthentication();

            app.UseDefaultFiles();
            app.UseStaticFiles();
            app.UseHttpsRedirection();

            app.UseRouting();
            app.UseAuthorization();
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "AlnaseejErp  Apis");
                // c.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.None);
            });
            app.UseEndpoints(endpoints => { 
                endpoints.MapControllers();
             endpoints.MapFallbackToController("Index", "FallBack");
            
            });
        }
    }
}
