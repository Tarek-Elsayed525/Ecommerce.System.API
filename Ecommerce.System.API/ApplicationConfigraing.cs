using Ecommerce.System.API.DBSeeding;
using Ecommerce.System.API.Reposetories;
using Ecommerce.System.API.Utitlites;

namespace Ecommerce.System.API
{
    public static class ApplicationConfigraing
    {


        public static void RegisterConfig(this IServiceCollection services)
        {
            services.AddScoped(typeof(IReposetory<>), typeof(Reposetory<>));

            services.AddScoped<IUnitOfWork, UnitOfWork>();

            services.AddTransient<IEmailSender, EmailSender>();
            services.AddScoped<IDbInitializer, DBInitializer>();
        }

    }
}
