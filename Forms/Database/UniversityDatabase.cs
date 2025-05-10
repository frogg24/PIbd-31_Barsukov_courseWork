using Database.Models;
using Microsoft.EntityFrameworkCore;

namespace Database
{
    public class UniversityDatabase: DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (optionsBuilder.IsConfigured == false)
            {
                optionsBuilder.UseNpgsql(@"Host=localhost;Database=University_db;Username=postgres;Password=postgres");
            }
            base.OnConfiguring(optionsBuilder);
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
            AppContext.SetSwitch("Npgsql.DisableDateTimeInfinityConversions", true);
        }
        public virtual DbSet<Building> Buildings { set; get; }
        public virtual DbSet<Department> Departments { set; get; }
        public virtual DbSet<Group> Groups { set; get; }
        public virtual DbSet<History> Histories { set; get; }
        public virtual DbSet<LessonGroup> LessonGroups { set; get; }
        public virtual DbSet<Lesson> Lessons { set; get; }
        public virtual DbSet<RoomTechnic> RoomTechnics { set; get; }
        public virtual DbSet<Room> Rooms { set; get; }
        public virtual DbSet<Subject> Subjects { set; get; }
        public virtual DbSet<Technic> Technics { set; get; }

    }
}
