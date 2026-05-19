namespace TradeCapture
{
    public enum Side
    {
        Buy,
        Sell
    }
    public record Trade(int Id, string Instrument, Side Side, int Quantity, decimal Price, DateTime TimeStamp);
}
