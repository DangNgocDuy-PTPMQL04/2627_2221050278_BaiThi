using Microsoft.EntityFrameworkCore;
using QuanLyKetQuaThi.Models;

namespace QuanLyKetQuaThi.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : DbContext(options)
{
    public DbSet<ExamResult> ExamResults => Set<ExamResult>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ExamResult>(entity =>
        {
            entity.Property(x => x.TheoryScore).HasPrecision(4, 2);
            entity.Property(x => x.PracticeScore).HasPrecision(4, 2);
            entity.Property(x => x.TotalScore).HasPrecision(4, 2);
            entity.HasIndex(x => x.StudentCode);
            entity.HasIndex(x => x.ExamDate);
        });
    }
}
