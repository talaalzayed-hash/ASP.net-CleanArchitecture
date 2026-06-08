using TaskManager.Application.Interfaces;
using TaskManager.Domain.Entities;
using TaskManager.Infrastructure.Persistence;

namespace TaskManager.Infrastructure.Repositories
{
    public class DataContextEF : DbContext
    {
        private readonly IConfiguration _config;
        public DataContextEF(IConfiguration config)
        {
            _config = config;
        }
        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<ActivityLog> ActivityLogs { get; set; }
        public virtual DbSet<TaskInfo> TaskInfo { get; set; }
        public virtual DbSet<TasksStatus> TaskStatus { get; set; }
        public virtual DbSet<Priority> Priorities { get; set; }
        public virtual DbSet<Project> Projects { get; set; }
        public virtual DbSet<ProjectMember> ProjectMembers { get; set; }
        public virtual DbSet<Auth> Auth { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    _config.GetConnectionString("DefaultConnection"),
                    optionsBuilder => optionsBuilder.EnableRetryOnFailure()
                );
            }
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .ToTable("Users","dbo")
                .HasKey(u => u.UserId);
            modelBuilder.Entity<ActivityLog>()
                .ToTable("ActivityLogs","dbo")
                .HasKey(a => a.ActivityLogId);
            modelBuilder.Entity<TaskInfo>()
                .ToTable("TaskInfo","dbo")
                .HasKey(t => t.TaskId);
            modelBuilder.Entity<TasksStatus>()
                .ToTable("TaskStatus","dbo")
                .HasKey(ts => ts.TaskStatusId);
            modelBuilder.Entity<Priority>()
                .ToTable("Priorities","dbo")
                .HasKey(p => p.PriorityId);
            modelBuilder.Entity<Project>()
                .ToTable("Projects","dbo")
                .HasKey(p => p.ProjectId);
            modelBuilder.Entity<ProjectMember>()
                .ToTable("ProjectMembers","dbo")
                .HasKey(pm => pm.ProjectMemberId);
            modelBuilder.Entity<Auth>()
                .ToTable("Auth","dbo")
                .HasKey(a => a.Email);
        }
    }
}