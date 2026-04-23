namespace InstagramClone.Data.Configurations;

public class PostReportConfiguration : IEntityTypeConfiguration<PostReport>
{
    public void Configure(EntityTypeBuilder<PostReport> builder)
    {
        builder.HasKey(f => f.Id);

        builder.Property(f => f.ReporterId)
            .IsRequired();

        builder.Property(f => f.PostId)
            .IsRequired();

        builder.HasIndex(f => new { f.ReporterId, f.PostId })
            .IsUnique();

        builder.HasOne(f => f.Reporter)
            .WithMany(u => u.PostReports)
            .HasForeignKey(f => f.ReporterId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(f => f.Post)
            .WithMany(u => u.PostReports)
            .HasForeignKey(f => f.PostId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(f => f.PostId);
        builder.HasIndex(f => f.ReporterId);
    }
}
