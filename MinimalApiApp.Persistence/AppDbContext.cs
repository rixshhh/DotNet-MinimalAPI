using Microsoft.EntityFrameworkCore;


namespace MinimalApiApp.Persistence
{
    public sealed class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Students> Students { get; init; }

        public DbSet<Courses> Courses { get; init; }

        public DbSet<Subjects> Subjects { get; init; }

        public DbSet<Enrollments> Enrollments { get; init; }

        public DbSet<Attendence> Attendence { get; init; }

        public DbSet<Faculty> Faculty { get; set; }

        public DbSet<Exams> Exams { get; set; }
        public DbSet<Fees> Fees { get; set; }
        public DbSet<Results> Results { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            Type t = typeof(AppDbContext);
            modelBuilder.ApplyConfigurationsFromAssembly(t.Assembly);

            base.OnModelCreating(modelBuilder);
        }
    }
}
