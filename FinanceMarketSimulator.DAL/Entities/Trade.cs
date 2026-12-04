
namespace FinanceMarketSimulator.DAL.Entities
{
    public enum TradeType
    {
        Buy,
        Sell
    }

    public class Trade
    {
        public int Id { get; set; }

        public int WalletId { get; set; }

        public int AssetId { get; set; }

        public TradeType Type { get; set; }

        public decimal Quantity { get; set; }

        public decimal PriceAtExecution { get; set; }

        public decimal TotalAmount { get; set; }

        public DateTime TradeDate { get; set; }
    }
}
