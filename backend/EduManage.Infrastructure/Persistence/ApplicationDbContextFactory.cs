using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace EduManage.Infrastructure.Persistence;

public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var configurationDirectory = FindApiConfigurationDirectory();
        var configuration = new ConfigurationBuilder()
            .SetBasePath(configurationDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile("appsettings.Development.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Connection string 'DefaultConnection' was not configured.");

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        return new ApplicationDbContext(options);
    }

    private static string FindApiConfigurationDirectory()
    {
        for (var directory = new DirectoryInfo(Directory.GetCurrentDirectory());
             directory is not null;
             directory = directory.Parent)
        {
            var directCandidate = Path.Combine(directory.FullName, "EduManage.API");
            if (File.Exists(Path.Combine(directCandidate, "appsettings.json")))
            {
                return directCandidate;
            }

            var siblingCandidate = Path.Combine(directory.FullName, "..", "EduManage.API");
            if (File.Exists(Path.Combine(siblingCandidate, "appsettings.json")))
            {
                return Path.GetFullPath(siblingCandidate);
            }
        }

        throw new DirectoryNotFoundException(
            "Could not find EduManage.API/appsettings.json. Run EF Core commands from the backend directory or a child directory.");
    }
}
