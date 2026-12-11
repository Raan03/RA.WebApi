
using Microsoft.EntityFrameworkCore;
using RA.WebApi.Data;
using Scalar.AspNetCore;
using System.Reflection.Metadata;

namespace RA.WebApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();

            builder.Services.AddDbContext<ApplicationDbContext>(
                options =>
                {
                    options.UseNpgsql(connectionString: builder.Configuration.GetConnectionString("DefaultConnection"));

                    if (builder.Environment.IsDevelopment())
                    {
                        options.EnableSensitiveDataLogging();
                        options.EnableDetailedErrors();
                    }
                });
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi("v1", options =>
            {
                options.AddDocumentTransformer((doc, _, _) =>
                {
                    doc.Info = new Microsoft.OpenApi.OpenApiInfo
                    {
                        Title = "RA.WebApi",
                        Version = "1.0",
                        Description = "A simple Web API for Blazor",
                    };

                    return Task.CompletedTask;
                });
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi("/openapi/v1.json");

                app.MapScalarApiReference();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
