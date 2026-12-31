using DPMS.Models;
using Microsoft.EntityFrameworkCore;

namespace DPMS.DbContexts
{
    public class DPMSContext : DbContext
    {
        public DPMSContext(DbContextOptions<DPMSContext> options) : base(options)
        {
        }

        // Tables <--> DbSet
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Dentist> Dentists { get; set; }
        public DbSet<Specialty> Specialties { get; set; }
    }
}
