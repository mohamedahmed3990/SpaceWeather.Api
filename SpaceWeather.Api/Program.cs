
using Microsoft.AspNetCore.Authentication.JwtBearer;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SpaceWeather.Api.Context;
using SpaceWeather.Api.Services;
using SpaceWeather.Api.Entites;
using SpaceWeather.Api.Services.Auth;
using System.Security.Claims;

namespace SpaceWeather.Api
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



            builder.Services.AddDbContext<SpaceWeatherDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("defaultConnection"));
            });


            builder.Services.AddIdentityCore<AppUser>(options =>
            {
                options.Password.RequiredLength = 8;
                options.User.RequireUniqueEmail = true;

            }).AddEntityFrameworkStores<SpaceWeatherDbContext>();


            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                var secretKey = builder.Configuration.GetValue<string>("JWT:secretKey");
                var Key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));

                options.TokenValidationParameters = new()
                {
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    IssuerSigningKey = Key,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromHours(1)
                };
            });

            builder.Services.AddAuthorization(options =>

            {
                options.AddPolicy(Constant.Policies.ForAdmin, builder => builder.RequireClaim(ClaimTypes.Role, "admin"));

                options.AddPolicy(Constant.Policies.ForUser, builder => builder.RequireClaim(ClaimTypes.Role, "user"));

            });


            builder.Services.AddScoped<IAuthService, AuthService>();

            builder.Services.AddScoped<IReportService, ReportService>();


            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();


            app.UseAuthentication();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
