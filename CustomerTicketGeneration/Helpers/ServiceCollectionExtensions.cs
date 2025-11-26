// Helpers/ServiceCollectionExtensions.cs
using CustomerTicketGeneration.Helpers;
using CustomerTicketGeneration.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Text;


namespace CustomerTicketGeneration.Helpers
{
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// Registers JwtSettings, authentication (JWT) and the TokenService.
        /// Call this from Program.cs to keep registrations tidy.
        /// </summary>
        public static IServiceCollection AddJwtAndTokenService(this IServiceCollection services, IConfiguration configuration)
        {
            // Bind JwtSettings and make available via IOptions<JwtSettings> if needed
            services.Configure<JwtSettings>(configuration.GetSection("Jwt"));

            var jwtSection = configuration.GetSection("Jwt");
            var key = Encoding.UTF8.GetBytes(jwtSection["Key"] ?? string.Empty);

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.RequireHttpsMetadata = false;
                options.SaveToken = true;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtSection["Issuer"],
                    ValidAudience = jwtSection["Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ClockSkew = TimeSpan.Zero
                };
            });

            // Register token service
            services.AddScoped<ITokenService, TokenService>();

            return services;
        }
    }
}
