using DPMS.DbContexts;
using Microsoft.EntityFrameworkCore;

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

            // Dependency Injection
            builder.Services.AddDbContext<DPMSContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DPMSContext"))
            );

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.MapControllers();
            app.Run();
        }
    }
}
