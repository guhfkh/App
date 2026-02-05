using Microsoft.EntityFrameworkCore;

namespace App
{
    public class AppDbContext : DbContext
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<Group> Groups { get; set; }
        public DbSet<StudentPassport> StudentPassports { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);

            optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=AppDb;Integrated Security=True;Persist Security Info=False;Pooling=False;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Application Name=\"SQL Server Management Studio\";Command Timeout=0");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Student>()
                .HasIndex(nameof(Student.Email))
                .IsUnique();

            modelBuilder.Entity<Student>(b =>
            {
                b.HasIndex(nameof(Student.Email)).IsUnique();
                b.Property(s => s.Scholarship).HasColumnType("DECIMAL(6,2)");
                b.Property(s => s.RegistrationDT).HasDefaultValueSql("GETDATE()");
                b.ToTable(t => t.HasCheckConstraint("CK_BirthDate", "[BirthDate] < GETDATE()"));
                b.ToTable(t => t.HasCheckConstraint("CK_Email", "[Email] LIKE '%@%'"));
                b.Property(s => s.AttendanceForm).HasConversion<string>();
                b.ToTable(t => t.HasCheckConstraint("CK_StudentAttendanceForm", "[AttendanceForm] IN ('Offline', 'Online', 'Hybrid')"));

                b.HasOne(s => s.Passport)
                .WithOne(p => p.Student)
                .HasForeignKey<StudentPassport>(p => p.StudentId);

                b.HasOne(s => s.Group)
                .WithMany(p => p.Students);
            });

            modelBuilder.Entity<Group>(b =>
            {
                b.HasIndex(g => g.Name).IsUnique();
                b.ToTable(n => n.HasCheckConstraint("CK_NotEmptyName", "[Name] <> ''"));
                b.HasMany(g => g.Students)
                .WithOne(s => s.Group)
                .HasForeignKey(s => s.GroupId);
            });

            modelBuilder.Entity<Teacher>(b =>
            {
                b.HasMany(t => t.Subjects)
                .WithMany(s => s.Teachers)
                .UsingEntity(j => j.ToTable("TeacherSubjects"));

                b.ToTable(s => s.HasCheckConstraint("CK_Salary", "[Salary] > 0"));
                b.Property(s => s.Salary).HasDefaultValue(25000);
                b.ToTable(n => n.HasCheckConstraint("CK_NotEmptyName", "[FirstName] <> ''"));
            });
            modelBuilder.Entity<Subject>(b =>
            {
                b.ToTable(n => n.HasCheckConstraint("CK_NotEmptyName", "[Name] <> ''"));
            });
        }
    }
}
