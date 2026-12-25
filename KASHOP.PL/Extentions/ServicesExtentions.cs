using KASHOP.BLL.Common;
using KASHOP.BLL.Services;
using KASHOP.BLL.Services.Classes;
using KASHOP.BLL.Services.Interfaces;
using KASHOP.DAL.Repository;
using KASHOP.PL.Utils;

namespace KASHOP.PL.Extentions
{
    public static class ServicesExtentions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection Services, IConfiguration Configuration)
        {
            // Add services to the container.
            Services.AddExceptionHandler<GlobalExeptionHandler>();
            //
            Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            Services.AddOpenApi();
            //Database Extention Method to add database services and connection string
            Services.AddDatabaseServices(Configuration);
            //Localization Extention Method to add localization services and configuration
            Services.AddLocalizationServices();
            //Identitiy Extention Method to add identity services and configuration
            Services.AddIdentityServices();

            // Data Protection
            Services.AddDataProtection();
            //JWT Extention Method to add jwt auth services and configuration
            Services.AddJwtAuthenticationServices(Configuration);
            //builder.Services.AddScoped<TokenService>();

            // Business Services
            Services.AddBusinessServices(Configuration);

            Services.AddProblemDetails();
            return Services;
        }
    }
}
