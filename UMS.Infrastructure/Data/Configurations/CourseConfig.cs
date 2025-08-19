using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UMS.Domain.Entities;

namespace UMS.Infrastructure.Data.Configurations
{
    public class CourseConfig : IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course> builder)
        {
            builder.Property(c => c.Title).IsRequired().HasMaxLength(200);
            builder.Property(c => c.Units).IsRequired();
            builder.HasOne(c => c.Professor)
                   .WithMany(p => p.Courses)
                   .HasForeignKey(c => c.ProfessorId);
        }
    }
}
