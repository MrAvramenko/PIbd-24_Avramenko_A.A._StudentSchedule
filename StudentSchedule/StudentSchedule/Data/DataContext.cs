using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using StudentSchedule.Entities;

namespace StudentSchedule.Data;

public class DataContext : DbContext
{
    public DbSet<Classroom> Classrooms { get; set; } = null!;
    public DbSet<StudentGroup> StudentGroups { get; set; } = null!;
    public DbSet<Teacher> Teachers { get; set; } = null!;
    public DbSet<CurriculumEntry> CurriculumEntries { get; set; } = null!;
    public DbSet<TeachingAssignment> TeachingAssignments { get; set; } = null!;
    public DbSet<TeachingAssignmentItem> TeachingAssignmentItems { get; set; } = null!;
    public DbSet<ScheduledLesson> ScheduledLessons { get; set; } = null!;

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (optionsBuilder.IsConfigured)
        {
            return;
        }

        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile("appsettings.Local.json", optional: true)
            .Build();

        optionsBuilder.UseNpgsql(configuration.GetConnectionString("Default"));
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Classroom>().ToTable("classrooms");
        modelBuilder.Entity<StudentGroup>().ToTable("student_groups");
        modelBuilder.Entity<Teacher>().ToTable("teachers");
        modelBuilder.Entity<CurriculumEntry>().ToTable("curriculum_entries");
        modelBuilder.Entity<TeachingAssignment>().ToTable("teaching_assignments");
        modelBuilder.Entity<TeachingAssignmentItem>().ToTable("teaching_assignment_items");
        modelBuilder.Entity<ScheduledLesson>().ToTable("scheduled_lessons");

        // One-to-Many
        modelBuilder.Entity<TeachingAssignment>().HasOne(x => x.Teacher).WithMany().HasForeignKey(x => x.TeacherId).OnDelete(DeleteBehavior.Restrict);

        // Many-to-Many
        modelBuilder.Entity<TeachingAssignmentItem>().HasOne(x => x.TeachingAssignment).WithMany(x => x.Items).HasForeignKey(x => x.TeachingAssignmentId).OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<TeachingAssignmentItem>().HasOne(x => x.CurriculumEntry).WithMany().HasForeignKey(x => x.CurriculumEntryId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<TeachingAssignmentItem>().HasIndex(x => new { x.TeachingAssignmentId, x.CurriculumEntryId }).IsUnique();

        // One-to-Many
        modelBuilder.Entity<ScheduledLesson>().HasOne(x => x.StudentGroup).WithMany().HasForeignKey(x => x.StudentGroupId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ScheduledLesson>().HasOne(x => x.Classroom).WithMany().HasForeignKey(x => x.ClassroomId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ScheduledLesson>().HasOne(x => x.Teacher).WithMany().HasForeignKey(x => x.TeacherId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ScheduledLesson>().HasOne(x => x.CurriculumEntry).WithMany().HasForeignKey(x => x.CurriculumEntryId).OnDelete(DeleteBehavior.Restrict);
    }
}