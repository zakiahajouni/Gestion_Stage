using GestionStages.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace GestionStages.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scopeConfig = services.CreateScope();
        var configuration = scopeConfig.ServiceProvider.GetRequiredService<IConfiguration>();
        var hosting = scopeConfig.ServiceProvider.GetRequiredService<IWebHostEnvironment>();

        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

        if (hosting.IsDevelopment() && configuration.GetValue<bool>("Database:RecreateFromScratch"))
            await DropDatabaseIfExistsAsync(connectionString);

        await EnsureDatabaseExistsAsync(connectionString);

        if (hosting.IsDevelopment() && !configuration.GetValue<bool>("Database:RecreateFromScratch"))
        {
            using var scopeCheck = services.CreateScope();
            var ctx = scopeCheck.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            if (await ShouldRecreateDatabaseForStaleInitialCreateAsync(ctx))
            {
                await DropDatabaseIfExistsAsync(connectionString);
                await EnsureDatabaseExistsAsync(connectionString);
            }
        }

        using var scope = services.CreateScope();
        var provider = scope.ServiceProvider;
        var context = provider.GetRequiredService<ApplicationDbContext>();
        var roleManager = provider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = provider.GetRequiredService<UserManager<ApplicationUser>>();

        await context.Database.MigrateAsync();

        foreach (var role in new[] { Roles.Administrateur, Roles.Candidat, Roles.Entreprise })
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        const string adminEmail = "admin@gestionstages.local";
        if (await userManager.FindByEmailAsync(adminEmail) == null)
        {
            var admin = new AdminUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true,
                Nom = "Admin",
                Prenom = "Système",
                DateInscription = DateTime.UtcNow
            };
            var result = await userManager.CreateAsync(admin, "Admin123!");
            if (result.Succeeded)
                await userManager.AddToRoleAsync(admin, Roles.Administrateur);
        }
    }


    private static async Task<bool> ShouldRecreateDatabaseForStaleInitialCreateAsync(ApplicationDbContext context)
    {
        var pending = (await context.Database.GetPendingMigrationsAsync()).ToList();
        if (pending.Count == 0)
            return false;

        var first = pending[0];
        if (!first.EndsWith("_InitialCreate", StringComparison.Ordinal))
            return false;

        await context.Database.OpenConnectionAsync();
        try
        {
            await using var cmd = context.Database.GetDbConnection().CreateCommand();
            cmd.CommandText = "SELECT CASE WHEN OBJECT_ID(N'AspNetRoles', N'U') IS NOT NULL THEN 1 ELSE 0 END";
            var hasIdentityTables = Convert.ToInt32(await cmd.ExecuteScalarAsync()) == 1;
            return hasIdentityTables;
        }
        finally
        {
            await context.Database.CloseConnectionAsync();
        }
    }

    private static async Task DropDatabaseIfExistsAsync(string connectionString)
    {
        var builder = new SqlConnectionStringBuilder(connectionString);
        var databaseName = builder.InitialCatalog;
        if (string.IsNullOrWhiteSpace(databaseName))
            return;

        builder.InitialCatalog = "master";

        await using var connection = new SqlConnection(builder.ConnectionString);
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        var literal = databaseName.Replace("'", "''");
        var bracketed = databaseName.Replace("]", "]]");
        command.CommandText = $@"
IF EXISTS (SELECT 1 FROM sys.databases WHERE name = N'{literal}')
BEGIN
    ALTER DATABASE [{bracketed}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE [{bracketed}];
END";
        await command.ExecuteNonQueryAsync();
    }

    private static async Task EnsureDatabaseExistsAsync(string connectionString)
    {
        var builder = new SqlConnectionStringBuilder(connectionString);
        var databaseName = builder.InitialCatalog;
        if (string.IsNullOrWhiteSpace(databaseName))
            return;

        builder.InitialCatalog = "master";

        await using var connection = new SqlConnection(builder.ConnectionString);
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        var literal = databaseName.Replace("'", "''");
        var bracketed = databaseName.Replace("]", "]]");
        command.CommandText = $@"
IF NOT EXISTS (SELECT 1 FROM sys.databases WHERE name = N'{literal}')
    EXEC(N'CREATE DATABASE [{bracketed}]');";
        await command.ExecuteNonQueryAsync();
    }
}
