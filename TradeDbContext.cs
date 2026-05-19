using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Sqlite;


namespace TradeCapture
{
    public class TradeDbContext : DbContext
    {
        public DbSet<Trade> Trades { get; set; }

        public TradeDbContext(DbContextOptions<TradeDbContext> options)
        : base(options)
        { }
    }
}
