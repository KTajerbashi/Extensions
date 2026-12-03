using Extensions.Token.Services;
using Scalar.AspNetCore;   // 👈 add this

namespace Extensions.Token.WebApi;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        builder.AddServiceDefaults();

        builder.Services.AddControllers();
        builder.Services.AddOpenApi();

        builder.Services.AddTokenProvider(options =>
        {
            builder.Configuration.GetSection("Token").Bind(options);
        });

        var app = builder.Build();

        app.MapDefaultEndpoints();

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();                 // serves /openapi/v1.json
            app.MapScalarApiReference();      // 👈 UI at /scalar/v1
        }

        app.UseHttpsRedirection();
        app.UseAuthorization();
        app.MapControllers();
        app.Run();
    }
}