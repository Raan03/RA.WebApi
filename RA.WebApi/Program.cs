
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RA.WebApi.Data;
using RA.WebApi.Models;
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
                    options.EnableSensitiveDataLogging();
                    options.EnableDetailedErrors();

                    options.UseSeeding((context, _) =>
                    {
                        var items = context.Set<TaskerItem>().Any();

                        if (!items)
                        {
                            context.Set<TaskerItem>().AddRange(
                                new TaskerItem { Name = "Task 1", IsCompleted = true , UserId = "user1" },
                                new TaskerItem { Name = "Task 2", IsCompleted = false , UserId = "user1" },
                                new TaskerItem { Name = "Task 3", IsCompleted = true , UserId = "user1" },

                                new TaskerItem { Name = "Task 1", IsCompleted = true, UserId = "user2" },
                                new TaskerItem { Name = "Task 2", IsCompleted = false, UserId = "user2" },
                                new TaskerItem { Name = "Task 3", IsCompleted = true, UserId = "user2" }
                            );
                            context.SaveChanges();
                        }
                    });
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
