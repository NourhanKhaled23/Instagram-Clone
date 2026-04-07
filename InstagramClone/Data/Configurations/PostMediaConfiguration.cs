namespace InstagramClone.Data.Configurations;

public class PostMediaConfiguration : IEntityTypeConfiguration<PostMedia>
{
    public void Configure(EntityTypeBuilder<PostMedia> builder)
    {
        builder.HasKey(m => m.Id);

        builder.Property(m => m.Url)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(m => m.Type)
            .IsRequired();

        builder.Property(m => m.PostId)
            .IsRequired();

        builder.HasIndex(m => m.PostId);
        builder.HasIndex(m => new { m.PostId, m.Order });


        builder.HasData(
            new PostMedia
            {
                Id = 1,
                Url = "https://images.unsplash.com/photo-1507525428034-b723cf961d3e?w=1080",
                Type = MediaType.Image,
                Order = 0,
                PostId = 1,
                CreatedAt = new DateTime(2024, 1, 10, 18, 30, 0, DateTimeKind.Utc)
            },
            new PostMedia
            {
                Id = 2,
                Url = "https://images.unsplash.com/photo-1464822759023-fed622ff2c3b?w=1080",
                Type = MediaType.Image,
                Order = 0,
                PostId = 2,
                CreatedAt = new DateTime(2024, 1, 11, 10, 0, 0, DateTimeKind.Utc)
            },
            new PostMedia
            {
                Id = 3,
                Url = "https://images.unsplash.com/photo-1519681393784-d120267933ba?w=1080",
                Type = MediaType.Image,
                Order = 1,
                PostId = 2,
                CreatedAt = new DateTime(2024, 1, 11, 10, 0, 0, DateTimeKind.Utc)
            },
            new PostMedia
            {
                Id = 4,
                Url = "https://images.unsplash.com/photo-1454496522488-7a8e488e8606?w=1080",
                Type = MediaType.Image,
                Order = 2,
                PostId = 2,
                CreatedAt = new DateTime(2024, 1, 11, 10, 0, 0, DateTimeKind.Utc)
            },
            new PostMedia
            {
                Id = 5,
                Url = "https://images.unsplash.com/photo-1549887534-1541e9326642?w=1080",
                Type = MediaType.Image,
                Order = 0,
                PostId = 3,
                CreatedAt = new DateTime(2024, 1, 12, 14, 0, 0, DateTimeKind.Utc)
            },
            new PostMedia
            {
                Id = 6,
                Url = "https://images.unsplash.com/photo-1561214115-f2f134cc4912?w=1080",
                Type = MediaType.Image,
                Order = 1,
                PostId = 3,
                CreatedAt = new DateTime(2024, 1, 12, 14, 0, 0, DateTimeKind.Utc)
            },
            new PostMedia
            {
                Id = 7,
                Url = "https://images.unsplash.com/photo-1514565131-fce0801e5785?w=1080",
                Type = MediaType.Image,
                Order = 0,
                PostId = 4,
                CreatedAt = new DateTime(2024, 1, 13, 22, 0, 0, DateTimeKind.Utc)
            },
            new PostMedia
            {
                Id = 8,
                Url = "https://images.unsplash.com/photo-1476514525535-07fb3b4ae5f1?w=1080",
                Type = MediaType.Image,
                Order = 1,
                PostId = 4,
                CreatedAt = new DateTime(2024, 1, 13, 22, 0, 0, DateTimeKind.Utc)
            },
            new PostMedia
            {
                Id = 9,
                Url = "https://images.unsplash.com/photo-1469854523086-cc02fe5d8800?w=1080",
                Type = MediaType.Image,
                Order = 0,
                PostId = 5,
                CreatedAt = new DateTime(2024, 1, 14, 9, 0, 0, DateTimeKind.Utc)
            },
            new PostMedia
            {
                Id = 10,
                Url = "https://images.unsplash.com/photo-1476514525535-07fb3b4ae5f1?w=1080",
                Type = MediaType.Image,
                Order = 1,
                PostId = 5,
                CreatedAt = new DateTime(2024, 1, 14, 9, 0, 0, DateTimeKind.Utc)
            }
        );
    }
}
