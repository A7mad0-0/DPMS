using DPMS.DbContexts;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;

namespace DPMS
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllers();
            builder.Services.AddOpenApi();
            builder.Services.AddSwaggerGen();

            var issuer = builder.Configuration["Jwt:Issuer"];
            var audience = builder.Configuration["Jwt:Audience"];
            var signingKey = builder.Configuration["Jwt:Key"];

            if (string.IsNullOrWhiteSpace(issuer) || string.IsNullOrWhiteSpace(audience))
            {
                throw new InvalidOperationException("Jwt:Issuer and Jwt:Audience are required.");
            }

            if (!int.TryParse(builder.Configuration["Jwt:ExpirationMinutes"], out var minutes) || minutes <= 0)
            {
                throw new InvalidOperationException("Jwt:ExpirationMinutes must be a positive integer.");
            }

            if (string.IsNullOrWhiteSpace(signingKey))
            {
                throw new InvalidOperationException("Jwt:Key is required. Configure DPMS User Secrets for development.");
            }

            byte[] key;
            try
            {
                key = Convert.FromBase64String(signingKey);
            }
            catch (FormatException)
            {
                throw new InvalidOperationException("Jwt:Key must be valid Base64.");
            }

            if (key.Length < 32)
            {
                throw new InvalidOperationException("Jwt:Key must contain at least 256 bits.");
            }

            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.IncludeErrorDetails = false;
                    options.MapInboundClaims = false;
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = issuer,
                        ValidateAudience = true,
                        ValidAudience = audience,
                        IgnoreTrailingSlashWhenValidatingAudience = false,
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(key),
                        RequireSignedTokens = true,
                        ValidAlgorithms = new[] { SecurityAlgorithms.HmacSha256 },
                        ValidateLifetime = true,
                        RequireExpirationTime = true,
                        ClockSkew = TimeSpan.Zero
                    };

                    // A signed token may outlive an account or its dentist assignment.
                    options.Events = new JwtBearerEvents
                    {
                        OnTokenValidated = context =>
                        {
                            var principal = context.Principal!;
                            var role = principal.FindFirst(ClaimTypes.Role)?.Value;
                            if (!long.TryParse(principal.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var userId) ||
                                principal.FindAll(ClaimTypes.Role).Count() != 1)
                            {
                                context.Fail("Invalid identity.");
                                return Task.CompletedTask;
                            }

                            try
                            {
                                var dbContext = context.HttpContext.RequestServices.GetRequiredService<DPMSContext>();
                                var valid = dbContext.Users.Any(x => x.Id == userId && x.IsActive &&
                                    ((role == "Admin" && x.IsAdmin) ||
                                     (role == "Dentist" && !x.IsAdmin &&
                                      dbContext.Dentists.Any(d => d.UserId == x.Id && d.IsActive))));

                                if (!valid)
                                {
                                    context.Fail("Invalid identity.");
                                }
                            }
                            catch (Exception ex)
                            {
                                // If account verification fails, do not accept the token or expose request headers.
                                var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<Program>>();
                                logger.LogError("Account verification failed: {ErrorType}", ex.GetType().Name);
                                context.Fail("Unable to verify account.");
                            }

                            return Task.CompletedTask;
                        }
                    };
                });
            builder.Services.AddAuthorization();

            if (builder.Environment.IsDevelopment())
            {
                builder.Services.AddCors(options =>
                {
                    options.AddPolicy("LocalDevelopment", policy =>
                        policy.WithOrigins("http://localhost:4200").AllowAnyHeader().AllowAnyMethod());
                });
            }

            // Dependency Injection
            builder.Services.AddDbContext<DPMSContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DPMSContext"))
            );

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            if (app.Environment.IsDevelopment())
            {
                app.UseCors("LocalDevelopment");
            }
            app.UseAuthentication();
            app.UseAuthorization();
            app.MapControllers();
            app.Run();
        }
    }
}
