
using GlobalException.Middleware;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using OpenQA.Selenium;
using System.ComponentModel.DataAnnotations;

namespace GlobalException
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            //app.UseMiddleware<Middleware.GlobalExceptionMiddleware>();
            app.UseGlobalExceptionMiddleware();

            app.MapGet("/getDivision", async (int i) =>
            {
                int res = (i / 0);  // will be caught
                return Results.Ok(res);
            });

            app.MapGet("/servererror", () =>
            {
                throw new Exception("Unexpected crash!");
            });
            //app.MapGet("/badrequest", () =>{
            //    throw new BadHttpRequestException("Invalid input provided!");
            //});

            //app.MapGet("/unauthorized", () =>
            //{
            //    throw new UnauthorizedAccessException("You are not authorized to access this resource!");
            //});

            //app.MapGet("/notfound", () =>
            //{
            //    throw new NotFoundException("Employee not found!");
            //});

            //app.MapGet("/servererror", () =>
            //{
            //    throw new Exception("Unexpected crash!");
            //});
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }


            app.UseHttpsRedirection();

            app.UseAuthorization();
            

            app.MapControllers();

            app.Run();
        }
    }
}
