using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using POL_App.Data;
using POL_App.Models;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // Existing tables
    public DbSet<Entitled_POL_PNO> EntitledPOLPNOs { get; set; }
    public DbSet<Entitled_POL_KM> POLKMRecords { get; set; }

    public DbSet<POL_FuelRate> POL_FuelRates { get; set; }
    public DbSet<POLRecord> POLRecords { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Entitled_POL_KM>()
            .ToTable("POLKMRecords"); // map class to existing table
    }
}
