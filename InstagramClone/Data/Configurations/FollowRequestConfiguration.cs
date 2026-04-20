namespace InstagramClone.Data.Configurations;

public class FollowRequestConfiguration : IEntityTypeConfiguration<FollowRequest>
{
    public void Configure(EntityTypeBuilder<FollowRequest> builder)
    {
        builder.HasKey(f => f.Id);

        builder.Property(f => f.SenderId)
            .IsRequired();

        builder.Property(f => f.ReceiverId)
            .IsRequired();

        builder.Property(f => f.CreatedAt)
            .IsRequired();

        // Unique constraint to prevent duplicate follow requests between same users
        // Only one FollowRequest can exist per (SenderId, ReceiverId) pair regardless of status
        builder.HasIndex(f => new { f.SenderId, f.ReceiverId })
            .IsUnique();

        // Foreign key relationships
        builder.HasOne(f => f.Sender)
            .WithMany(u => u.SentFollowRequests)
            .HasForeignKey(f => f.SenderId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(f => f.Receiver)
            .WithMany(u => u.ReceivedFollowRequests)
            .HasForeignKey(f => f.ReceiverId)
            .OnDelete(DeleteBehavior.Restrict);

        // Indexes for query performance
        builder.HasIndex(f => f.SenderId);
        builder.HasIndex(f => f.ReceiverId);
    }
}
