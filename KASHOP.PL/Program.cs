using KASHOP.BLL.Mapping;
using KASHOP.PL.Extentions;
using Microsoft.Extensions.Options;
using Serilog;
using System.Text.Json.Serialization;


namespace KASHOP.PL
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddApplicationServices(builder.Configuration);

            builder.Services.AddControllers().AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
            });
            //serilog configuration
            builder.Host.UseSerilog((context, configuration) =>
            {
                configuration.ReadFrom.Configuration(context.Configuration);
            });
            

            var app = builder.Build();
            app.UseSerilogRequestLogging();
            app.UseExceptionHandler();
            app.UseRequestLocalization(app.Services.GetRequiredService<IOptions<RequestLocalizationOptions>>().Value);

            app.UseStaticFiles();
            app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseAuthorization();

            MapsterConfig.MapsterConfigRegister();
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            await app.SeedDatabaseAsync();

            app.MapControllers();

            app.Run();
        }
    }
}
