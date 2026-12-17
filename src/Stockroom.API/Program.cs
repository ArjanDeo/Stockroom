using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Stockroom.DataAccess.Database;
using Stockroom.DataAccess.Exceptions;

namespace Stockroom.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            string? connectionString = builder.Configuration.GetConnectionString("Stockroom");
            if (connectionString == null)
            {
                throw new ConfigurationException("ConnectionStrings:Stockroom is missing from appsettings.json.");
            }

            // Add services to the container.
            builder.Services.AddDbContext<StockroomDbContext>(options => options.UseSqlite(connectionString));

            // Cookie auth (or a bearer token with ?useCookies=false).
            builder.Services.AddAuthorization();
            builder.Services.AddIdentityApiEndpoints<IdentityUser>()
                .AddRoles<IdentityRole>()
                .AddEntityFrameworkStores<StockroomDbContext>();

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddControllers();

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            // Creates the SQLite file on first run and applies any pending migrations.
            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<StockroomDbContext>();
                db.Database.Migrate();
            }

            // Configure the HTTP request pipeline.
            app.UseAuthentication();
            app.UseAuthorization();

            // Microsoft's endpoints: register, login, refresh, info, etc.
            // There is no logout in the set, made this in AccountController.
            app.MapGroup("/api/auth").MapIdentityApi<IdentityUser>();
            app.MapControllers();

            app.Run();
        }
    }
}
