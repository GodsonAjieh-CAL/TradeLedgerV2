using System.Diagnostics;

namespace TradeLedgerV2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Trade> trades = new List<Trade>
            {
                new Trade { TradeId = "TR001", Fund = "Apex", Amount = 15000, Status = "Pending" },
                new Trade { TradeId = "TR002", Fund = "Newton", Amount = 22000, Status = "Settled" },
                new Trade { TradeId = "TR003", Fund = "Apex", Amount = 8000, Status = "Settled" },
                new Trade { TradeId = "TR004", Fund = "HSBC", Amount = 45000, Status = "Pending" },
                new Trade { TradeId = "TR005", Fund = "Apex", Amount = 12000, Status = "Pending" },
                new Trade { TradeId = "TR006", Fund = "Newton", Amount = 5000, Status = "Settled" }
            };

            var pending = trades
                .OrderByDescending(t => t.Status == "Pending")
                .Select(t => t.TradeId)
                .ToList();

            Console.WriteLine(pending);

            var settledTotal = trades
                .Where(t => t.Status == "Settled")
                .Sum(t => t.Amount);

            var settledAverage = trades
                .Average(t => Math.Round(t.Amount, 2));

            var groupedTrades = trades
                .GroupBy(t => t.Fund);

            foreach (var group in groupedTrades)
            {
                Console.WriteLine($"{trades.Select(t => t.Fund)}: {trades.Count()} total £{trades.Select(t => t.Amount)}");
            }

            Trade? firstLookup = trades
                .FirstOrDefault(t => t.TradeId == "TR999");
            Console.WriteLine(firstLookup);

            var anyPending = trades
                .Where(t => t.Amount > 40000)
                .Any(t => t.Status == "Pending");

            var allPositive = trades
                .All(t => t.Amount > 0);

            var apexFunds = trades
                .Where(t => t.Fund == "Apex");

            trades.Add(new Trade { TradeId = "TR007", Fund = "Apex", Amount = 5000000, Status = "Settled" });

            foreach (var trade in apexFunds)
            {
                Console.WriteLine($"{trades.Select(t => t.TradeId == "TR007")} included");
            }
        }
    }
}
    

    public class Trade
{
    public string TradeId { get; set; }
    public string Fund { get; set; }
    public decimal Amount { get; set; }
    public string Status { get; set; }
}
}
