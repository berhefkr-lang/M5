using Microsoft.EntityFrameworkCore;
using TmsApi.Entities;

namespace TmsApi.Data;

public class TmsDbContext(DbContextOptions<TmsDbContext> options)
    : DbContext(options)
{
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();
    public DbSet<Assessment> Assessments => Set<Assessment>();
    public DbSet<Certificate> Certificates => Set<Certificate>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // =========================
        // STUDENT CONFIGURATION
        // =========================
        modelBuilder.Entity<Student>(builder =>
        {
            builder.HasKey(s => s.Id);

            builder.Property(s => s.RegistrationNumber)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(s => s.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(s => s.GPA)
                .HasColumnType("numeric(3,2)");

            // =========================
            // EXERCISE 8: Shadow Property
            // =========================
            builder.Property<DateTime>("LastUpdated");

            // AUTO QUERY FILTER (SOFT DELETE)
            builder.HasQueryFilter(s => !s.IsDeleted);

            builder.HasMany(s => s.Enrollments)
                .WithOne(e => e.Student)
                .HasForeignKey(e => e.StudentId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // =========================
        // ENROLLMENT CONFIGURATION
        // =========================
        modelBuilder.Entity<Enrollment>(builder =>
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Grade)
                .HasColumnType("numeric(5,2)");

            builder.HasOne(e => e.Course)
                .WithMany(c => c.Enrollments)
                .HasForeignKey(e => e.CourseId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    // =========================
    // EXERCISE 8: AUDIT (LastUpdated)
    // =========================
    public override int SaveChanges()
    {
        foreach (var entry in ChangeTracker.Entries())
        {
            if (entry.Entity is Student || entry.Entity is Enrollment)
            {
                entry.Property("LastUpdated").CurrentValue = DateTime.UtcNow;
            }
        }

        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries())
        {
            if (entry.Entity is Student || entry.Entity is Enrollment)
            {
                entry.Property("LastUpdated").CurrentValue = DateTime.UtcNow;
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}