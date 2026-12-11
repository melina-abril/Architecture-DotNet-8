using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Shared.Auth;

/** Tabla users (la crea la capa database). */
public sealed class UserAccount
{
    public string Id { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public bool Active { get; set; }
}

public sealed class UserAccountConfiguration : IEntityTypeConfiguration<UserAccount>
{
    public void Configure(EntityTypeBuilder<UserAccount> builder)
    {
        builder.ToTable("users");
        builder.HasKey(user => user.Id);
        builder.Property(user => user.Id).HasColumnName("id");
        builder.Property(user => user.Email).HasColumnName("email");
        builder.Property(user => user.PasswordHash).HasColumnName("password_hash");
        builder.Property(user => user.Name).HasColumnName("name");
        builder.Property(user => user.Role).HasColumnName("role");
        builder.Property(user => user.Active).HasColumnName("active");
    }
}
