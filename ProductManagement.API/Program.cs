using Microsoft.IdentityModel.Tokens;
using MySql.Data.MySqlClient;
using ProductManagement.Application.Interface;
using ProductManagement.Application.Services;
using ProductManagement.Infrastructure.Repositories;
using Scalar.AspNetCore;
using System.Text;

namespace ProductManagement.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            var jwtSetting = builder.Configuration.GetSection("Jwt");
            var key = Encoding.UTF8.GetBytes(jwtSetting["Key"]);


            builder.Services.AddAuthentication("Bearer").AddJwtBearer("Bearer" ,options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,

                        ValidIssuer = jwtSetting["Issuer"],
                        ValidAudience = jwtSetting["Audience"],
                        IssuerSigningKey = new SymmetricSecurityKey(key),
                    };
                });


            builder.Services.AddAuthorization();

            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddScoped<AuthService>();

            builder.Services.AddScoped<IProductRepository, ProductRepository>();
            builder.Services.AddScoped<ProductService>();

            builder.Services.AddScoped<IOrderRepository, OrderRepository>();
            builder.Services.AddScoped<OrderService>();


            // Get connection string
            string connStr = builder.Configuration.GetConnectionString("DefaultConnection");
            builder.Services.AddTransient<MySqlConnection>(_ => new MySqlConnection(connStr));
            builder.Services.AddScoped<IProductRepository, ProductRepository>();

            // Add services to the container.
            builder.Services.AddControllers();


            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.MapScalarApiReference(options =>
                {
                    options.WithTitle("My API");
                    options.WithTheme(ScalarTheme.Solarized);
                    //options.HideSidebar();
                });
            }

            app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();
            app.Run();


            app.MapControllers();

            app.Run();
        }
    }
}
