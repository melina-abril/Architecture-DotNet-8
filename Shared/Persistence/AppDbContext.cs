using System.Text.Json;
using App.Shared.Auth;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace App.Shared.Persistence;

/**
 * FIJO. Cada módulo mapea sus tablas con un IEntityTypeConfiguration en su carpeta Infrastructure y las usa con
 * db.Set<T>(). Los enums se guardan como texto en MAYÚSCULAS_CON_GUION_BAJO. El esquema lo crean las migraciones
 * de la capa database: acá no hay EnsureCreated ni migraciones de EF.
 */
public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<UserAccount> Users => Set<UserAccount>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        var enums = typeof(AppDbContext).Assembly.GetTypes().Where(type => type.IsEnum);
        foreach (var type in enums)
        {
            configurationBuilder.Properties(type).HaveConversion(typeof(UpperSnakeEnumConverter<>).MakeGenericType(type)).HaveMaxLength(20);
        }
    }
}

public sealed class UpperSnakeEnumConverter<TEnum>() : ValueConverter<TEnum, string>(
    value => JsonNamingPolicy.SnakeCaseUpper.ConvertName(value.ToString()),
    text => Enum.Parse<TEnum>(text.Replace("_", string.Empty), true))
    where TEnum : struct, Enum;
