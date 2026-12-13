using Ecommerce.System.API.DBSeeding;
using Microsoft.AspNetCore.Authentication.Cookies;
using Scalar.AspNetCore;

namespace Ecommerce.System.API
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();



            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                             ?? throw new InvalidOperationException("Connection string"
                                           + "'DefaultConnection' not found.");

            builder.Services.AddDbContext<ApplicationDBContext>(options =>
                options.UseSqlServer(connectionString));


            builder.Services.RegisterConfig();




            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(option =>
            {
                option.User.RequireUniqueEmail = true;
                option.Lockout.MaxFailedAccessAttempts = 4;
                option.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
                option.SignIn.RequireConfirmedEmail = true;
            })
               .AddEntityFrameworkStores<ApplicationDBContext>()
           .AddDefaultTokenProviders();



            builder.Services.ConfigureApplicationCookie(options =>
            {

                // Redirect paths
                options.LoginPath = "/Identity/Account/Login";     // Where to redir

                options.AccessDeniedPath = "/Identity/Account/AccessDenied"; // Where to redir

                options.ReturnUrlParameter = CookieAuthenticationDefaults.ReturnUrlParameter;
            });


            var app = builder.Build();

            app.UseStaticFiles();

            using (var scope = app.Services.CreateScope())
            {
                var dbInitializer = scope.ServiceProvider.GetRequiredService<IDbInitializer>();
                await dbInitializer.InitializeAsync();
            }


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
