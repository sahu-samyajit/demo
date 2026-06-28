using Microsoft.EntityFrameworkCore;
using TestForm.Models;
namespace TestForm.Data

{
    public class ApplicationDbContext:DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<StudentDetails> StudentDetails { get; set; }

        public DbSet<MasterState> MasterStates { get; set; }

        public DbSet<MasterDistrict> MasterDistricts { get; set; }

        public DbSet<MasterCourse> MasterCourses { get; set; }

        public DbSet<MasterBranch> MasterBranches { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<StudentDetails>()
                .Property(x => x.IsActive)
                .HasDefaultValue(true);

            modelBuilder.Entity<MasterState>()
                .Property(x => x.IsActive)
                .HasDefaultValue(true);

            modelBuilder.Entity<MasterDistrict>()
                .Property(x => x.IsActive)
                .HasDefaultValue(true);

            modelBuilder.Entity<MasterCourse>()
                .Property(x => x.IsActive)
                .HasDefaultValue(true);

            modelBuilder.Entity<MasterBranch>()
                .Property(x => x.IsActive)
                .HasDefaultValue(true);

            modelBuilder.Entity<StudentDetails>()
                .HasOne(s => s.State)
                .WithMany()
                .HasForeignKey(s => s.StateId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<StudentDetails>()
                .HasOne(s => s.District)
                .WithMany()
                .HasForeignKey(s => s.DistrictId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<StudentDetails>()
                .HasOne(s => s.Course)
                .WithMany()
                .HasForeignKey(s => s.CourseId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<StudentDetails>()
                .HasOne(s => s.Branch)
                .WithMany()
                .HasForeignKey(s => s.BranchId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<MasterDistrict>()
                .HasOne(d => d.State)
                .WithMany(s => s.Districts)
                .HasForeignKey(d => d.StateId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<MasterBranch>()
                .HasOne(b => b.Course)
                .WithMany(c => c.Branches)
                .HasForeignKey(b => b.CourseId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
