namespace InstagramClone.Data.Configurations;

public class FollowConfiguration : IEntityTypeConfiguration<Follow>
{
    public void Configure(EntityTypeBuilder<Follow> builder)
    {
        builder.HasKey(f => f.Id);

        builder.Property(f => f.FollowerId)
            .IsRequired();

        builder.Property(f => f.FollowingId)
            .IsRequired();

        builder.HasIndex(f => new { f.FollowerId, f.FollowingId })
            .IsUnique();

        builder.HasOne(f => f.Follower)
            .WithMany(u => u.Following)
            .HasForeignKey(f => f.FollowerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(f => f.Following)
            .WithMany(u => u.Followers)
            .HasForeignKey(f => f.FollowingId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(f => f.FollowerId);
        builder.HasIndex(f => f.FollowingId);

        builder.HasData(
            new Follow { Id = 1, FollowerId = "user-1", FollowingId = "user-2", CreatedAt = new DateTime(2024, 1, 5, 10, 0, 0, DateTimeKind.Utc) },
            new Follow { Id = 2, FollowerId = "user-1", FollowingId = "user-3", CreatedAt = new DateTime(2024, 1, 5, 10, 0, 0, DateTimeKind.Utc) },
            new Follow { Id = 3, FollowerId = "user-2", FollowingId = "user-1", CreatedAt = new DateTime(2024, 1, 5, 11, 0, 0, DateTimeKind.Utc) },
            new Follow { Id = 4, FollowerId = "user-2", FollowingId = "user-3", CreatedAt = new DateTime(2024, 1, 5, 11, 0, 0, DateTimeKind.Utc) },
            new Follow { Id = 5, FollowerId = "user-3", FollowingId = "user-1", CreatedAt = new DateTime(2024, 1, 5, 12, 0, 0, DateTimeKind.Utc) },
            new Follow { Id = 6, FollowerId = "user-3", FollowingId = "user-2", CreatedAt = new DateTime(2024, 1, 5, 12, 0, 0, DateTimeKind.Utc) }
        );
    }
}
