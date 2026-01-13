using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebAppCleanArch.Domain.Entities;

namespace WebAppCleanArch.Infrastructure.Configurations;

public class CourseConfiguration : IEntityTypeConfiguration<Course>
{
    public void Configure(EntityTypeBuilder<Course> builder)
    {
        // builder.ToTable("Courses");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Title).IsRequired().HasMaxLength(100);
        builder.Property(c => c.StudentId).IsRequired();
        builder.HasOne(c => c.Student).WithMany(s => s.Courses).HasForeignKey(c => c.StudentId).OnDelete(DeleteBehavior.Cascade);
    }
}