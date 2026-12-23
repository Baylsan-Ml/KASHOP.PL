//using Microsoft.AspNetCore.Authentication.JwtBearer;
//using Microsoft.IdentityModel.Tokens;
//using System.Text;

//namespace KASHOP.PL.Extentions
//{
//    public static class AuthenticationExtentions
//    {
//        public static IServiceCollection AddJwtAuthenticationServices(this IServiceCollection Services, IConfiguration Configuration)
//        {
//            Services.AddAuthentication(options =>
//            {
//                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
//                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
//            })
//  .AddJwtBearer(options =>
//  {
//      options.TokenValidationParameters = new TokenValidationParameters
//      {
//          ValidateIssuer = true,
//          ValidateAudience = true,
//          ValidateLifetime = true,
//          ValidateIssuerSigningKey = true,
//          ValidIssuer = Configuration["ApiSettings:issuer"],
//          ValidAudience = Configuration["ApiSettings:audience"],
//          IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Configuration["ApiSettings:SecretKey"]))
//      };
//  });

//            Services.AddAuthorization();

//            return Services;
//        }
//    }
//}



using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.IdentityModel.Tokens;
using System.Security.Cryptography;
using System.Text;

namespace KASHOP.PL.Extentions
{
    public static class AuthenticationExtentions
    {
        public static IServiceCollection AddJwtAuthenticationServices(
            this IServiceCollection Services,
            IConfiguration Configuration)
        {
            Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,

                    ValidIssuer = Configuration["ApiSettings:issuer"],
                    ValidAudience = Configuration["ApiSettings:audience"],

                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(Configuration["ApiSettings:SecretKey"]!)
                    )
                };

                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        var authHeader = context.Request.Headers.Authorization.ToString();

                        if (authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                        {
                            var protectedToken = authHeader["Bearer ".Length..].Trim();

                            var provider = context.HttpContext.RequestServices
                                .GetRequiredService<IDataProtectionProvider>();

                            var protector = provider.CreateProtector("KAShop.Security");

                            try
                            {
                                context.Token = protector.Unprotect(protectedToken);
                            }
                            catch (CryptographicException)
                            {
                                context.Fail("Invalid protected token");
                            }
                        }

                        return Task.CompletedTask;
                    }
                };
            });

            Services.AddAuthorization();

            return Services;
        }
    }
}
