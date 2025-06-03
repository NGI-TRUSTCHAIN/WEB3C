using Microsoft.EntityFrameworkCore;
using WB3C.DataAccess.Models;

namespace WB3C.DataAccess.Context;



public class WB3CDbContext : DbContext
{
    public DbSet<Chain> Chains { get; set; }
    public DbSet<DuplicationRequest> DuplicationRequests { get; set; }
    public DbSet<SendEmail> SendEmails { get; set; }

    public WB3CDbContext(DbContextOptions<WB3CDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        // Configurazioni aggiuntive del modello
    }
}

