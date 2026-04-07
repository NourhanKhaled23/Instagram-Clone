namespace InstagramClone.Data.Configurations;

public class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
{
    public void Configure(EntityTypeBuilder<ApplicationUser> builder)
    {
        builder.Property(u => u.FullName)
            .HasMaxLength(100);

        builder.Property(u => u.Bio)
            .HasMaxLength(500);

        builder.Property(u => u.ProfilePictureUrl)
            .HasMaxLength(500);

        builder.HasMany(u => u.Posts)
            .WithOne(p => p.User)
            .HasForeignKey(p => p.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(u => u.Comments)
            .WithOne(c => c.User)
            .HasForeignKey(c => c.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(u => u.Likes)
            .WithOne(l => l.User)
            .HasForeignKey(l => l.UserId)
            .OnDelete(DeleteBehavior.Restrict);


        builder.HasData(
            new ApplicationUser
            {
                Id = "user-1",
                UserName = "john_doe",
                NormalizedUserName = "JOHN_DOE",
                Email = "john@example.com",
                NormalizedEmail = "JOHN@EXAMPLE.COM",
                FullName = "John Doe",
                Bio = "Photography enthusiast 📷",
                ProfilePictureUrl = "https://images.unsplash.com/photo-1507003211169-0a1dd7228f2d?w=150",
                CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                SecurityStamp = "STATIC-SECURITY-STAMP-1",
                ConcurrencyStamp = "STATIC-CONCURRENCY-STAMP-1"
            },
            new ApplicationUser
            {
                Id = "user-2",
                UserName = "jane_smith",
                NormalizedUserName = "JANE_SMITH",
                Email = "jane@example.com",
                NormalizedEmail = "JANE@EXAMPLE.COM",
                FullName = "Jane Smith",
                Bio = "Travel & Adventure 🌍✈️",
                ProfilePictureUrl = "https://images.unsplash.com/photo-1494790108377-be9c29b29330?w=150",
                CreatedAt = new DateTime(2024, 1, 2, 0, 0, 0, DateTimeKind.Utc),
                SecurityStamp = "STATIC-SECURITY-STAMP-2",
                ConcurrencyStamp = "STATIC-CONCURRENCY-STAMP-2"
            },
            new ApplicationUser
            {
                Id = "user-3",
                UserName = "alex_creative",
                NormalizedUserName = "ALEX_CREATIVE",
                Email = "alex@example.com",
                NormalizedEmail = "ALEX@EXAMPLE.COM",
                FullName = "Alex Creative",
                Bio = "Digital Artist | Designer 🎨",
                ProfilePictureUrl = "https://images.unsplash.com/photo-1472099645785-5658abf4ff4e?w=150",
                CreatedAt = new DateTime(2024, 1, 3, 0, 0, 0, DateTimeKind.Utc),
                SecurityStamp = "STATIC-SECURITY-STAMP-3",
                ConcurrencyStamp = "STATIC-CONCURRENCY-STAMP-3"
            }
        );
    }
}
