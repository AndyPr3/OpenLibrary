using OpenLibrary.Application.Interfaces;
using OpenLibrary.Application.Services;
using OpenLibrary.Infrastructure.External;
using OpenLibrary.Infrastructure.Persistence.Repositories;
using OpenLibrary.Infrastructure.Security;

namespace OpenLibrary.Api.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddOpenLibrary(this IServiceCollection services, IConfiguration config)
        {
            // Application services
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IBookService, BookService>();
            services.AddScoped<IAuthorService, AuthorService>();

            // Repositories
            services.AddScoped<IAuthorRepository, AuthorRepository>();
            services.AddScoped<IBookRepository, BookRepository>();
            services.AddScoped<IUserRepository, UserRepository>();

            // External
            services.AddHttpClient<IOpenLibraryClient, OpenLibraryClient>();
            services.AddScoped<IIsbnValidator, IsbnSoapValidator>();

            // Security
            services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
            services.AddSingleton<IPasswordHasher, Pbkdf2PasswordHasher>();

            // Seeder
            services.AddScoped<IUserSeeder, UserSeeder>();

            return services;
        }
    }
}
