using DPMS.Models;
using Microsoft.EntityFrameworkCore;

namespace DPMS.DbContexts
{
    public class DPMSContext : DbContext
    {
        public DPMSContext(DbContextOptions<DPMSContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Existing dentists may have no account. Each account belongs to at most one dentist.
            modelBuilder.Entity<Dentist>()
                .HasOne(x => x.User)
                .WithOne()
                .HasForeignKey<Dentist>(x => x.UserId);

            // Seeding
            modelBuilder.Entity<Lookup>().HasData(

                // Patient Gender
                new Lookup { Id = 1, MajorCode = 0, MinorCode = 0, Name = "Patient Gender" },
                new Lookup { Id = 2, MajorCode = 0, MinorCode = 1, Name = "Male" },
                new Lookup { Id = 3, MajorCode = 0, MinorCode = 2, Name = "Female" },
                new Lookup { Id = 4, MajorCode = 0, MinorCode = 3, Name = "Other" },
                new Lookup { Id = 5, MajorCode = 0, MinorCode = 4, Name = "Prefer not to say" },

                // Appointment Status
                new Lookup { Id = 6, MajorCode = 1, MinorCode = 0, Name = "Appointment Status" },
                new Lookup { Id = 7, MajorCode = 1, MinorCode = 1, Name = "Scheduled" },
                new Lookup { Id = 8, MajorCode = 1, MinorCode = 2, Name = "Confirmed" },
                new Lookup { Id = 9, MajorCode = 1, MinorCode = 3, Name = "Completed" },
                new Lookup { Id = 10, MajorCode = 1, MinorCode = 4, Name = "Cancelled" },
                new Lookup { Id = 11, MajorCode = 1, MinorCode = 5, Name = "No Show" },

                // Payment Method
                new Lookup { Id = 12, MajorCode = 2, MinorCode = 0, Name = "Payment Method" },
                new Lookup { Id = 13, MajorCode = 2, MinorCode = 1, Name = "Cash" },
                new Lookup { Id = 14, MajorCode = 2, MinorCode = 2, Name = "Card" },
                new Lookup { Id = 15, MajorCode = 2, MinorCode = 3, Name = "Bank Transfer" },
                new Lookup { Id = 16, MajorCode = 2, MinorCode = 4, Name = "Insurance" }
            );
        }

        // Tables <--> DbSet
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Dentist> Dentists { get; set; }
        public DbSet<Specialty> Specialties { get; set; }
        public DbSet<Lookup> Lookups { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
    }
}
