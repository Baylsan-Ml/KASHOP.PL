using KASHOP.BLL.Common;
using KASHOP.PL.Autherization;

namespace KASHOP.PL.Extentions
{
    public static class PolicesExtention
    {
        public static IServiceCollection AddAuthorizationPolicies(this IServiceCollection Services)
        {
            Services.AddAuthorization(options =>
            {
                options.AddPolicy(AppPolicies.AdminOnly, 
                    policy => policy.RequireRole(AppRoles.SuperAdmin, AppRoles.Admin));

                options.AddPolicy(AppPolicies.SuperAdminOnly, 
                    policy => policy.RequireRole(AppRoles.SuperAdmin));
            });
            return Services;
        }
    }
}
