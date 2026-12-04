namespace FinanceMarketSimulator.DAL.Entities
{
    public class Holding
    {
        public int Id { get; set; }

        public string UserId { get; set; } = string.Empty;

        public int AssetId { get; set; }

        public decimal Quantity { get; set; }

        public decimal AveragePurchasePrice { get; set; }
    }
}
