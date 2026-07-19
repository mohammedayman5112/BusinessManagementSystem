using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WebApiDotnet.Models;
using WebApiDotnet.Services;

namespace WebApiDotnet
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllers().ConfigureApiBehaviorOptions(options =>
                  options.SuppressModelStateInvalidFilter = true);

            // Swagger/OpenAPI
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddDbContext<WebApiDotnet.Models.Context>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("cs")));

            // Register JwtService and other services
            builder.Services.AddScoped<JwtService>();
            builder.Services.AddScoped<RefreshTokenService>();
            builder.Services.AddScoped<IEmailService, EmailService>();

            // Configure JWT authentication
            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                var key = builder.Configuration["Jwt:Key"];
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = builder.Configuration["Jwt:Issuer"],
                    ValidAudience = builder.Configuration["Jwt:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key))
                };
            });
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("MyPolicy", policy =>
                {
                    policy.AllowAnyOrigin()
                          .AllowAnyMethod()
                          .AllowAnyHeader();

                });
            });

            // Authorization policies
            builder.Services.AddAuthorization(options =>
            {
                options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
            });

            var app = builder.Build();


            // Configure the HTTP request pipeline.
            app.UseCors("MyPolicy");

            // Global error handling
            app.UseMiddleware<WebApiDotnet.Infrastructure.ErrorHandlingMiddleware>();

            if (app.Environment.IsDevelopment() || app.Environment.IsStaging())
            {
                app.UseSwagger();
                app.UseSwaggerUI(options =>
                {
                    options.SwaggerEndpoint("/swagger/v1/swagger.json", "WebApiDotnet v1");
                    options.RoutePrefix = "swagger";
                });
            }

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            // Seed admin user from configuration
            try
            {
                using (var scope = app.Services.CreateScope())
                {
                    var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();
                    var context = scope.ServiceProvider.GetRequiredService<Context>();
                    var passwordHasher = new PasswordHasher<WebApiDotnet.Models.User>();

                    var adminSection = config.GetSection("AdminUser");
                    var adminUserName = adminSection["UserName"];
                    var adminEmail = adminSection["Email"];
                    var adminPassword = adminSection["Password"];

                    if (!string.IsNullOrWhiteSpace(adminUserName) && !string.IsNullOrWhiteSpace(adminPassword))
                    {
                        var exists = context.Users.Any(u => u.UserName == adminUserName || u.Email == adminEmail);
                        if (!exists)
                        {
                            var admin = new WebApiDotnet.Models.User
                            {
                                UserName = adminUserName,
                                Email = adminEmail,
                                Role = "Admin"
                            };
                            admin.PasswordHash = passwordHasher.HashPassword(admin, adminPassword);
                            context.Users.Add(admin);
                            context.SaveChanges();
                        }
                    }
                }
            }
            catch
            {
                // seeding should not break app startup in demo mode
            }

            app.Run();
        }
    }
}


