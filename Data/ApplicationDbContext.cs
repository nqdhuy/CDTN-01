using KhoaCNTT.Models;
using Microsoft.EntityFrameworkCore;

namespace KhoaCNTT.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<LichHoc> LichHocs { get; set; }
        public DbSet<LichThi> LichThis { get; set; }
        public DbSet<TinTuc> TinTucs { get; set; }
        public DbSet<DiemThi> DiemThis { get; set; }

    }
}
