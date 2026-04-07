namespace InstagramClone.Data.Configurations;

public class LikeConfiguration : IEntityTypeConfiguration<Like>
{
    public void Configure(EntityTypeBuilder<Like> builder)
    {
        builder.HasKey(l => l.Id);

        builder.Property(l => l.UserId)
            .IsRequired();

        builder.Property(l => l.PostId)
            .IsRequired();

        builder.HasIndex(l => new { l.UserId, l.PostId })
            .IsUnique();

        builder.HasIndex(l => l.PostId);

        builder.HasData(
            new Like { Id = 1, UserId = "user-2", PostId = 1, CreatedAt = new DateTime(2024, 1, 10, 19, 0, 0, DateTimeKind.Utc) },
            new Like { Id = 2, UserId = "user-3", PostId = 1, CreatedAt = new DateTime(2024, 1, 10, 20, 0, 0, DateTimeKind.Utc) },
            new Like { Id = 3, UserId = "user-1", PostId = 2, CreatedAt = new DateTime(2024, 1, 11, 11, 0, 0, DateTimeKind.Utc) },
            new Like { Id = 4, UserId = "user-3", PostId = 2, CreatedAt = new DateTime(2024, 1, 11, 12, 0, 0, DateTimeKind.Utc) },
            new Like { Id = 5, UserId = "user-1", PostId = 3, CreatedAt = new DateTime(2024, 1, 12, 15, 0, 0, DateTimeKind.Utc) },
            new Like { Id = 6, UserId = "user-2", PostId = 3, CreatedAt = new DateTime(2024, 1, 12, 16, 0, 0, DateTimeKind.Utc) },
            new Like { Id = 7, UserId = "user-2", PostId = 4, CreatedAt = new DateTime(2024, 1, 13, 23, 0, 0, DateTimeKind.Utc) },
            new Like { Id = 8, UserId = "user-3", PostId = 4, CreatedAt = new DateTime(2024, 1, 13, 23, 30, 0, DateTimeKind.Utc) },
            new Like { Id = 9, UserId = "user-1", PostId = 5, CreatedAt = new DateTime(2024, 1, 14, 10, 0, 0, DateTimeKind.Utc) },
            new Like { Id = 10, UserId = "user-3", PostId = 5, CreatedAt = new DateTime(2024, 1, 14, 11, 0, 0, DateTimeKind.Utc) }
        );
    }
}
