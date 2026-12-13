using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PersonalOS.Planner.Domain.Tasks;

namespace PersonalOS.Planner.Infrastructure.Persistence.Configurations;

internal sealed class PlannerTaskConfiguration : IEntityTypeConfiguration<PlannerTask>
{
    public void Configure(EntityTypeBuilder<PlannerTask> builder)
    {
        builder.ToTable("tasks");

        builder.HasKey(task => task.Id);

        builder.Property(task => task.Id).ValueGeneratedNever();

        builder.Property(task => task.Title).HasMaxLength(PlannerTask.MaxTitleLength).IsRequired();

        builder.Property(task => task.Description).HasMaxLength(PlannerTask.MaxDescriptionLength);

        builder.Property(task => task.Status).HasConversion<string>().HasMaxLength(20).IsRequired();

        builder
            .Property(task => task.Priority)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(task => task.DueDate).HasColumnType("date");

        builder.Property(task => task.CreatedAt).IsRequired();

        builder.Property(task => task.UpdatedAt);

        builder.Property(task => task.CompletedAt);

        builder.HasIndex(task => task.DueDate);

        builder.HasIndex(task => task.Status);
    }
}
