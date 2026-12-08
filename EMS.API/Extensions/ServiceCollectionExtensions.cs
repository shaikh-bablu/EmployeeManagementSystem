using EMS.API.Data;
using EMS.API.Interfaces.Repositories;
using EMS.API.Interfaces.Services;
using EMS.API.Repositories;
using EMS.API.Security;
using EMS.API.Services;
using Microsoft.EntityFrameworkCore;

namespace EMS.API.Extensions
{
    /// <summary>
    /// Groups DI registrations per concern so <c>Program.cs</c> stays declarative.
    /// </summary>
    public static class ServiceCollectionExtensions
    {
        // ---------------------------------------------------------------
        // Database
        // ---------------------------------------------------------------
        public static IServiceCollection AddDatabase(
            this IServiceCollection services,
            string connectionString)
        {
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(connectionString, sqlOptions =>
                {
                    sqlOptions.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName);
                    sqlOptions.EnableRetryOnFailure(
                        maxRetryCount: 5,
                        maxRetryDelay: TimeSpan.FromSeconds(10),
                        errorNumbersToAdd: null);
                }));

            return services;
        }

        // ---------------------------------------------------------------
        // Repositories
        // ---------------------------------------------------------------
        public static IServiceCollection AddRepositories(this IServiceCollection services)
        {
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IEmployeeRepository, EmployeeRepository>();
            services.AddScoped<IDepartmentRepository, DepartmentRepository>();
            services.AddScoped<IAttendanceRepository, AttendanceRepository>();
            services.AddScoped<IAuditLogRepository, AuditLogRepository>();

            return services;
        }

        // ---------------------------------------------------------------
        // Application services
        // ---------------------------------------------------------------
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<ITokenService, TokenService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IEmployeeService, EmployeeService>();
            services.AddScoped<IDepartmentService, DepartmentService>();
            services.AddScoped<IAttendanceService, AttendanceService>();
            services.AddScoped<IAuditService, AuditService>();

            return services;
        }

        // ---------------------------------------------------------------
        // Cross-cutting
        // ---------------------------------------------------------------
        public static IServiceCollection AddCrossCutting(this IServiceCollection services)
        {
            services.AddHttpContextAccessor();
            return services;
        }

        // ---------------------------------------------------------------
        // Infrastructure: JWT auth options binding (no bearer wiring here)
        // ---------------------------------------------------------------
        public static IServiceCollection AddJwtOptions(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var section = configuration.GetSection("JwtSettings");
            services.Configure<JwtSettings>(section);

            var settings = section.Get<JwtSettings>();
            if (settings is null || string.IsNullOrWhiteSpace(settings.Secret) || settings.Secret.Length < 32)
                throw new InvalidOperationException(
                    "JwtSettings.Secret must be configured and at least 32 characters long.");

            return services;
        }
    }
}