
using System;
using CustomerSupport.Application.DependencyInjection;
using CustomerSupport.Infrastructure.DependencyInjection;
using CustommerSupportData.Context;
using CustommerSupportData.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

namespace CustommerSupportAPi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var configuration = builder.Configuration;
            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
           // builder.Services.AddOpenApi();

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();


            // DB (MySQL - Pomelo)
            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseMySql(
                    configuration.GetConnectionString("DefaultConnection"),
                    ServerVersion.AutoDetect(configuration.GetConnectionString("DefaultConnection"))
                ));

            // Add layered DI
            builder.Services.AddApplicationServices();
            builder.Services.AddDataServices(configuration);
            builder.Services.AddInfrastructureServices(configuration);

            // Identity, Authentication, Controllers, Swagger are registered inside DI extension methods above
            builder.Services.AddControllers();

            // Swagger (light)
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "CustomerSupport API", Version = "v1" });
                // JWT security definition will be added in Infrastructure DI
            });


            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseSwagger();
                app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "CustomerSupport API v1"));

                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
