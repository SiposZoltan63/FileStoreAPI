
using FileStore.Models;
using FileStore.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

namespace FileStore
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddDbContext<FilestoreContext>(options =>//DI listába felvétel
            {
                options.UseMySQL(builder.Configuration.GetConnectionString("Mysql")!);
            });

            builder.Services.AddScoped<MemoryStream>();
            builder.Services.AddScoped<IFileStore, Services.FileStore>(); //DI listába felvétel
            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.MapScalarApiReference();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
