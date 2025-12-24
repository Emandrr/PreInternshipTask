using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PSQLListener.BusinessLogic.BackgroundServices;
using PSQLListener.BusinessLogic.BackgroundServices.PSQLListener.BusinessLogic.BackgroundServices;
using PSQLListener.BusinessLogic.Services.Implementations;
using PSQLListener.BusinessLogic.Services.Interfaces;
using PSQLListener.BusinessLogic.Utils.Implementations;
using PSQLListener.BusinessLogic.Utils.Interfaces;
using PSQLListener.DataAccess;
using PSQLListener.DataAccess.Models;
using PSQLListener.DataAccess.Repositories.Implementations;
using PSQLListener.DataAccess.Repositories.Interfaces;
using System.Text;

namespace PSQLListener
{
    public static class ServiceCollectionExtension
    {
        public static IServiceCollection AddServices(this IServiceCollection services)
        {
            services.AddSingleton<IKafkaProducer,KafkaProducer>();
            services.AddScoped<IUserService, UserService>();
            services.AddHostedService<UserListenerService>();
            services.AddHostedService<UserConsumerService>();
            return services;
        }
        
        public static IServiceCollection AddRepositories(this IServiceCollection services)
        {
            services.AddScoped<IUserRepository, UserRepository>();
            return services;
        }

        public static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<AppDbContext>(options =>
                options.UseNpgsql(configuration.GetConnectionString("Default"))
            );

            return services;
        }
    }
}
