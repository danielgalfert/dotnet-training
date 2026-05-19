namespace TradeCapture
{
    public interface ITradeRepository
    {
        public Task<List<Trade>> GetAllTrades();
        public Task<Trade> GetTradeById(int id);

        public Task AddTrade(Trade trade);
    }
}
