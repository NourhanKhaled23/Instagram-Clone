namespace InstagramClone.Data.Configurations;

public class PostConfiguration : IEntityTypeConfiguration<Post>
{
    public void Configure(EntityTypeBuilder<Post> builder)
    {
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Caption)
            .HasMaxLength(2200);

        builder.Property(p => p.MediaUrl)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(p => p.MediaType)
            .IsRequired();

        builder.Property(p => p.UserId)
            .IsRequired();

        builder.HasMany(p => p.Comments)
            .WithOne(c => c.Post)
            .HasForeignKey(c => c.PostId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(p => p.Likes)
            .WithOne(l => l.Post)
            .HasForeignKey(l => l.PostId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(p => p.UserId);
        builder.HasIndex(p => p.CreatedAt);

        builder.HasData(
            new Post
            {
                Id = 1,
                Caption = "Beautiful sunset at the beach 🌅 #nature #photography",
                MediaUrl = "https://images.unsplash.com/photo-1507525428034-b723cf961d3e?w=1080",
                MediaType = MediaType.Image,
                UserId = "user-1",
                CreatedAt = new DateTime(2024, 1, 10, 18, 30, 0, DateTimeKind.Utc)
            },
            new Post
            {
                Id = 2,
                Caption = "Exploring the mountains! 🏔️ #adventure #travel",
                MediaUrl = "https://images.unsplash.com/photo-1519681393784-d120267933ba?w=1080",
                MediaType = MediaType.Image,
                UserId = "user-2",
                CreatedAt = new DateTime(2024, 1, 11, 10, 0, 0, DateTimeKind.Utc)
            },
            new Post
            {
                Id = 3,
                Caption = "New artwork finished! What do you think? 🎨 #art #design",
                MediaUrl = "https://images.unsplash.com/photo-1549887534-1541e9326642?w=1080",
                MediaType = MediaType.Image,
                UserId = "user-3",
                CreatedAt = new DateTime(2024, 1, 12, 14, 0, 0, DateTimeKind.Utc)
            },
            new Post
            {
                Id = 4,
                Caption = "City lights at night ✨ #urban #nightphotography",
                MediaUrl = "https://images.unsplash.com/photo-1514565131-fce0801e5785?w=1080",
                MediaType = MediaType.Image,
                UserId = "user-1",
                CreatedAt = new DateTime(2024, 1, 13, 22, 0, 0, DateTimeKind.Utc)
            },
            new Post
            {
                Id = 5,
                Caption = "Road trip vibes 🚗 #travel #adventure",
                MediaUrl = "https://images.unsplash.com/photo-1469854523086-cc02fe5d8800?w=1080",
                MediaType = MediaType.Image,
                UserId = "user-2",
                CreatedAt = new DateTime(2024, 1, 14, 9, 0, 0, DateTimeKind.Utc)
            }
        );
    }
}
