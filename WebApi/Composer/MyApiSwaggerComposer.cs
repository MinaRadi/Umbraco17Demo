using Microsoft.Extensions.Options;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;
using Umbraco.Cms.Api.Management.OpenApi;
using Umbraco.Cms.Core.Composing;

namespace WebApi.Composer
{
    public class MyApiSwaggerComposer : IComposer
    {
        public void Compose(IUmbracoBuilder builder)
        {
            builder.Services.ConfigureOptions<MyApiSwaggerGenOptions>();
        }
    }
    public class MyApiSwaggerGenOptions : IConfigureOptions<SwaggerGenOptions>
    {
        public void Configure(SwaggerGenOptions options)
        {
            options.SwaggerDoc(
                "news-api-v1",
                new OpenApiInfo
                {
                    Title = "News API",
                    Version = "1.0",
                    Description = "Custom API endpoints for your application"
                }
            );

        }
    }

}
