namespace InstagramClone.Data.Configurations;

public class CommentConfiguration : IEntityTypeConfiguration<Comment>
{
    public void Configure(EntityTypeBuilder<Comment> builder)
    {
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Content)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(c => c.UserId)
            .IsRequired();

        builder.Property(c => c.PostId)
            .IsRequired();

        builder.HasIndex(c => c.PostId);
        builder.HasIndex(c => c.UserId);


        builder.HasData(
            new Comment
            {
                Id = 1,
                Content = "Stunning photo! 😍",
                UserId = "user-2",
                PostId = 1,
                CreatedAt = new DateTime(2024, 1, 10, 19, 0, 0, DateTimeKind.Utc)
            },
            new Comment
            {
                Id = 2,
                Content = "Where is this place?",
                UserId = "user-3",
                PostId = 1,
                CreatedAt = new DateTime(2024, 1, 10, 20, 30, 0, DateTimeKind.Utc)
            },
            new Comment
            {
                Id = 3,
                Content = "Amazing views! 🏔️",
                UserId = "user-1",
                PostId = 2,
                CreatedAt = new DateTime(2024, 1, 11, 12, 0, 0, DateTimeKind.Utc)
            },
            new Comment
            {
                Id = 4,
                Content = "Love your art style!",
                UserId = "user-1",
                PostId = 3,
                CreatedAt = new DateTime(2024, 1, 12, 15, 0, 0, DateTimeKind.Utc)
            },
            new Comment
            {
                Id = 5,
                Content = "This is incredible! 🎨",
                UserId = "user-2",
                PostId = 3,
                CreatedAt = new DateTime(2024, 1, 12, 16, 0, 0, DateTimeKind.Utc)
            },
            new Comment
            {
                Id = 6,
                Content = "Night photography at its best!",
                UserId = "user-3",
                PostId = 4,
                CreatedAt = new DateTime(2024, 1, 13, 23, 0, 0, DateTimeKind.Utc)
            },
            new Comment
            {
                Id = 7,
                Content = "Take me with you next time! 🚗",
                UserId = "user-1",
                PostId = 5,
                CreatedAt = new DateTime(2024, 1, 14, 10, 0, 0, DateTimeKind.Utc)
            }
        );
    }
}
