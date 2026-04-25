using InstagramClone.Utilities;
namespace InstagramClone.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Post> Posts { get; set; }
    public DbSet<Comment> Comments { get; set; }
    public DbSet<Like> Likes { get; set; }
    public DbSet<Follow> Follows { get; set; }
    public DbSet<FollowRequest> FollowRequests { get; set; }
    public DbSet<Notification> Notifications { get; set; }
    public DbSet<Block> Blocks { get; set; }
    public DbSet<ProfileVisit> ProfileVisits { get; set; }
    public DbSet<PostReport> PostReports { get; set; }
    public DbSet<Story> Stories { get; set; }
    public DbSet<StoryView> StoryViews { get; set; }
    public DbSet<StoryReaction> StoryReactions { get; set; }

    // Chat Feature (SignalR)
    public DbSet<Conversation> Conversations { get; set; }
    public DbSet<Message> Messages { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Notification>()
            .HasOne(n => n.User)
            .WithMany()
            .HasForeignKey(n => n.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Notification>()
            .HasOne(n => n.Actor)
            .WithMany()
            .HasForeignKey(n => n.ActorId)
            .OnDelete(DeleteBehavior.Restrict);

        // Story Relationships
        modelBuilder.Entity<Story>()
            .HasOne(s => s.User)
            .WithMany()
            .HasForeignKey(s => s.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<StoryView>()
            .HasOne(v => v.Story)
            .WithMany(s => s.Views)
            .HasForeignKey(v => v.StoryId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<StoryView>()
            .HasOne(v => v.Viewer)
            .WithMany()
            .HasForeignKey(v => v.ViewerId)
            .OnDelete(DeleteBehavior.Restrict); // Prevent multiple cascade paths

        modelBuilder.Entity<StoryReaction>()
            .HasOne(r => r.Story)
            .WithMany(s => s.Reactions)
            .HasForeignKey(r => r.StoryId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<StoryReaction>()
            .HasOne(r => r.User)
            .WithMany()
            .HasForeignKey(r => r.UserId)
            .OnDelete(DeleteBehavior.Restrict); // Prevent cycle with User -> Story -> Reaction

        // Constraints and Indexes
        modelBuilder.Entity<StoryView>()
            .HasIndex(v => new { v.StoryId, v.ViewerId })
            .IsUnique();

        modelBuilder.Entity<StoryReaction>()
            .HasIndex(r => new { r.StoryId, r.UserId })
            .IsUnique();

        var allowedEmojisSql = string.Join(", ", StoryConstants.AllowedEmojis.Select(e => $"N'{e}'"));
        modelBuilder.Entity<StoryReaction>()
            .ToTable(tb => tb.HasCheckConstraint("CK_StoryReactions_Emoji", $"Emoji IN ({allowedEmojisSql})"));

        modelBuilder.Entity<Story>()
            .ToTable(tb => tb.HasCheckConstraint("CK_Stories_StoryType", "StoryType IN ('image', 'text')"));

        modelBuilder.Entity<Story>()
            .HasIndex(s => new { s.UserId, s.ExpiresAt });

        modelBuilder.Entity<Story>()
            .HasIndex(s => s.ExpiresAt);

        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}
