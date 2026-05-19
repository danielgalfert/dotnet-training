using Microsoft.EntityFrameworkCore;

namespace TradeCapture
{
    public class SQLiteTradeRepository : ITradeRepository
    {
        private readonly TradeDbContext _context;

        public SQLiteTradeRepository( TradeDbContext context)
        {
            _context = context;
        }

        public async Task<List<Trade>> GetAllTrades()
        {
            return await _context.Trades.ToListAsync();
        }

        public async Task<Trade> GetTradeById(int id)
        { 
            return await _context.Trades.Where(t => t.Id == id).FirstOrDefaultAsync();
        }

        public async Task AddTrade(Trade trade)
        {
            _context.Trades.Add(trade);
            await _context.SaveChangesAsync();
        }
    }
}
