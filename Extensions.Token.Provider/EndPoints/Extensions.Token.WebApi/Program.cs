using Extensions.Token.Services;
using Extensions.Token.Services.Options;
using Extensions.Token.WebApi.TokenProvider;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi;
using Scalar.AspNetCore;
using System.Reflection;

namespace Extensions.Token.WebApi;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.AddServiceDefaults();

        // Controllers
        builder.Services.AddControllers();

        // Token Provider
        builder.Services.AddTokenProvider(builder.Configuration, options =>
        {
            builder.Configuration
                .GetSection("Token")
                .Bind(options);
        });
        builder.Services.Configure<TokenClientsOptions>(builder.Configuration.GetSection(TokenOptions.SectionName));

        // OpenAPI
        builder.Services.AddOpenApi();

        // Swagger
        builder.Services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Extensions.Token API",
                Version = "v1",
                Description = "JWT and JWE Token Management API"
            });

            var xmlFile =
                $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";

            var xmlPath = Path.Combine(
                AppContext.BaseDirectory,
                xmlFile);

            if (File.Exists(xmlPath))
                options.IncludeXmlComments(xmlPath);

            options.AddSecurityDefinition("Bearer",
                new OpenApiSecurityScheme
                {
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    Description = "Enter your JWT token"
                });

            options.AddSecurityRequirement(document =>
                new OpenApiSecurityRequirement
                {
                    [new OpenApiSecuritySchemeReference(
                        "Bearer", document)] = []
                });
        });

        builder.Services.AddScoped<ITokenService, TokenService>();

        var app = builder.Build();

        app.MapDefaultEndpoints();

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.MapScalarApiReference();

            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint(
                    "/swagger/v1/swagger.json",
                    "Extensions.Token API v1");

                c.RoutePrefix = "swagger";
            });
        }

        app.UseHttpsRedirection();

        app.UseAuthorization();

        app.MapControllers();

        app.Run();
    }
}