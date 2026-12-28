using FeedbackHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FeedbackHub.Infrastructure.EFConfigurations
{
    public class UserSessionConfiguration : IEntityTypeConfiguration<UserSession>
    {
        public void Configure(EntityTypeBuilder<UserSession> builder)
        {
            builder.HasKey(a => a.Id);

            // A SHA-256 hash in base 64. Compared exactly, because upper and lower case differ in it.
            builder.Property(a => a.TokenHash)
                .IsRequired()
                .HasMaxLength(44)
                .UseCollation("Latin1_General_BIN2");

            builder.HasIndex(a => a.TokenHash).IsUnique();

            builder.HasOne(a => a.User)
                .WithMany()
                .HasForeignKey(a => a.AppUserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
