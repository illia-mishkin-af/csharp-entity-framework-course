using System.Data.Entity.ModelConfiguration;
using EntityFrameworkProject.Course;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EntityFrameworkProject.EntityConfigurations;

public class CourseConfiguration : IEntityTypeConfiguration<Course.Course>
{
    public void Configure(EntityTypeBuilder<Course.Course> builder)
    {
        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(c => c.Description)
            .IsRequired()
            .HasMaxLength(2000);

        builder.HasOne(c => c.Author)
            .WithMany(c => c.Courses)
            .HasForeignKey(c => c.AuthorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(c => c.Tags)
            .WithMany(t => t.Courses)
            .UsingEntity<Dictionary<string, object>>(
                "CourseTags",
                j => j
                    .HasOne<Tag>()
                    .WithMany()
                    .HasForeignKey("TagId"),
                j => j
                    .HasOne<Course.Course>()
                    .WithMany()
                    .HasForeignKey("CourseId")
            );
    }
}