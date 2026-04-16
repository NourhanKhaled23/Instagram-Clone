namespace InstagramClone.Data.Configurations;

public class ProfileVisitConfiguration : IEntityTypeConfiguration<ProfileVisit>
{
    public void Configure(EntityTypeBuilder<ProfileVisit> builder)
    {
        builder.HasKey(f => f.Id);

        builder.Property(f => f.ProfileId)
            .IsRequired();

        builder.Property(f => f.VisitorId)
            .IsRequired();

        builder.HasIndex(f => new { f.ProfileId, f.VisitorId })
            .IsUnique();

        builder.HasOne(f => f.UserVisitor)
            .WithMany(u => u.VisitsMade)
            .HasForeignKey(f => f.VisitorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(f => f.UserProfile)
            .WithMany(u => u.VisitsReceived)
            .HasForeignKey(f => f.ProfileId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(f => f.ProfileId);
        builder.HasIndex(f => f.VisitorId);
    }
}
